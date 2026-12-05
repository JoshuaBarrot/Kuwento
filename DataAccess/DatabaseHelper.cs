//Handles user log-in, account actions (streak logic, tier rank-up logic, etc.), and future story updates.
using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Kuwento.Models;
namespace Kuwento.DataAccess
{
    public static class DatabaseHelper
    {
        private static readonly string DbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Kuwento.accdb");

        // DEVELOPER SECURITY: Before public release, encrypt Kuwento.accdb in Access and append: Jet OLEDB:Database Password=YourPassword;
        public static string ConnectionString => $"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={DbPath};Persist Security Info=False;";

        private static readonly DateTime LaunchDate = new DateTime(2026, 12, 4);

        private static readonly HttpClient _httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(5)
        };

        public static OleDbConnection GetConnection()
        {
            if (!File.Exists(DbPath))
            {
                throw new FileNotFoundException($"Database file not found at: {DbPath}. Create a blank Kuwento.accdb file in your project root.");
            }
            return new OleDbConnection(ConnectionString);
        }

        public static string HashPassword(string password)
        {
            using SHA256 sha = SHA256.Create();
            byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToHexString(bytes);
        }

        public static bool RegisterUser(string username, string password, out string message)
        {
            using var conn = GetConnection();
            conn.Open();

            using (var checkCmd = new OleDbCommand("SELECT COUNT(*) FROM Users WHERE Username = ?", conn))
            {
                checkCmd.Parameters.AddWithValue("?", username.Trim());
                int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                if (count > 0)
                {
                    message = "Username already exists. Please choose another.";
                    return false;
                }
            }

            string sql = "INSERT INTO Users (Username, PasswordHash, AccountTier, StreakCount, LastPlayedDate) VALUES (?, ?, ?, ?, ?)";
            using (var insertCmd = new OleDbCommand(sql, conn))
            {
                insertCmd.Parameters.AddWithValue("?", username.Trim());
                insertCmd.Parameters.AddWithValue("?", HashPassword(password));
                insertCmd.Parameters.AddWithValue("?", 1); // Starts at Tier 1: Sabik
                insertCmd.Parameters.AddWithValue("?", 0);
                insertCmd.Parameters.AddWithValue("?", string.Empty);
                insertCmd.ExecuteNonQuery();
            }

            message = "Account registered successfully! You start at Tier 1: Sabik.";
            return true;
        }

