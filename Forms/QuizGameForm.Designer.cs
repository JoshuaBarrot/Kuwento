namespace Kuwento.Forms
{
    public partial class QuizGameForm : System.Windows.Forms.Form
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components;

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
            this.uiTimer = new System.Windows.Forms.Timer(this.components);
            this.lblProgress = new System.Windows.Forms.Label();
            this.lblTimer = new System.Windows.Forms.Label();
            this.lblCategoryBadge = new System.Windows.Forms.Label();
            this.lblQuestionText = new System.Windows.Forms.Label();
            this.rbA = new System.Windows.Forms.RadioButton();
            this.rbB = new System.Windows.Forms.RadioButton();
            this.rbC = new System.Windows.Forms.RadioButton();
            this.rbD = new System.Windows.Forms.RadioButton();
            this.btnSubmitAnswer = new System.Windows.Forms.Button();
            this.pnlTopBar = new System.Windows.Forms.Panel();
            this.lblUserBadge = new System.Windows.Forms.Label();
            this.lblTierBadge = new System.Windows.Forms.Label();
            this.pnlTopBar.SuspendLayout();
            this.SuspendLayout();
            // 
            // uiTimer
            // 
            this.uiTimer.Interval = 500;
            this.uiTimer.Tick += new System.EventHandler(this.UiTimer_Tick);
            // 
            // lblProgress
            // 
            this.lblProgress.AutoSize = true;
            this.lblProgress.Font = new System.Drawing.Font("Arial Rounded MT Bold", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProgress.ForeColor = System.Drawing.Color.Silver;
            this.lblProgress.Location = new System.Drawing.Point(30, 79);
            this.lblProgress.Name = "lblProgress";
            this.lblProgress.Size = new System.Drawing.Size(240, 34);
            this.lblProgress.TabIndex = 0;
            this.lblProgress.Text = "Tanong 1 ng 10";
            // 
            // lblTimer
            // 
            this.lblTimer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTimer.AutoSize = true;
            this.lblTimer.Font = new System.Drawing.Font("Arial Rounded MT Bold", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTimer.ForeColor = System.Drawing.Color.ForestGreen;
            this.lblTimer.Location = new System.Drawing.Point(1094, 102);
            this.lblTimer.Name = "lblTimer";
            this.lblTimer.Size = new System.Drawing.Size(119, 43);
            this.lblTimer.TabIndex = 1;
            this.lblTimer.Text = "00:00";
            // 
            // lblCategoryBadge
            // 
            this.lblCategoryBadge.AutoSize = true;
            this.lblCategoryBadge.BackColor = System.Drawing.Color.Silver;
            this.lblCategoryBadge.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCategoryBadge.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(19)))), ((int)(((byte)(20)))));
            this.lblCategoryBadge.Location = new System.Drawing.Point(35, 122);
            this.lblCategoryBadge.Name = "lblCategoryBadge";
            this.lblCategoryBadge.Padding = new System.Windows.Forms.Padding(8, 3, 8, 3);
            this.lblCategoryBadge.Size = new System.Drawing.Size(211, 25);
            this.lblCategoryBadge.TabIndex = 2;
            this.lblCategoryBadge.Text = "📖 TALASALITAAN (1–5)";
            // 
            // lblQuestionText
            // 
            this.lblQuestionText.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.lblQuestionText.Font = new System.Drawing.Font("Arial Rounded MT Bold", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuestionText.ForeColor = System.Drawing.Color.White;
            this.lblQuestionText.Location = new System.Drawing.Point(30, 200);
            this.lblQuestionText.Name = "lblQuestionText";
            this.lblQuestionText.Size = new System.Drawing.Size(1183, 77);
            this.lblQuestionText.TabIndex = 3;
            this.lblQuestionText.Text = "Question prompt text appears here.";
            // 
            // rbA
            // 
            this.rbA.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.rbA.Font = new System.Drawing.Font("Arial", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbA.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.rbA.Location = new System.Drawing.Point(53, 299);
            this.rbA.Name = "rbA";
            this.rbA.Size = new System.Drawing.Size(1160, 34);
            this.rbA.TabIndex = 4;
            this.rbA.Text = "A. Option A";
            // 
            // rbB
            // 
            this.rbB.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.rbB.Font = new System.Drawing.Font("Arial", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbB.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.rbB.Location = new System.Drawing.Point(53, 354);
            this.rbB.Name = "rbB";
            this.rbB.Size = new System.Drawing.Size(1160, 42);
            this.rbB.TabIndex = 5;
            this.rbB.Text = "B. Option B";
            // 
            // rbC
            // 
            this.rbC.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.rbC.Font = new System.Drawing.Font("Arial", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbC.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.rbC.Location = new System.Drawing.Point(53, 417);
            this.rbC.Name = "rbC";
            this.rbC.Size = new System.Drawing.Size(1160, 32);
            this.rbC.TabIndex = 6;
            this.rbC.Text = "C. Option C";
            // 
            // rbD
            // 
            this.rbD.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.rbD.Font = new System.Drawing.Font("Arial", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbD.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.rbD.Location = new System.Drawing.Point(53, 470);
            this.rbD.Name = "rbD";
            this.rbD.Size = new System.Drawing.Size(1160, 32);
            this.rbD.TabIndex = 7;
            this.rbD.Text = "D. Option D";
            // 
            // btnSubmitAnswer
            // 
            this.btnSubmitAnswer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSubmitAnswer.BackColor = System.Drawing.Color.YellowGreen;
            this.btnSubmitAnswer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSubmitAnswer.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSubmitAnswer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(19)))), ((int)(((byte)(20)))));
            this.btnSubmitAnswer.Location = new System.Drawing.Point(1023, 554);
            this.btnSubmitAnswer.Name = "btnSubmitAnswer";
            this.btnSubmitAnswer.Size = new System.Drawing.Size(190, 44);
            this.btnSubmitAnswer.TabIndex = 8;
            this.btnSubmitAnswer.Text = "Ipasa ang Sagot →";
            this.btnSubmitAnswer.UseVisualStyleBackColor = false;
            this.btnSubmitAnswer.Click += new System.EventHandler(this.BtnSubmitAnswer_Click);
            // 
            // pnlTopBar
            // 
            this.pnlTopBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(31)))), ((int)(((byte)(32)))));
            this.pnlTopBar.Controls.Add(this.lblUserBadge);
            this.pnlTopBar.Controls.Add(this.lblTierBadge);
            this.pnlTopBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopBar.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.pnlTopBar.Location = new System.Drawing.Point(0, 0);
            this.pnlTopBar.Name = "pnlTopBar";
            this.pnlTopBar.Size = new System.Drawing.Size(1262, 48);
            this.pnlTopBar.TabIndex = 9;
            // 
            // lblUserBadge
            // 
            this.lblUserBadge.AutoSize = true;
            this.lblUserBadge.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUserBadge.ForeColor = System.Drawing.Color.DarkGray;
            this.lblUserBadge.Location = new System.Drawing.Point(12, 14);
            this.lblUserBadge.Name = "lblUserBadge";
            this.lblUserBadge.Size = new System.Drawing.Size(90, 23);
            this.lblUserBadge.TabIndex = 0;
            this.lblUserBadge.Text = "#Kwento 1";
            // 
            // lblTierBadge
            // 
            this.lblTierBadge.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTierBadge.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTierBadge.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.lblTierBadge.Location = new System.Drawing.Point(1030, 14);
            this.lblTierBadge.Name = "lblTierBadge";
            this.lblTierBadge.Size = new System.Drawing.Size(220, 22);
            this.lblTierBadge.TabIndex = 1;
            this.lblTierBadge.Text = "Log in to unlock tiers";
            this.lblTierBadge.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // QuizGameForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(19)))), ((int)(((byte)(20)))));
            this.ClientSize = new System.Drawing.Size(1262, 673);
            this.Controls.Add(this.pnlTopBar);
            this.Controls.Add(this.lblProgress);
            this.Controls.Add(this.lblTimer);
            this.Controls.Add(this.lblCategoryBadge);
            this.Controls.Add(this.lblQuestionText);
            this.Controls.Add(this.rbA);
            this.Controls.Add(this.rbB);
            this.Controls.Add(this.rbC);
            this.Controls.Add(this.rbD);
            this.Controls.Add(this.btnSubmitAnswer);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "QuizGameForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Kuwento Quiz — Tier 1: Sabik";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.pnlTopBar.ResumeLayout(false);
            this.pnlTopBar.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Timer uiTimer;
        private System.Windows.Forms.Label lblProgress;
        private System.Windows.Forms.Label lblTimer;
        private System.Windows.Forms.Label lblCategoryBadge;
        private System.Windows.Forms.Label lblQuestionText;
        private System.Windows.Forms.RadioButton rbA;
        private System.Windows.Forms.RadioButton rbB;
        private System.Windows.Forms.RadioButton rbC;
        private System.Windows.Forms.RadioButton rbD;
        private System.Windows.Forms.Button btnSubmitAnswer;
        private System.Windows.Forms.Panel pnlTopBar;
        private System.Windows.Forms.Label lblUserBadge;
        private System.Windows.Forms.Label lblTierBadge;
    }
}