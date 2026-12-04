using System;
using System.Data;
using System.Data.OleDb;

namespace Kuwento.DataAccess
{
    public static class DatabaseSeeder
    {
        public static void InitializeDatabase()
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();

            EnsureTablesExist(conn);
        }

        private static bool TableExists(OleDbConnection conn, string tableName)
        {
            DataTable schema = conn.GetOleDbSchemaTable(
                OleDbSchemaGuid.Tables,
                new object?[] { null, null, tableName, "TABLE" })!;
            return schema.Rows.Count > 0;
        }

        private static void EnsureTablesExist(OleDbConnection conn)
        {
            if (!TableExists(conn, "Users"))
            {
                ExecuteNonQuery(conn, @"CREATE TABLE Users (
                    UserID AUTOINCREMENT PRIMARY KEY,
                    Username TEXT(50),
                    PasswordHash TEXT(100),
                    AccountTier LONG,
                    StreakCount LONG,
                    LastPlayedDate TEXT(20)
                )");
            }

            if (!TableExists(conn, "Stories"))
            {
                ExecuteNonQuery(conn, @"CREATE TABLE Stories (
                    StoryID LONG PRIMARY KEY,
                    Title TEXT(150),
                    Slide1 MEMO,
                    Slide2 MEMO,
                    Slide3 MEMO,
                    Slide4 MEMO,
                    Slide5 MEMO
                )");
            }

            if (!TableExists(conn, "DictionaryWords"))
            {
                ExecuteNonQuery(conn, @"CREATE TABLE DictionaryWords (
                    WordID AUTOINCREMENT PRIMARY KEY,
                    FilipinoWord TEXT(80),
                    EnglishDefinition TEXT(255),
                    EnglishSynonyms TEXT(255)
                )");
            }

            if (!TableExists(conn, "Questions"))
            {
                ExecuteNonQuery(conn, @"CREATE TABLE Questions (
                    QuestionID AUTOINCREMENT PRIMARY KEY,
                    StoryID LONG,
                    TierLevel LONG,
                    QuestionType TEXT(20),
                    QuestionText MEMO,
                    OptionA TEXT(255),
                    OptionB TEXT(255),
                    OptionC TEXT(255),
                    OptionD TEXT(255),
                    CorrectOption TEXT(5)
                )");
            }

            if (!TableExists(conn, "GameHistory"))
            {
                ExecuteNonQuery(conn, @"CREATE TABLE GameHistory (
                    HistoryID AUTOINCREMENT PRIMARY KEY,
                    UserID LONG,
                    StoryID LONG,
                    TierPlayed LONG,
                    Score LONG,
                    ElapsedSeconds LONG,
                    PlayedDate TEXT(20)
                )");
            }
        }

        private static void ExecuteNonQuery(OleDbConnection conn, string sql)
        {
            using var cmd = new OleDbCommand(sql, conn);
            cmd.ExecuteNonQuery();
        }
    }
}