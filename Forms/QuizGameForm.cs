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
        // =========================================================
        // 1. SESSION & QUIZ STATE FIELDS
        // =========================================================
        private readonly UserAccount _user = UserAccount.CreateGuest();
        private readonly Story _story = new Story();
        private readonly StoryReaderForm? _readerForm;
        private readonly List<QuizQuestion> _questions = new List<QuizQuestion>();

        private int _currentIndex = 0;
        private int _vocabScore = 0;       // Tracks Questions 1–5 (Talasalitaan)
        private int _contextScore = 0;     // Tracks Questions 6–10 (Kalamnan)
        private bool _isAnswerRevealed = false; // False = awaiting answer | True = showing green/red feedback

        private readonly Stopwatch _stopwatch = new Stopwatch();

        // =========================================================
        // 2. CONSTRUCTORS
        // =========================================================
        // Parameterless constructor required by UiTools WinForms Designer
        public QuizGameForm()
        {
            InitializeComponent();
        }

        // Main runtime constructor called from StoryReaderForm Slide 5
        public QuizGameForm(UserAccount user, Story story, StoryReaderForm readerForm) : this()
        {
            _user = user;
            _story = story;
            _readerForm = readerForm;
            _questions = DatabaseHelper.GetQuestionsForStoryAndTier(_story.StoryID, _user.AccountTier);

            Text = $"Kuwento Quiz — {_user.TierDisplayName}";
            UpdateTopBar();
            StartTimer();
            DisplayQuestion();
        }

        // =========================================================
        // 3. TIMER & QUESTION RENDERING
        // =========================================================
        private void StartTimer()
        {
            _stopwatch.Start();
            uiTimer.Start();
        }

        private void UiTimer_Tick(object? sender, EventArgs e)
        {
            TimeSpan ts = _stopwatch.Elapsed;
            lblTimer.Text = $"{ts.Minutes:D2}:{ts.Seconds:D2}";
        }

        // Loads the current question and resets radio button colors/lock state
        private void DisplayQuestion()
        {
            _isAnswerRevealed = false;
            ResetOptionStyles();

            var q = _questions[_currentIndex];
            lblProgress.Text = $"Tanong {_currentIndex + 1} ng {_questions.Count}";
            lblCategoryBadge.Text = q.QuestionType == "Talasalitaan"
                ? "📖 TALASALITAAN (1–5)"
                : "🧠 KALAMNAN (6–10)";

            lblQuestionText.Text = q.QuestionText;
            rbA.Text = $"A. {q.OptionA}";
            rbB.Text = $"B. {q.OptionB}";
            rbC.Text = $"C. {q.OptionC}";
            rbD.Text = $"D. {q.OptionD}";

            btnSubmitAnswer.Text = "Ipasa ang Sagot →";
        }

        // =========================================================
        // 4. TWO-CLICK ANSWER SUBMISSION & FEEDBACK FLOW
        // =========================================================
        private void BtnSubmitAnswer_Click(object? sender, EventArgs e)
        {
            // PHASE 2 (Second Click): Feedback is already visible -> move to next question or ResultForm
            if (_isAnswerRevealed)
            {
                if (_currentIndex < _questions.Count - 1)
                {
                    _currentIndex++;
                    DisplayQuestion();
                }
                else
                {
                    FinishQuizAndOpenResults();
                }
                return;
            }

            // PHASE 1 (First Click): Validate choice, update score, and highlight correct/wrong options
            string selectedOption = GetSelectedOption();
            if (string.IsNullOrEmpty(selectedOption))
            {
                MessageBox.Show("Pumili muna ng sagot bago magpatuloy.", "Walang Napiling Sagot",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var currentQuestion = _questions[_currentIndex];
            bool isCorrect = selectedOption.Equals(currentQuestion.CorrectOption, StringComparison.OrdinalIgnoreCase);

            if (isCorrect)
            {
                // Check both Tagalog and English labels so vocabulary points always register
                bool isVocab = currentQuestion.QuestionType.Equals("Talasalitaan", StringComparison.OrdinalIgnoreCase)
                            || currentQuestion.QuestionType.Equals("Vocabulary", StringComparison.OrdinalIgnoreCase);

                if (isVocab)
                    _vocabScore++;
                else
                    _contextScore++;
            }

            HighlightAnswers(selectedOption, currentQuestion.CorrectOption);
            _isAnswerRevealed = true;

            // Change button label for the second click
            bool isLastQuestion = (_currentIndex == _questions.Count - 1);
            btnSubmitAnswer.Text = isLastQuestion ? "Total na Puntos" : "Susunod na Tanong →";
        }

        // =========================================================
        // 5. QUIZ COMPLETION & RESULT FORM HANDOFF (Needs DB method check)
        // =========================================================
        private void FinishQuizAndOpenResults()
        {
            // Stop both timers so completion time freezes on Question 10
            _stopwatch.Stop();
            uiTimer.Stop();

            int elapsedSeconds = (int)_stopwatch.Elapsed.TotalSeconds;

            //Records game status
            QuizResultSummary summary = DatabaseHelper.RecordCompletedGame(
                _user,
                _story.StoryID,
                _vocabScore,
                _contextScore,
                elapsedSeconds
            );

            // Hand off to ResultForm's 3-argument constructor
            Hide();
            using (var resultForm = new ResultForm(_user, summary, _readerForm!))
            {
                resultForm.ShowDialog();
            }
            Close();
        }

        // =========================================================
        // 6. RADIO BUTTON STYLING & SELECTION HELPERS
        // =========================================================
        private void ResetOptionStyles()
        {
            RadioButton[] options = { rbA, rbB, rbC, rbD };
            foreach (var rb in options)
            {
                rb.AutoCheck = true;
                rb.Checked = false;
                rb.ForeColor = Color.FromArgb(224,224,224);
                rb.Font = new Font(rb.Font, FontStyle.Regular);
            }
        }

        private string GetSelectedOption()
        {
            if (rbA.Checked) return "A";
            if (rbB.Checked) return "B";
            if (rbC.Checked) return "C";
            if (rbD.Checked) return "D";
            return string.Empty;
        }

        private void HighlightAnswers(string selectedOption, string correctOption)
        {
            RadioButton[] options = { rbA, rbB, rbC, rbD };
            string[] letters = { "A", "B", "C", "D" };

            for (int i = 0; i < options.Length; i++)
            {
                // AutoCheck = false locks the selection while keeping colors bright (unlike Enabled = false)
                options[i].AutoCheck = false;

                if (letters[i].Equals(correctOption, StringComparison.OrdinalIgnoreCase))
                {
                    // Green highlight for the correct answer
                    options[i].ForeColor = Color.FromArgb(154, 205, 50);
                    options[i].Font = new Font(options[i].Font, FontStyle.Bold);
                }
                else if (letters[i].Equals(selectedOption, StringComparison.OrdinalIgnoreCase))
                {
                    // Red highlight if the user picked a wrong option
                    options[i].ForeColor = Color.FromArgb(248, 113, 113);
                }
            }
        }

        private void UpdateTopBar()
        {
            lblUserBadge.Text = $"#Kuwento {_story.StoryID}";

            if (_user.IsGuest)
            {
                lblTierBadge.Text = "Guest";
            }
            else
            {
                lblTierBadge.Text = _user.AccountTier switch
                {
                    1 => "Sabik",
                    2 => "Tuklas",
                    3 => "Usisa",
                    _ => "Sabik"
                };
            }
        }
    }
}