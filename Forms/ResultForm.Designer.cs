namespace Kuwento.Forms
{
    partial class ResultForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblScore;
        private System.Windows.Forms.Label lblBreakdown;
        private System.Windows.Forms.Panel pnlStreak;
        private System.Windows.Forms.Label lblStreak;
        private System.Windows.Forms.Label lblTierStatus;
        private System.Windows.Forms.Button btnDone;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblScore = new System.Windows.Forms.Label();
            this.lblBreakdown = new System.Windows.Forms.Label();
            this.pnlStreak = new System.Windows.Forms.Panel();
            this.lblStreak = new System.Windows.Forms.Label();
            this.lblTierStatus = new System.Windows.Forms.Label();
            this.btnDone = new System.Windows.Forms.Button();
            this.pnlStreak.SuspendLayout();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.lblTitle.Location = new System.Drawing.Point(30, 22);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(366, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "🎉 Magaling! Daily Challenge Passed!";

            // lblScore
            this.lblScore.AutoSize = true;
            this.lblScore.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblScore.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblScore.Location = new System.Drawing.Point(30, 68);
            this.lblScore.Name = "lblScore";
            this.lblScore.Size = new System.Drawing.Size(262, 41);
            this.lblScore.TabIndex = 1;
            this.lblScore.Text = "Total Score: 8 / 10";

            // lblBreakdown
            this.lblBreakdown.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblBreakdown.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblBreakdown.Location = new System.Drawing.Point(35, 118);
            this.lblBreakdown.Name = "lblBreakdown";
            this.lblBreakdown.Size = new System.Drawing.Size(440, 75);
            this.lblBreakdown.TabIndex = 2;
            this.lblBreakdown.Text = "• Vocabulary Score: 4 / 5\n• Story Context Score: 4 / 5\n• Completion Time: 01:20";

            // pnlStreak
            this.pnlStreak.BackColor = System.Drawing.Color.FromArgb(255, 247, 237);
            this.pnlStreak.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlStreak.Controls.Add(this.lblStreak);
            this.pnlStreak.Location = new System.Drawing.Point(30, 200);
            this.pnlStreak.Name = "pnlStreak";
            this.pnlStreak.Size = new System.Drawing.Size(440, 55);
            this.pnlStreak.TabIndex = 3;

            // lblStreak
            this.lblStreak.AutoSize = true;
            this.lblStreak.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            this.lblStreak.ForeColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.lblStreak.Location = new System.Drawing.Point(15, 14);
            this.lblStreak.Name = "lblStreak";
            this.lblStreak.Size = new System.Drawing.Size(324, 21);
            this.lblStreak.TabIndex = 0;
            this.lblStreak.Text = "🔥 Streak Meter: 1 Consecutive Day(s)!";

            // lblTierStatus
            this.lblTierStatus.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblTierStatus.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblTierStatus.Location = new System.Drawing.Point(30, 270);
            this.lblTierStatus.Name = "lblTierStatus";
            this.lblTierStatus.Size = new System.Drawing.Size(440, 45);
            this.lblTierStatus.TabIndex = 4;
            this.lblTierStatus.Text = "Current Tier: Tier 1: Sabik (Score 7+ to advance)";

            // btnDone
            this.btnDone.BackColor = System.Drawing.Color.FromArgb(25, 95, 165);
            this.btnDone.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDone.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnDone.ForeColor = System.Drawing.Color.White;
            this.btnDone.Location = new System.Drawing.Point(30, 335);
            this.btnDone.Name = "btnDone";
            this.btnDone.Size = new System.Drawing.Size(440, 45);
            this.btnDone.TabIndex = 5;
            this.btnDone.Text = "Return to Daily Story";
            this.btnDone.UseVisualStyleBackColor = false;
            this.btnDone.Click += new System.EventHandler(this.BtnDone_Click);

            // ResultForm
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(504, 411);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblScore);
            this.Controls.Add(this.lblBreakdown);
            this.Controls.Add(this.pnlStreak);
            this.Controls.Add(this.lblTierStatus);
            this.Controls.Add(this.btnDone);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "ResultForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Kuwento - Daily Challenge Results";
            this.pnlStreak.ResumeLayout(false);
            this.pnlStreak.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}