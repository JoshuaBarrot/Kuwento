using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using Kuwento.DataAccess;
using Kuwento.Models;

namespace Kuwento.Forms
{
    public partial class QuizGameForm : Form
    {
        private readonly UserAccount _user = UserAccount.CreateGuest();
        private readonly Story _story = new Story();
        private readonly StoryReaderForm? _readerForm;
        private readonly List<QuizQuestion> _questions = new List<QuizQuestion>();

        private int _currentIndex = 0;
        private int _vocabScore = 0;
        private int _contextScore = 0;

        private readonly Stopwatch _stopwatch = new Stopwatch();

        // Parameterless constructor required by UiTools WinForms Designer
        public QuizGameForm()
        {
            InitializeComponent();
        }

        public QuizGameForm(UserAccount user, Story story, StoryReaderForm readerForm) : this()
        {
            _user = user;
            _story = story;
            _readerForm = readerForm;
            _questions = DatabaseHelper.GetQuestionsForStoryAndTier(_story.StoryID, _user.AccountTier);

            Text = $"Kuwento Quiz — {_user.TierDisplayName}";
            StartTimer();
            DisplayQuestion();
        }

        private void StartTimer()
        {
            _stopwatch.Start();
            uiTimer.Start();
        }

        private void UiTimer_Tick(object? sender, EventArgs e)
        {
            TimeSpan ts = _stopwatch.Elapsed;
            lblTimer.Text = $"⏱ Time: {ts.Minutes:D2}:{ts.Seconds:D2}";
        }

        private void DisplayQuestion()
        {
            if (_questions.Count == 0) return;

            QuizQuestion q = _questions[_currentIndex];
            lblProgress.Text = $"Question {_currentIndex + 1} of {_questions.Count}";
            lblCategoryBadge.Text = q.QuestionType == "Vocabulary" ? "📖 VOCABULARY (1–5)" : "🧠 STORY CONTEXT (6–10)";
            lblCategoryBadge.BackColor = q.QuestionType == "Vocabulary" ? Color.FromArgb(37, 99, 235) : Color.FromArgb(124, 58, 237);

            lblQuestionText.Text = q.QuestionText;
            rbA.Text = $"A. {q.OptionA}";
            rbB.Text = $"B. {q.OptionB}";
            rbC.Text = $"C. {q.OptionC}";
            rbD.Text = $"D. {q.OptionD}";

            rbA.Checked = rbB.Checked = rbC.Checked = rbD.Checked = false;
            btnSubmitAnswer.Text = (_currentIndex == _questions.Count - 1) ? "Finish & View Results ✓" : "Next Question →";
        }

        private void BtnSubmitAnswer_Click(object? sender, EventArgs e)
        {
            string selected = rbA.Checked ? "A" : rbB.Checked ? "B" : rbC.Checked ? "C" : rbD.Checked ? "D" : string.Empty;
            if (string.IsNullOrEmpty(selected))
            {
                MessageBox.Show("Please select an answer before proceeding.", "Select Option", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            QuizQuestion current = _questions[_currentIndex];
            if (selected == current.CorrectOption)
            {
                if (current.QuestionType == "Vocabulary") _vocabScore++;
                else _contextScore++;
            }

            _currentIndex++;
            if (_currentIndex < _questions.Count)
            {
                DisplayQuestion();
            }
            else
            {
                _stopwatch.Stop();
                uiTimer.Stop();

                int elapsedSecs = Math.Max(1, (int)_stopwatch.Elapsed.TotalSeconds);
                QuizResultSummary summary;

                if (_user.IsGuest)
                {
                    summary = new QuizResultSummary
                    {
                        TotalScore = _vocabScore + _contextScore,
                        VocabularyScore = _vocabScore,
                        ContextScore = _contextScore,
                        ElapsedSeconds = elapsedSecs,
                        PreviousTier = 1,
                        NewTier = 1,
                        UpdatedStreak = 0
                    };
                }
                else
                {
                    summary = DatabaseHelper.RecordCompletedGame(_user, _story.StoryID, _vocabScore, _contextScore, elapsedSecs);
                }

                Close();
                if (_readerForm != null)
                {
                    var resultForm = new ResultForm(_user, summary, _readerForm);
                    resultForm.Show();
                }
            }
        }
    }
}