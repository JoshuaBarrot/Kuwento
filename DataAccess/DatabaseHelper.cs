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