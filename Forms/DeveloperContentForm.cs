using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;
using Kuwento.DataAccess;
using Kuwento.Models;

namespace Kuwento.Forms
{
    public partial class DeveloperContentForm : Form
    {
        // Replace "DevMaster2026!" with your private password before publishing
        private static readonly string DeveloperKeyHash = DatabaseHelper.HashPassword("DevMaster2026!");

        public DeveloperContentForm()
        {
            InitializeComponent();
        }

        private void DeveloperContentForm_Load(object? sender, EventArgs e)
        {
            // Skip authentication prompt and DB query when opened in UiTools Visual Designer
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode)
            {
                return;
            }

            if (!VerifyDeveloperAccess())
            {
                Close();
                return;
            }

            int nextId = DatabaseHelper.GetNextStoryId();
            Text = $"Kuwento Developer Portal — Add Story #{nextId}";
            lblTitle.Text = $"New Story #{nextId} Title (Filipino):";
            btnPublish.Text = $"Publish Story #{nextId} & 30 Questions to Database";
        }

        private bool VerifyDeveloperAccess()
        {
            using var prompt = new Form
            {
                Text = "Developer Authentication Required",
                Size = new Size(380, 170),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var lbl = new Label { Text = "Enter Developer Master Key:", Location = new Point(20, 18), AutoSize = true };
            var txtKey = new TextBox { Location = new Point(20, 44), Width = 320, UseSystemPasswordChar = true };
            var btnOk = new Button { Text = "Unlock", Location = new Point(240, 82), Width = 100, DialogResult = DialogResult.OK };
            prompt.Controls.AddRange(new Control[] { lbl, txtKey, btnOk });
            prompt.AcceptButton = btnOk;

            if (prompt.ShowDialog() != DialogResult.OK) return false;

            if (DatabaseHelper.HashPassword(txtKey.Text) != DeveloperKeyHash)
            {
                MessageBox.Show("Access Denied: Invalid Developer Master Key.", "Unauthorized", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }

        private void BtnPublish_Click(object? sender, EventArgs e)
        {
            TextBox[] slideBoxes = { txtSlide1, txtSlide2, txtSlide3, txtSlide4, txtSlide5 };

            if (string.IsNullOrWhiteSpace(txtStoryTitle.Text) || slideBoxes.Any(s => string.IsNullOrWhiteSpace(s.Text)))
            {
                MessageBox.Show("Please fill out the Story Title and all 5 Slides.", "Incomplete Story", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var questions = JsonSerializer.Deserialize<List<QuizQuestion>>(txtQuestionsJson.Text, options);

                if (questions == null || questions.Count != 30)
                {
                    MessageBox.Show($"Expected exactly 30 questions (10 per tier), but parsed {questions?.Count ?? 0}.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                for (int tier = 1; tier <= 3; tier++)
                {
                    int vocabCount = questions.Count(q => q.TierLevel == tier && q.QuestionType == "Vocabulary");
                    int contextCount = questions.Count(q => q.TierLevel == tier && q.QuestionType == "Context");
                    if (vocabCount != 5 || contextCount != 5)
                    {
                        MessageBox.Show($"Tier {tier} must have 5 Vocabulary and 5 Context questions (found {vocabCount} Vocab, {contextCount} Context).", "Tier Balance Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                var newStory = new Story
                {
                    StoryID = DatabaseHelper.GetNextStoryId(),
                    Title = txtStoryTitle.Text.Trim(),
                    Slides = slideBoxes.Select(s => s.Text.Trim()).ToArray()
                };

                DatabaseHelper.InsertNewStoryWithQuestions(newStory, questions);
                MessageBox.Show($"Story #{newStory.StoryID} (\"{newStory.Title}\") and all 30 questions published successfully!", "Published", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to publish story:\n{ex.Message}", "Publish Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}