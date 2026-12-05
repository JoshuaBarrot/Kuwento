namespace Kuwento.Forms
{
    public partial class ResultForm : System.Windows.Forms.Form
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (this.components != null))
            {
                this.components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblScore = new System.Windows.Forms.Label();
            this.lblBreakdown = new System.Windows.Forms.Label();
            this.pnlStreak = new System.Windows.Forms.Panel();
            this.lblStreak = new System.Windows.Forms.Label();
            this.lblTierStatus = new System.Windows.Forms.Label();
            this.btnDone = new System.Windows.Forms.Button();
            this.pnlStreak.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Arial Rounded MT Bold", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.YellowGreen;
            this.lblTitle.Location = new System.Drawing.Point(33, 34);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(428, 27);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "🎉 Magaling! Daily Challenge Passed!";
            // 
            // lblScore
            // 
            this.lblScore.AutoSize = true;
            this.lblScore.Font = new System.Drawing.Font("Segoe UI Black", 28.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblScore.ForeColor = System.Drawing.Color.White;
            this.lblScore.Location = new System.Drawing.Point(30, 61);
            this.lblScore.Name = "lblScore";
            this.lblScore.Size = new System.Drawing.Size(442, 62);
            this.lblScore.TabIndex = 1;
            this.lblScore.Text = "Total Score: 8 / 10";
            // 
            // lblBreakdown
            // 
            this.lblBreakdown.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBreakdown.ForeColor = System.Drawing.Color.Silver;
            this.lblBreakdown.Location = new System.Drawing.Point(33, 132);
            this.lblBreakdown.Name = "lblBreakdown";
            this.lblBreakdown.Size = new System.Drawing.Size(440, 75);
            this.lblBreakdown.TabIndex = 2;
            this.lblBreakdown.Text = "• Vocabulary Score: 4 / 5\n• Story Context Score: 4 / 5\n• Completion Time: 01:20";
            // 
            // pnlStreak
            // 
            this.pnlStreak.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(31)))), ((int)(((byte)(32)))));
            this.pnlStreak.Controls.Add(this.lblStreak);
            this.pnlStreak.Font = new System.Drawing.Font("Arial Narrow", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlStreak.Location = new System.Drawing.Point(30, 223);
            this.pnlStreak.Name = "pnlStreak";
            this.pnlStreak.Size = new System.Drawing.Size(440, 57);
            this.pnlStreak.TabIndex = 3;
            // 
            // lblStreak
            // 
            this.lblStreak.AutoSize = true;
            this.lblStreak.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            this.lblStreak.ForeColor = System.Drawing.Color.YellowGreen;
            this.lblStreak.Location = new System.Drawing.Point(15, 14);
            this.lblStreak.Name = "lblStreak";
            this.lblStreak.Size = new System.Drawing.Size(388, 28);
            this.lblStreak.TabIndex = 0;
            this.lblStreak.Text = "🔥 Streak Meter: 1 Consecutive Day(s)!";
            // 
            // lblTierStatus
            // 
            this.lblTierStatus.Font = new System.Drawing.Font("Arial", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTierStatus.ForeColor = System.Drawing.Color.Silver;
            this.lblTierStatus.Location = new System.Drawing.Point(30, 299);
            this.lblTierStatus.Name = "lblTierStatus";
            this.lblTierStatus.Size = new System.Drawing.Size(440, 26);
            this.lblTierStatus.TabIndex = 4;
            this.lblTierStatus.Text = "Current Tier: Tier 1: Sabik (Score 7+ to advance)";
            this.lblTierStatus.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // btnDone
            // 
            this.btnDone.BackColor = System.Drawing.Color.YellowGreen;
            this.btnDone.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDone.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnDone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(19)))), ((int)(((byte)(20)))));
            this.btnDone.Location = new System.Drawing.Point(30, 361);
            this.btnDone.Name = "btnDone";
            this.btnDone.Size = new System.Drawing.Size(440, 52);
            this.btnDone.TabIndex = 5;
            this.btnDone.Text = "Return to Daily Story";
            this.btnDone.UseVisualStyleBackColor = false;
            this.btnDone.Click += new System.EventHandler(this.BtnDone_Click);
            // 
            // ResultForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(19)))), ((int)(((byte)(20)))));
            this.ClientSize = new System.Drawing.Size(504, 452);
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

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblScore;
        private System.Windows.Forms.Label lblBreakdown;
        private System.Windows.Forms.Panel pnlStreak;
        private System.Windows.Forms.Label lblStreak;
        private System.Windows.Forms.Label lblTierStatus;
        private System.Windows.Forms.Button btnDone;
    }
}