        public static UserAccount? AuthenticateUser(string username, string password)
        {
            using var conn = GetConnection();
            conn.Open();

            string sql = "SELECT UserID, Username, PasswordHash, AccountTier, StreakCount, LastPlayedDate FROM Users WHERE Username = ? AND PasswordHash = ?";
            using var cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("?", username.Trim());
            cmd.Parameters.AddWithValue("?", HashPassword(password));

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                var user = new UserAccount
                {
                    UserID = Convert.ToInt32(reader["UserID"]),
                    Username = reader["Username"].ToString() ?? string.Empty,
                    PasswordHash = reader["PasswordHash"].ToString() ?? string.Empty,
                    AccountTier = Convert.ToInt32(reader["AccountTier"]),
                    StreakCount = Convert.ToInt32(reader["StreakCount"]),
                    LastPlayedDate = reader["LastPlayedDate"].ToString() ?? string.Empty
                };

                if (!string.IsNullOrEmpty(user.LastPlayedDate) && DateTime.TryParse(user.LastPlayedDate, out DateTime lastDate))
                {
                    if ((DateTime.Today - lastDate.Date).TotalDays > 1)
                    {
                        user.StreakCount = 0;
                        UpdateUserStreakOnly(user.UserID, 0);
                    }
                }
                return user;
            }
            return null;
        }

        private static void UpdateUserStreakOnly(int userId, int streak)
        {
            using var conn = GetConnection();
            conn.Open();
            using var cmd = new OleDbCommand("UPDATE Users SET StreakCount = ? WHERE UserID = ?", conn);
            cmd.Parameters.AddWithValue("?", streak);
            cmd.Parameters.AddWithValue("?", userId);
            cmd.ExecuteNonQuery();
        }

        // =========================================================
        // GITHUB PUBLIC REPO CONTENT SYNC START
        // =========================================================
        private const string GitHubOwner = "YOUR_GITHUB_USERNAME";
        private const string GitHubRepo = "YOUR_REPO_NAME";
        private const string GitHubContentFolder = "content";

        private class GitHubFileEntry
        {
            [JsonPropertyName("name")]
            public string Name { get; set; } = string.Empty;

            [JsonPropertyName("download_url")]
            public string? DownloadUrl { get; set; }
        }

        private class RemoteStoryFeed
        {
            public string Title { get; set; } = string.Empty;
            public List<string> Slides { get; set; } = new();
            public List<RemoteQuestionItem> Questions { get; set; } = new();
        }

        private class RemoteQuestionItem
        {
            public int Tier { get; set; } = 1;
            public string QuestionType { get; set; } = "Talasalitaan";
            public string QuestionText { get; set; } = string.Empty;
            public string OptionA { get; set; } = string.Empty;
            public string OptionB { get; set; } = string.Empty;
            public string OptionC { get; set; } = string.Empty;
            public string OptionD { get; set; } = string.Empty;
            public string CorrectOption { get; set; } = "A";
        }

        public static async Task SyncContentFromGitHubAsync()
        {
            try
            {
                if (!_httpClient.DefaultRequestHeaders.UserAgent.TryParseAdd("KuwentoApp/1.0"))
                {
                    // Header already configured
                }

                string apiUrl = $"https://api.github.com/repos/{GitHubOwner}/{GitHubRepo}/contents/{GitHubContentFolder}";
                using var response = await _httpClient.GetAsync(apiUrl);
                if (!response.IsSuccessStatusCode)
                    return; // Offline or folder not created yet — continue using local Access DB

                string listingJson = await response.Content.ReadAsStringAsync();
                var jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var files = JsonSerializer.Deserialize<List<GitHubFileEntry>>(listingJson, jsonOptions);

                if (files == null || files.Count == 0)
                    return;

                using var conn = GetConnection();
                conn.Open();

                // Load existing story titles so already-imported JSON files are skipped
                var existingTitles = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                using (var titleCmd = new OleDbCommand("SELECT Title FROM Stories", conn))
                using (var reader = titleCmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        if (reader["Title"] != DBNull.Value)
                            existingTitles.Add(reader["Title"].ToString()!.Trim());
                    }
                }

                foreach (var file in files.OrderBy(f => f.Name))
                {
                    if (!file.Name.EndsWith(".json", StringComparison.OrdinalIgnoreCase) || string.IsNullOrEmpty(file.DownloadUrl))
                        continue;

                    string rawStoryJson = await _httpClient.GetStringAsync(file.DownloadUrl);
                    var feed = JsonSerializer.Deserialize<RemoteStoryFeed>(rawStoryJson, jsonOptions);

                    if (feed == null || string.IsNullOrWhiteSpace(feed.Title) || feed.Slides.Count < 5)
                        continue;

                    if (existingTitles.Contains(feed.Title.Trim()))
                        continue; // Already imported into Kuwento.accdb

                    InsertImportedStoryAndQuestions(conn, feed);
                    existingTitles.Add(feed.Title.Trim());
                }
            }
            catch
            {
                // Fail silently when offline or rate-limited so the app still launches locally
            }
        }

        private static void InsertImportedStoryAndQuestions(OleDbConnection conn, RemoteStoryFeed feed)
        {
            bool storyIdAuto = IsColumnAutoIncrement(conn, "Stories", "StoryID");
            int newStoryId;

            if (storyIdAuto)
            {
                string insertStory = "INSERT INTO Stories (Title, Slide1, Slide2, Slide3, Slide4, Slide5) VALUES (?, ?, ?, ?, ?, ?)";
                using var cmd = new OleDbCommand(insertStory, conn);
                cmd.Parameters.Add("?", OleDbType.VarWChar).Value = feed.Title.Trim();
                for (int i = 0; i < 5; i++)
                    cmd.Parameters.Add("?", OleDbType.LongVarWChar).Value = feed.Slides[i];
                cmd.ExecuteNonQuery();

                using var idCmd = new OleDbCommand("SELECT @@IDENTITY", conn);
                newStoryId = Convert.ToInt32(idCmd.ExecuteScalar());
            }
            else
            {
                using var maxCmd = new OleDbCommand("SELECT IIF(MAX(StoryID) IS NULL, 0, MAX(StoryID)) + 1 FROM Stories", conn);
                newStoryId = Convert.ToInt32(maxCmd.ExecuteScalar());

                string insertStory = "INSERT INTO Stories (StoryID, Title, Slide1, Slide2, Slide3, Slide4, Slide5) VALUES (?, ?, ?, ?, ?, ?, ?)";
                using var cmd = new OleDbCommand(insertStory, conn);
                cmd.Parameters.Add("?", OleDbType.Integer).Value = newStoryId;
                cmd.Parameters.Add("?", OleDbType.VarWChar).Value = feed.Title.Trim();
                for (int i = 0; i < 5; i++)
                    cmd.Parameters.Add("?", OleDbType.LongVarWChar).Value = feed.Slides[i];
                cmd.ExecuteNonQuery();
            }

            // Detect your Questions table name ("Questions" or "QuizQuestions") and tier column ("Tier" or "DifficultyTier")
            var tables = conn.GetSchema("Tables");
            string qTable = "Questions";
            foreach (System.Data.DataRow row in tables.Rows)
            {
                string? tName = row["TABLE_NAME"]?.ToString();
                if (tName != null && (tName.Equals("QuizQuestions", StringComparison.OrdinalIgnoreCase) ||
                                    tName.Equals("Questions", StringComparison.OrdinalIgnoreCase)))
                {
                    qTable = tName;
                    break;
                }
            }

            var qCols = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var colSchema = conn.GetSchema("Columns", new string?[] { null, null, qTable, null });
            foreach (System.Data.DataRow row in colSchema.Rows)
            {
                if (row["COLUMN_NAME"] != DBNull.Value)
                    qCols.Add(row["COLUMN_NAME"].ToString()!);
            }

            string tierCol = qCols.Contains("DifficultyTier") ? "DifficultyTier" : "Tier";
            bool qIdAuto = IsColumnAutoIncrement(conn, qTable, "QuestionID");

            int nextQId = 1;
            if (!qIdAuto && qCols.Contains("QuestionID"))
            {
                using var maxQCmd = new OleDbCommand($"SELECT IIF(MAX(QuestionID) IS NULL, 0, MAX(QuestionID)) + 1 FROM [{qTable}]", conn);
                nextQId = Convert.ToInt32(maxQCmd.ExecuteScalar());
            }

            foreach (var q in feed.Questions)
            {
                if (!qIdAuto && qCols.Contains("QuestionID"))
                {
                    string qSql = $@"INSERT INTO [{qTable}] 
                        (QuestionID, StoryID, [{tierCol}], QuestionType, QuestionText, OptionA, OptionB, OptionC, OptionD, CorrectOption) 
                        VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?)";
                    using var qCmd = new OleDbCommand(qSql, conn);
                    qCmd.Parameters.Add("?", OleDbType.Integer).Value = nextQId++;
                    qCmd.Parameters.Add("?", OleDbType.Integer).Value = newStoryId;
                    qCmd.Parameters.Add("?", OleDbType.Integer).Value = q.Tier;
                    qCmd.Parameters.Add("?", OleDbType.VarWChar).Value = q.QuestionType;
                    qCmd.Parameters.Add("?", OleDbType.LongVarWChar).Value = q.QuestionText;
                    qCmd.Parameters.Add("?", OleDbType.VarWChar).Value = q.OptionA;
                    qCmd.Parameters.Add("?", OleDbType.VarWChar).Value = q.OptionB;
                    qCmd.Parameters.Add("?", OleDbType.VarWChar).Value = q.OptionC;
                    qCmd.Parameters.Add("?", OleDbType.VarWChar).Value = q.OptionD;
                    qCmd.Parameters.Add("?", OleDbType.VarWChar).Value = q.CorrectOption;
                    qCmd.ExecuteNonQuery();
                }
                else
                {
                    string qSql = $@"INSERT INTO [{qTable}] 
                        (StoryID, [{tierCol}], QuestionType, QuestionText, OptionA, OptionB, OptionC, OptionD, CorrectOption) 
                        VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?)";
                    using var qCmd = new OleDbCommand(qSql, conn);
                    qCmd.Parameters.Add("?", OleDbType.Integer).Value = newStoryId;
                    qCmd.Parameters.Add("?", OleDbType.Integer).Value = q.Tier;
                    qCmd.Parameters.Add("?", OleDbType.VarWChar).Value = q.QuestionType;
                    qCmd.Parameters.Add("?", OleDbType.LongVarWChar).Value = q.QuestionText;
                    qCmd.Parameters.Add("?", OleDbType.VarWChar).Value = q.OptionA;
                    qCmd.Parameters.Add("?", OleDbType.VarWChar).Value = q.OptionB;
                    qCmd.Parameters.Add("?", OleDbType.VarWChar).Value = q.OptionC;
                    qCmd.Parameters.Add("?", OleDbType.VarWChar).Value = q.OptionD;
                    qCmd.Parameters.Add("?", OleDbType.VarWChar).Value = q.CorrectOption;
                    qCmd.ExecuteNonQuery();
                }
            }
        }

        private static bool IsColumnAutoIncrement(OleDbConnection conn, string tableName, string columnName)
        {
            using var cmd = new OleDbCommand($"SELECT * FROM [{tableName}] WHERE 1=0", conn);
            using var reader = cmd.ExecuteReader(System.Data.CommandBehavior.SchemaOnly);
            var schema = reader.GetSchemaTable();
            if (schema == null) return false;

            foreach (System.Data.DataRow row in schema.Rows)
            {
                if (row["ColumnName"]?.ToString()?.Equals(columnName, StringComparison.OrdinalIgnoreCase) == true)
                {
                    return row["IsAutoIncrement"] != DBNull.Value && Convert.ToBoolean(row["IsAutoIncrement"]);
                }
            }
            return false;
        }

        // =========================================================
        // GITHUB PUBLIC REPO CONTENT SYNC END
        // =========================================================

        public static Story GetDailyStory()
        {
                    using var conn = GetConnection();
            conn.Open();

            var storyIds = new List<int>();
            using (var idCmd = new OleDbCommand("SELECT StoryID FROM Stories ORDER BY StoryID ASC", conn))
            using (var idReader = idCmd.ExecuteReader())
            {
                while (idReader.Read())
                {
                    storyIds.Add(Convert.ToInt32(idReader["StoryID"]));
                }
            }

            if (storyIds.Count == 0)
            {
                return new Story
                {
                    StoryID = 0,
                    Title = "Wala Pang Kuwento ngayon...",
                    Slides = new[]
                    {
                        "Subukan ulit bukas. Bagong araw, bagong kwento para sa iyo.",
                        "Subukan ulit bukas. Bagong araw, bagong kwento para sa iyo.",
                        "Subukan ulit bukas. Bagong araw, bagong kwento para sa iyo.",
                        "Subukan ulit bukas. Bagong araw, bagong kwento para sa iyo.",
                        "Subukan ulit bukas. Bagong araw, bagong kwento para sa iyo."
                    }
                };
            }
            int daysElapsed = Math.Max(0, (DateTime.Today - LaunchDate.Date).Days);
            int dailyStoryId = storyIds[daysElapsed % storyIds.Count];

            string sql = "SELECT StoryID, Title, Slide1, Slide2, Slide3, Slide4, Slide5 FROM Stories WHERE StoryID = ?";
            using var cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("?", dailyStoryId);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Story
                {
                    StoryID = Convert.ToInt32(reader["StoryID"]),
                    Title = reader["Title"].ToString() ?? string.Empty,
                    Slides = new[]
                    {
                        reader["Slide1"].ToString() ?? string.Empty,
                        reader["Slide2"].ToString() ?? string.Empty,
                        reader["Slide3"].ToString() ?? string.Empty,
                        reader["Slide4"].ToString() ?? string.Empty,
                        reader["Slide5"].ToString() ?? string.Empty
                    }
                };
            }

            throw new InvalidOperationException("Daily story could not be loaded.");
        }



    public static int? GetCompletedTodayScore(int userId, int storyId)
    {
        string todayStr = DateTime.Today.ToString("yyyy-MM-dd");

        using var conn = GetConnection();
        conn.Open();

        // 1. Check GameHistory first (handles yyyy-MM-dd text or DateTime columns)
        var ghCols = new List<string>();
        var ghSchema = conn.GetSchema("Columns", new string?[] { null, null, "GameHistory", null });
        foreach (System.Data.DataRow row in ghSchema.Rows)
        {
            string? colName = row["COLUMN_NAME"]?.ToString();
            if (!string.IsNullOrEmpty(colName))
                ghCols.Add(colName);
        }

        string? ghUserCol = ghCols.FirstOrDefault(c =>
            c.Contains("User", StringComparison.OrdinalIgnoreCase) ||
            c.Contains("Account", StringComparison.OrdinalIgnoreCase));

        string? ghStoryCol = ghCols.FirstOrDefault(c =>
            c.Contains("Story", StringComparison.OrdinalIgnoreCase));

        string? ghScoreCol = ghCols.FirstOrDefault(c => c.Equals("TotalScore", StringComparison.OrdinalIgnoreCase))
                        ?? ghCols.FirstOrDefault(c => c.Equals("Score", StringComparison.OrdinalIgnoreCase))
                        ?? ghCols.FirstOrDefault(c => c.Contains("Score", StringComparison.OrdinalIgnoreCase) ||
                                                        c.Contains("Point", StringComparison.OrdinalIgnoreCase) ||
                                                        c.Contains("Result", StringComparison.OrdinalIgnoreCase));

        string? ghDateCol = ghCols.FirstOrDefault(c =>
            c.Contains("Played", StringComparison.OrdinalIgnoreCase) ||
            c.Contains("Date", StringComparison.OrdinalIgnoreCase) ||
            c.Contains("Time", StringComparison.OrdinalIgnoreCase));

        int? foundScore = null;

        if (ghUserCol != null && ghDateCol != null)
        {
            string sql = $"SELECT * FROM GameHistory WHERE [{ghUserCol}] = ?";
            using var cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.Add("?", OleDbType.Integer).Value = userId;

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                if (reader[ghDateCol] == DBNull.Value)
                    continue;

                if (ghStoryCol != null && reader[ghStoryCol] != DBNull.Value)
                {
                    int rowStoryId = Convert.ToInt32(reader[ghStoryCol]);
                    if (rowStoryId != 0 && rowStoryId != storyId)
                        continue;
                }

                string rawDate = reader[ghDateCol].ToString() ?? "";
                bool isToday = rawDate.StartsWith(todayStr, StringComparison.OrdinalIgnoreCase) ||
                            (DateTime.TryParse(rawDate, out DateTime dt) && dt.Date == DateTime.Today);

                if (isToday)
                {
                    foundScore = (ghScoreCol != null && reader[ghScoreCol] != DBNull.Value)
                        ? Convert.ToInt32(reader[ghScoreCol])
                        : 0;
                }
            }
        }

        if (foundScore.HasValue)
            return foundScore.Value;

        // 2. Fallback: Check Users table for a LastPlayed column matching yyyy-MM-dd
        var userCols = new List<string>();
        var userSchema = conn.GetSchema("Columns", new string?[] { null, null, "Users", null });
        foreach (System.Data.DataRow row in userSchema.Rows)
        {
            string? colName = row["COLUMN_NAME"]?.ToString();
            if (!string.IsNullOrEmpty(colName))
                userCols.Add(colName);
        }

        string? uIdCol = userCols.FirstOrDefault(c => c.Equals("UserID", StringComparison.OrdinalIgnoreCase))
                    ?? userCols.FirstOrDefault(c => c.Contains("User", StringComparison.OrdinalIgnoreCase) && c.Contains("ID", StringComparison.OrdinalIgnoreCase));

        string? uLastPlayedCol = userCols.FirstOrDefault(c =>
            c.Contains("Played", StringComparison.OrdinalIgnoreCase) ||
            c.Contains("LastDate", StringComparison.OrdinalIgnoreCase));

        if (uIdCol != null && uLastPlayedCol != null)
        {
            string userSql = $"SELECT [{uLastPlayedCol}] FROM Users WHERE [{uIdCol}] = ?";
            using var uCmd = new OleDbCommand(userSql, conn);
            uCmd.Parameters.Add("?", OleDbType.Integer).Value = userId;

            object? val = uCmd.ExecuteScalar();
            if (val != null && val != DBNull.Value)
            {
                string rawUserDate = val.ToString() ?? "";
                if (rawUserDate.StartsWith(todayStr, StringComparison.OrdinalIgnoreCase) ||
                    (DateTime.TryParse(rawUserDate, out DateTime uDt) && uDt.Date == DateTime.Today))
                {
                    return 0; // Completed today (recorded on Users.LastPlayed)
                }
            }
        }

        return null;
    }

        public class RemoteStoryPackage
    {
        public int StoryID { get; set; }
        public string Title { get; set; } = string.Empty;
        public string[] Slides { get; set; } = new string[5];
        public List<QuizQuestion> Questions { get; set; } = new List<QuizQuestion>();
    }
        
        // HYBRID TAGALOG DICTIONARY (ACCESS CACHE + FREEDICTIONARYAPI)
        // Source and Code in this section is mainly taken from online sources

        public static async Task<DictionaryEntry?> LookupWordAsync(string rawWord)
        {
            string cleaned = rawWord.Trim().ToLowerInvariant();
            if (string.IsNullOrWhiteSpace(cleaned)) return null;

            var candidates = GetCandidateForms(cleaned);

            foreach (string candidate in candidates)
            {
                DictionaryEntry? cached = GetWordFromAccess(candidate);
                if (cached != null) return cached;
            }

            foreach (string candidate in candidates)
            {
                DictionaryEntry? fetched = await FetchFromTagalogApiAsync(candidate);
                if (fetched != null)
                {
                    SaveWordToAccess(fetched);
                    if (candidate != cleaned)
                    {
                        SaveWordToAccess(new DictionaryEntry
                        {
                            FilipinoWord = cleaned,
                            EnglishDefinition = $"({candidate}) {fetched.EnglishDefinition}",
                            EnglishSynonyms = fetched.EnglishSynonyms
                        });
                    }
                    return fetched;
                }
            }

            return null;
        }

        private static List<string> GetCandidateForms(string word)
        {
            var forms = new List<string> { word };

            string affixStripped = StripPrefixesAndSuffixes(word);
            if (affixStripped.Length >= 3 && !forms.Contains(affixStripped))
                forms.Add(affixStripped);

            string infixStripped = StripInfixes(affixStripped);
            if (infixStripped.Length >= 3 && !forms.Contains(infixStripped))
                forms.Add(infixStripped);

            return forms;
        }

        private static string StripPrefixesAndSuffixes(string word)
        {
            string[] prefixes = { "nakapag", "pinaka", "nag", "mag", "um", "in", "na", "ma", "ka", "pa" };
            foreach (string p in prefixes)
            {
                if (word.StartsWith(p) && word.Length - p.Length >= 3)
                {
                    word = word.Substring(p.Length);
                    break;
                }
            }

            string[] suffixes = { "han", "hin", "an", "in" };
            foreach (string s in suffixes)
            {
                if (word.EndsWith(s) && word.Length - s.Length >= 3)
                {
                    word = word.Substring(0, word.Length - s.Length);
                    break;
                }
            }

            return word;
        }

        private static string StripInfixes(string word)
        {
            if (word.Length >= 5 && IsConsonant(word[0]))
            {
                string afterFirst = word.Substring(1);
                if (afterFirst.StartsWith("um") || afterFirst.StartsWith("in"))
                {
                    return word[0] + afterFirst.Substring(2);
                }
            }
            return word;
        }

        private static bool IsConsonant(char c) =>
            char.IsLetter(c) && !"aeiou".Contains(char.ToLowerInvariant(c));

        private static DictionaryEntry? GetWordFromAccess(string word)
        {
            using var conn = GetConnection();
            conn.Open();

            using var cmd = new OleDbCommand(
                "SELECT FilipinoWord, EnglishDefinition, EnglishSynonyms FROM DictionaryWords WHERE FilipinoWord = ?", conn);
            cmd.Parameters.AddWithValue("?", word);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new DictionaryEntry
                {
                    FilipinoWord = reader["FilipinoWord"].ToString() ?? word,
                    EnglishDefinition = reader["EnglishDefinition"].ToString() ?? string.Empty,
                    EnglishSynonyms = reader["EnglishSynonyms"].ToString() ?? string.Empty
                };
            }
            return null;
        }

        private static void SaveWordToAccess(DictionaryEntry entry)
        {
            try
            {
                if (GetWordFromAccess(entry.FilipinoWord.ToLowerInvariant()) != null) return;

                using var conn = GetConnection();
                conn.Open();

                using var cmd = new OleDbCommand(
                    "INSERT INTO DictionaryWords (FilipinoWord, EnglishDefinition, EnglishSynonyms) VALUES (?, ?, ?)", conn);
                cmd.Parameters.AddWithValue("?", entry.FilipinoWord.ToLowerInvariant());
                cmd.Parameters.AddWithValue("?", Truncate(entry.EnglishDefinition, 250));
                cmd.Parameters.AddWithValue("?", Truncate(entry.EnglishSynonyms, 250));
                cmd.ExecuteNonQuery();
            }
            catch
            {
                // Ignore duplicate or write lock exceptions during rapid clicks
            }
        }

        private static async Task<DictionaryEntry?> FetchFromTagalogApiAsync(string word)
        {
            try
            {
                string url = $"https://freedictionaryapi.com/api/v1/entries/tl/{Uri.EscapeDataString(word)}";
                HttpResponseMessage response = await _httpClient.GetAsync(url);
                if (!response.IsSuccessStatusCode) return null;

                string json = await response.Content.ReadAsStringAsync();
                using JsonDocument doc = JsonDocument.Parse(json);

                if (!doc.RootElement.TryGetProperty("entries", out JsonElement entries) ||
                    entries.ValueKind != JsonValueKind.Array || entries.GetArrayLength() == 0)
                {
                    return null;
                }

                var definitions = new List<string>();
                var synonyms = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                foreach (JsonElement entry in entries.EnumerateArray())
                {
                    if (entry.TryGetProperty("synonyms", out JsonElement topSyns) && topSyns.ValueKind == JsonValueKind.Array)
                    {
                        foreach (JsonElement s in topSyns.EnumerateArray())
                        {
                            string? val = s.GetString();
                            if (!string.IsNullOrWhiteSpace(val)) synonyms.Add(val);
                        }
                    }

                    if (entry.TryGetProperty("senses", out JsonElement senses) && senses.ValueKind == JsonValueKind.Array)
                    {
                        foreach (JsonElement sense in senses.EnumerateArray())
                        {
                            if (sense.TryGetProperty("definition", out JsonElement defEl))
                            {
                                string? defText = defEl.GetString();
                                if (!string.IsNullOrWhiteSpace(defText) && definitions.Count < 2)
                                {
                                    definitions.Add(defText);
                                }
                            }

                            if (sense.TryGetProperty("synonyms", out JsonElement senseSyns) && senseSyns.ValueKind == JsonValueKind.Array)
                            {
                                foreach (JsonElement s in senseSyns.EnumerateArray())
                                {
                                    string? val = s.GetString();
                                    if (!string.IsNullOrWhiteSpace(val)) synonyms.Add(val);
                                }
                            }
                        }
                    }
                }

                if (definitions.Count == 0) return null;

                return new DictionaryEntry
                {
                    FilipinoWord = word,
                    EnglishDefinition = string.Join("; ", definitions),
                    EnglishSynonyms = synonyms.Count > 0
                        ? string.Join(", ", synonyms.Take(5))
                        : "No direct synonyms listed"
                };
            }
            catch
            {
                return null;
            }
        }

        private static string Truncate(string value, int maxLength) =>
            value.Length <= maxLength ? value : value.Substring(0, maxLength - 3) + "...";

        // QUIZ, STREAKS, & DEVELOPER PUBLISHING

        public static List<QuizQuestion> GetQuestionsForStoryAndTier(int storyId, int tierLevel)
        {
            var list = new List<QuizQuestion>();
            using var conn = GetConnection();
            conn.Open();

            string sql = @"SELECT QuestionID, StoryID, TierLevel, QuestionType, QuestionText, OptionA, OptionB, OptionC, OptionD, CorrectOption 
                           FROM Questions 
                           WHERE StoryID = ? AND TierLevel = ? 
                           ORDER BY QuestionType DESC, QuestionID ASC";

            using var cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("?", storyId);
            cmd.Parameters.AddWithValue("?", tierLevel);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new QuizQuestion
                {
                    QuestionID = Convert.ToInt32(reader["QuestionID"]),
                    StoryID = Convert.ToInt32(reader["StoryID"]),
                    TierLevel = Convert.ToInt32(reader["TierLevel"]),
                    QuestionType = reader["QuestionType"].ToString() ?? string.Empty,
                    QuestionText = reader["QuestionText"].ToString() ?? string.Empty,
                    OptionA = reader["OptionA"].ToString() ?? string.Empty,
                    OptionB = reader["OptionB"].ToString() ?? string.Empty,
                    OptionC = reader["OptionC"].ToString() ?? string.Empty,
                    OptionD = reader["OptionD"].ToString() ?? string.Empty,
                    CorrectOption = reader["CorrectOption"].ToString() ?? "A"
                });
            }
            return list;
        }

        public static QuizResultSummary RecordCompletedGame(UserAccount user, int storyId, int vocabScore, int contextScore, int elapsedSeconds)
        {
            int totalScore = vocabScore + contextScore;
            int prevTier = user.AccountTier;
            int newTier = prevTier;

            // Passing score (7/10 or higher) promotes tier up to Tier 3: Usisa
            if (totalScore >= 7 && prevTier >= 1 && prevTier < 3)
            {
                newTier = prevTier + 1;
            }

            string todayStr = DateTime.Today.ToString("yyyy-MM-dd");
            int newStreak = 1;
            if (!string.IsNullOrEmpty(user.LastPlayedDate) && DateTime.TryParse(user.LastPlayedDate, out DateTime lastDate))
            {
                if (lastDate.Date == DateTime.Today.AddDays(-1))
                {
                    newStreak = user.StreakCount + 1;
                }
                else if (lastDate.Date == DateTime.Today)
                {
                    newStreak = Math.Max(1, user.StreakCount);
                }
            }

            using var conn = GetConnection();
            conn.Open();

            string updateSql = "UPDATE Users SET AccountTier = ?, StreakCount = ?, LastPlayedDate = ? WHERE UserID = ?";
            using (var updateCmd = new OleDbCommand(updateSql, conn))
            {
                updateCmd.Parameters.AddWithValue("?", newTier);
                updateCmd.Parameters.AddWithValue("?", newStreak);
                updateCmd.Parameters.AddWithValue("?", todayStr);
                updateCmd.Parameters.AddWithValue("?", user.UserID);
                updateCmd.ExecuteNonQuery();
            }

            string histSql = "INSERT INTO GameHistory (UserID, StoryID, TierPlayed, Score, ElapsedSeconds, PlayedDate) VALUES (?, ?, ?, ?, ?, ?)";
            using (var histCmd = new OleDbCommand(histSql, conn))
            {
                histCmd.Parameters.AddWithValue("?", user.UserID);
                histCmd.Parameters.AddWithValue("?", storyId);
                histCmd.Parameters.AddWithValue("?", prevTier);
                histCmd.Parameters.AddWithValue("?", totalScore);
                histCmd.Parameters.AddWithValue("?", elapsedSeconds);
                histCmd.Parameters.AddWithValue("?", todayStr);
                histCmd.ExecuteNonQuery();
            }

            user.AccountTier = newTier;
            user.StreakCount = newStreak;
            user.LastPlayedDate = todayStr;

            return new QuizResultSummary
            {
                TotalScore = totalScore,
                VocabularyScore = vocabScore,
                ContextScore = contextScore,
                ElapsedSeconds = elapsedSeconds,
                PreviousTier = prevTier,
                NewTier = newTier,
                UpdatedStreak = newStreak
            };
        }

        public static int GetNextStoryId()
        {
            using var conn = GetConnection();
            conn.Open();
            using var cmd = new OleDbCommand("SELECT MAX(StoryID) FROM Stories", conn);
            object? result = cmd.ExecuteScalar();
            return (result == null || result == DBNull.Value) ? 1 : Convert.ToInt32(result) + 1;
        }

        public static void InsertNewStoryWithQuestions(Story story, List<QuizQuestion> questions)
        {
            using var conn = GetConnection();
            conn.Open();
            using var tx = conn.BeginTransaction();

            try
            {
                using (var cmd = new OleDbCommand(
                    "INSERT INTO Stories (StoryID, Title, Slide1, Slide2, Slide3, Slide4, Slide5) VALUES (?, ?, ?, ?, ?, ?, ?)",
                    conn, tx))
                {
                    cmd.Parameters.AddWithValue("?", story.StoryID);
                    cmd.Parameters.AddWithValue("?", story.Title);
                    cmd.Parameters.AddWithValue("?", story.Slides[0]);
                    cmd.Parameters.AddWithValue("?", story.Slides[1]);
                    cmd.Parameters.AddWithValue("?", story.Slides[2]);
                    cmd.Parameters.AddWithValue("?", story.Slides[3]);
                    cmd.Parameters.AddWithValue("?", story.Slides[4]);
                    cmd.ExecuteNonQuery();
                }

                foreach (var q in questions)
                {
                    using var qCmd = new OleDbCommand(
                        @"INSERT INTO Questions (StoryID, TierLevel, QuestionType, QuestionText, OptionA, OptionB, OptionC, OptionD, CorrectOption) 
                          VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?)", conn, tx);
                    qCmd.Parameters.AddWithValue("?", story.StoryID);
                    qCmd.Parameters.AddWithValue("?", q.TierLevel);
                    qCmd.Parameters.AddWithValue("?", q.QuestionType);
                    qCmd.Parameters.AddWithValue("?", q.QuestionText);
                    qCmd.Parameters.AddWithValue("?", q.OptionA);
                    qCmd.Parameters.AddWithValue("?", q.OptionB);
                    qCmd.Parameters.AddWithValue("?", q.OptionC);
                    qCmd.Parameters.AddWithValue("?", q.OptionD);
                    qCmd.Parameters.AddWithValue("?", q.CorrectOption);
                    qCmd.ExecuteNonQuery();
                }

                tx.Commit();
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }
    }
}