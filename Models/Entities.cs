using System;
//define entities, user classes, program classes
namespace Kuwento.Models
{
    public class UserAccount
    {
        //Fields & properties
        public int UserID { get; set; }
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public int AccountTier { get; set; } // 1 = Sabik, 2 = Tuklas, 3 = Usisa
        public int StreakCount { get; set; }
        public string LastPlayedDate { get; set; } = string.Empty;

        //methods
        public bool IsGuest => UserID == -1;

        public string TierDisplayName => AccountTier switch
        {
            1 => "Tier 1: Sabik",
            2 => "Tier 2: Tuklas",
            3 => "Tier 3: Usisa",
            _ => "Tier 1: Sabik"
        };

        public bool HasPlayedToday => LastPlayedDate == DateTime.Today.ToString("yyyy-MM-dd");

        //Constructor
        public static UserAccount CreateGuest() => new UserAccount
        {
            UserID = -1,
            Username = "Guest",
            AccountTier = 1,
            StreakCount = 0,
            LastPlayedDate = string.Empty
        };
    }

    public class Story
    {
        public int StoryID { get; set; }
        public string Title { get; set; } = string.Empty;
        public string[] Slides { get; set; } = new string[5];
    }

    public class DictionaryEntry
    {
        public string FilipinoWord { get; set; } = string.Empty;
        public string EnglishDefinition { get; set; } = string.Empty;
        public string EnglishSynonyms { get; set; } = string.Empty;
    }

    public class QuizQuestion
    {
        public int QuestionID { get; set; }
        public int StoryID { get; set; }
        public int TierLevel { get; set; }
        public string QuestionType { get; set; } = string.Empty; // "Vocabulary" or "Context"
        public string QuestionText { get; set; } = string.Empty;
        public string OptionA { get; set; } = string.Empty;
        public string OptionB { get; set; } = string.Empty;
        public string OptionC { get; set; } = string.Empty;
        public string OptionD { get; set; } = string.Empty;
        public string CorrectOption { get; set; } = string.Empty; // "A", "B", "C", "D"
    }

    public class QuizResultSummary
    {
        public int TotalScore { get; set; }
        public int VocabularyScore { get; set; }
        public int ContextScore { get; set; }
        public int ElapsedSeconds { get; set; }
        public int PreviousTier { get; set; }
        public int NewTier { get; set; }
        public int UpdatedStreak { get; set; } //no longest streak
        public bool Promoted => NewTier > PreviousTier; //check if viable for tier level-up, no leveling down system
    }
}