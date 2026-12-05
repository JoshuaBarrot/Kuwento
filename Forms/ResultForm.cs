using System;
using System.Drawing;
using System.Windows.Forms;
using Kuwento.Models;
using Kuwento.DataAccess;

namespace Kuwento.Forms
{
    public partial class ResultForm : Form
    {
        private readonly UserAccount _user = UserAccount.CreateGuest();
        private readonly QuizResultSummary _summary = new QuizResultSummary();
        private readonly StoryReaderForm? _readerForm;

        // Parameterless constructor required by UiTools WinForms Designer
        public ResultForm()
        {
            InitializeComponent();
        }

        // 3-argument constructor called by QuizGameForm after completing a quiz
        public ResultForm(UserAccount user, QuizResultSummary summary, StoryReaderForm readerForm)
        {
            InitializeComponent();
            _user = user;
            _summary = summary;
            _readerForm = readerForm;

            PopulateResults();
        }

        // 5-argument constructor overload used when StoryReaderForm opens ResultForm in review-only mode
        public ResultForm(UserAccount user, Story story, int score, StoryReaderForm readerForm, bool isReviewOnly = false)
        {
            InitializeComponent();
            _user = user;
            _readerForm = readerForm;

            _summary = new()
            {
                TotalScore = score,
                UpdatedStreak = user.StreakCount,
                PreviousTier = user.AccountTier
            };

            PopulateResults();

            if (isReviewOnly)
            {
                lblTitle.Text = "✅ Daily Challenge Already Completed!";
                lblBreakdown.Text = "• Status: Score already recorded today (1 attempt per day)\n• Come back tomorrow for the next Kuwento!";
            }
        }
 

        private void PopulateResults()
        {
            lblTitle.Text = _summary.TotalScore >= 7 ? "🎉 Magaling! Daily Challenge Passed!" : "📘 Good Effort! Keep Reading!";
            lblTitle.ForeColor = _summary.TotalScore >= 7 ? Color.FromArgb(22, 163, 74) : Color.FromArgb(25, 95, 165);

            lblScore.Text = $"Total Score: {_summary.TotalScore} / 10";
            lblBreakdown.Text = $"• Vocabulary Score: {_summary.VocabularyScore} / 5\n• Story Context Score: {_summary.ContextScore} / 5\n• Completion Time: {_summary.ElapsedSeconds / 60:D2}:{_summary.ElapsedSeconds % 60:D2}";

            lblStreak.Text = _user.IsGuest
                ? "⚠️ Guest Mode — Daily Streak is not recorded!"
                : $"🔥 Streak Meter: {_summary.UpdatedStreak} Consecutive Day(s)!";
            if(_user.IsGuest) lblStreak.ForeColor = Color.FromArgb(194, 65, 12);

            string tierMessage;
            if (_user.IsGuest)
            {
                tierMessage = "🔒 You cannot level up in Guest Mode.\nLog in or create an account to save your streak and advance tiers!";
            }
            else if (_summary.Promoted)
            {
                tierMessage = $"⬆️ TIER UP! Promoted from Tier {_summary.PreviousTier} to {_user.TierDisplayName}!";
            }
            else if (_user.AccountTier == 3)
            {
                tierMessage = "🏆 Maximum Tier Reached: Tier 3: Usisa";
            }
            else
            {
                tierMessage = $"Current Tier: {_user.TierDisplayName} (Score 7+ to advance)";
            }

            lblTierStatus.Text = tierMessage;
            lblTierStatus.ForeColor = _user.IsGuest
                ? Color.FromArgb(185, 28, 28)
                : (_summary.Promoted ? Color.FromArgb(124, 58, 237) : Color.FromArgb(30, 41, 59));
        }

        private void BtnDone_Click(object? sender, EventArgs e)
        {
            Close();
            _readerForm?.ResetToStart();
        }
    }
}