using System;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Kuwento.DataAccess;
using Kuwento.Models;

namespace Kuwento.Forms
{
    public partial class StoryReaderForm : Form
    {
        private UserAccount _user = UserAccount.CreateGuest();
        private int? _completedTodayScore = null;
        private readonly Story _story = new Story();
        private int _currentSlideIndex = 0;

        // Parameterless constructor required by UiTools WinForms Designer
        public StoryReaderForm()
        {
            InitializeComponent();
        }

        public StoryReaderForm(UserAccount user, Story story) : this()
        {
            _user = user;
            _story = story;

            lblStoryTitle.Text = _story.Title;
            pnlDictionaryHover.Visible = false;
            pnlDictionaryHover.BringToFront();

            RefreshUserSession();
            LoadSlide();
        }

        private void StoryReaderForm_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.Control && e.Shift && e.KeyCode == Keys.D)
            {
                using var devForm = new DeveloperContentForm();
                devForm.ShowDialog(this);
            }
        }

       private void RefreshUserSession()
        {
            lblUserBadge.Text = $"#Kuwento {_story.StoryID}";

            if (_user.IsGuest)
            {
                _completedTodayScore = null;
                btnLoginLogout.Text = "👤 Log In";
                lblTierBadge.Text = "Log in to unlock tiers";
            }
            else
            {
                _completedTodayScore = DatabaseHelper.GetCompletedTodayScore(_user.UserID, _story.StoryID);
                btnLoginLogout.Text = "👤 Log Out";

                string tierName = _user.AccountTier switch
                {
                    1 => "Sabik",
                    2 => "Tuklas",
                    3 => "Usisa",
                    _ => "Sabik"
                };

                lblTierBadge.Text = $"{_user.Username}: {tierName}";
            }

            LoadSlide();
        }

        private void BtnLoginLogout_Click(object? sender, EventArgs e)
        {
            if (!_user.IsGuest)
            {
                if (MessageBox.Show("Log out and return to Guest Mode?", "Confirm Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    _user = UserAccount.CreateGuest();
                    RefreshUserSession();
                }
                return;
            }

            using var loginForm = new LoginForm();
            if (loginForm.ShowDialog() == DialogResult.OK && loginForm.AuthenticatedUser != null)
            {
                _user = loginForm.AuthenticatedUser;
                RefreshUserSession();
                MessageBox.Show($"Maligayang pagdating, {_user.Username}! (Streak: {_user.StreakCount} days, {_user.TierDisplayName})", "Logged In", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void LoadSlide()
        {
            pnlDictionaryHover.Visible = false;
            lblSlideCounter.Text = $"Pahina {_currentSlideIndex + 1} ng 5";
            rtbSlideText.Text = "\n  " + _story.Slides[_currentSlideIndex];
            btnPrev.Enabled = _currentSlideIndex > 0;

            if (_currentSlideIndex == 4)
            {
                btnNext.Text = _completedTodayScore.HasValue
                    ? "Tignan ang iyong puntos ngayon →"
                    : "Simulan ang Quiz →";
            }
            else
            {
                btnNext.Text = "Sunod na Pahina →";
            }
        }

        private void BtnCloseHover_Click(object? sender, EventArgs e)
        {
            pnlDictionaryHover.Visible = false;
        }

        private async void RtbSlideText_MouseClick(object? sender, MouseEventArgs e)
        {
            int charIndex = rtbSlideText.GetCharIndexFromPosition(e.Location);
            string text = rtbSlideText.Text;
            if (charIndex < 0 || charIndex >= text.Length) return;

            int start = charIndex;
            while (start > 0 && (char.IsLetter(text[start - 1]) || text[start - 1] == '-'))
                start--;

            int end = charIndex;
            while (end < text.Length && (char.IsLetter(text[end]) || text[end] == '-'))
                end++;

            string clickedWord = Regex.Replace(text.Substring(start, end - start), @"^[^a-zA-Z]+|[^a-zA-Z]+$", "");
            if (string.IsNullOrWhiteSpace(clickedWord))
            {
                pnlDictionaryHover.Visible = false;
                return;
            }

            Point clickOnForm = PointToClient(rtbSlideText.PointToScreen(e.Location));
            int panelX = Math.Min(clickOnForm.X + 10, ClientSize.Width - pnlDictionaryHover.Width - 15);
            int panelY = Math.Min(clickOnForm.Y + 15, ClientSize.Height - pnlDictionaryHover.Height - 15);
            pnlDictionaryHover.Location = new Point(Math.Max(15, panelX), Math.Max(15, panelY));
            lblDictWord.Text = clickedWord.ToUpperInvariant();
            lblDictDef.Text = "Looking up definition...";
            lblDictSyn.Text = "";
            pnlDictionaryHover.Visible = true;
            pnlDictionaryHover.BringToFront();

            DictionaryEntry? entry = await DatabaseHelper.LookupWordAsync(clickedWord);

            if (entry != null)
            {
                lblDictDef.Text = $"Definition: {entry.EnglishDefinition}";
                lblDictSyn.Text = $"Synonyms: {entry.EnglishSynonyms}";
            }
            else
            {
                lblDictDef.Text = "Definition: No dictionary entry found (may be a proper name or particle).";
                lblDictSyn.Text = "Synonyms: N/A";
            }
        }

        private void BtnPrev_Click(object? sender, EventArgs e)
        {
            if (_currentSlideIndex > 0)
            {
                _currentSlideIndex--;
                LoadSlide();
            }
        }

        private void BtnNext_Click(object? sender, EventArgs e)
        {
            if (_currentSlideIndex < 4)
            {
                _currentSlideIndex++;
                LoadSlide();
                return;
            }

            // Slide 5 finished: if logged-in user already played today, open ResultForm directly
            if (!_user.IsGuest && _completedTodayScore.HasValue)
            {
                this.Hide();
                using (var resultForm = new ResultForm(_user, _story, _completedTodayScore.Value, this, isReviewOnly: true))
                {
                    resultForm.ShowDialog();
                }
                this.Show();
                return;
            }

            // Otherwise, start the 10-question quiz normally (passing 'this' as readerForm)
            this.Hide();
            using (var quizForm = new QuizGameForm(_user, _story, this))
            {
                quizForm.ShowDialog();
            }

            // Re-check database after returning from QuizGameForm so they cannot replay immediately
            RefreshUserSession();
            this.Show();
        }

        public void ResetToStart()
        {
            _currentSlideIndex = 0;
            RefreshUserSession();
            Show();
        }

        private void PnlTopBar_Paint(object sender, System.Windows.Forms.PaintEventArgs e)
        {

        }

    }
}