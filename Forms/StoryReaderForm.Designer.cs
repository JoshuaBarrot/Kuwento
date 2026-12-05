namespace Kuwento.Forms
{
    public partial class StoryReaderForm : System.Windows.Forms.Form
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
            this.pnlTopBar = new System.Windows.Forms.Panel();
            this.lblUserBadge = new System.Windows.Forms.Label();
            this.btnLoginLogout = new System.Windows.Forms.Button();
            this.lblTierBadge = new System.Windows.Forms.Label();
            this.lblStoryTitle = new System.Windows.Forms.Label();
            this.lblSlideCounter = new System.Windows.Forms.Label();
            this.lblHint = new System.Windows.Forms.Label();
            this.pnlDictionaryHover = new System.Windows.Forms.Panel();
            this.btnCloseHover = new System.Windows.Forms.Button();
            this.lblDictWord = new System.Windows.Forms.Label();
            this.lblDictDef = new System.Windows.Forms.Label();
            this.lblDictSyn = new System.Windows.Forms.Label();
            this.btnPrev = new System.Windows.Forms.Button();
            this.btnNext = new System.Windows.Forms.Button();
            this.pnlSlideContainer = new System.Windows.Forms.Panel();
            this.rtbSlideText = new System.Windows.Forms.RichTextBox();
            this.pnlTopBar.SuspendLayout();
            this.pnlDictionaryHover.SuspendLayout();
            this.pnlSlideContainer.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTopBar
            // 
            this.pnlTopBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(31)))), ((int)(((byte)(32)))));
            this.pnlTopBar.Controls.Add(this.lblUserBadge);
            this.pnlTopBar.Controls.Add(this.btnLoginLogout);
            this.pnlTopBar.Controls.Add(this.lblTierBadge);
            this.pnlTopBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopBar.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.pnlTopBar.Location = new System.Drawing.Point(0, 0);
            this.pnlTopBar.Name = "pnlTopBar";
            this.pnlTopBar.Size = new System.Drawing.Size(1262, 48);
            this.pnlTopBar.TabIndex = 0;
            this.pnlTopBar.Paint += new System.Windows.Forms.PaintEventHandler(this.PnlTopBar_Paint);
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
            // btnLoginLogout
            // 
            this.btnLoginLogout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLoginLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(31)))), ((int)(((byte)(32)))));
            this.btnLoginLogout.FlatAppearance.BorderSize = 0;
            this.btnLoginLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoginLogout.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLoginLogout.ForeColor = System.Drawing.Color.YellowGreen;
            this.btnLoginLogout.Location = new System.Drawing.Point(1111, 6);
            this.btnLoginLogout.Name = "btnLoginLogout";
            this.btnLoginLogout.Size = new System.Drawing.Size(140, 35);
            this.btnLoginLogout.TabIndex = 1;
            this.btnLoginLogout.Text = "👤 Log In";
            this.btnLoginLogout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLoginLogout.UseVisualStyleBackColor = false;
            this.btnLoginLogout.Click += new System.EventHandler(this.BtnLoginLogout_Click);
            // 
            // lblTierBadge
            // 
            this.lblTierBadge.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTierBadge.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTierBadge.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.lblTierBadge.Location = new System.Drawing.Point(885, 14);
            this.lblTierBadge.Name = "lblTierBadge";
            this.lblTierBadge.Size = new System.Drawing.Size(220, 22);
            this.lblTierBadge.TabIndex = 1;
            this.lblTierBadge.Text = "Log in to unlock tiers";
            this.lblTierBadge.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblStoryTitle
            // 
            this.lblStoryTitle.AutoSize = true;
            this.lblStoryTitle.Font = new System.Drawing.Font("Arial Rounded MT Bold", 25.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStoryTitle.ForeColor = System.Drawing.Color.YellowGreen;
            this.lblStoryTitle.Location = new System.Drawing.Point(57, 82);
            this.lblStoryTitle.Name = "lblStoryTitle";
            this.lblStoryTitle.Size = new System.Drawing.Size(237, 50);
            this.lblStoryTitle.TabIndex = 1;
            this.lblStoryTitle.Text = "Story Title";
            // 
            // lblSlideCounter
            // 
            this.lblSlideCounter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSlideCounter.AutoSize = true;
            this.lblSlideCounter.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSlideCounter.ForeColor = System.Drawing.Color.DimGray;
            this.lblSlideCounter.Location = new System.Drawing.Point(1034, 159);
            this.lblSlideCounter.Name = "lblSlideCounter";
            this.lblSlideCounter.Size = new System.Drawing.Size(119, 23);
            this.lblSlideCounter.TabIndex = 2;
            this.lblSlideCounter.Text = "Pahina 1 ng 5";
            // 
            // lblHint
            // 
            this.lblHint.AutoSize = true;
            this.lblHint.BackColor = System.Drawing.Color.Transparent;
            this.lblHint.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblHint.ForeColor = System.Drawing.Color.Silver;
            this.lblHint.Location = new System.Drawing.Point(57, 147);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(567, 20);
            this.lblHint.TabIndex = 3;
            this.lblHint.Text = "💡 Tip: Click on any Filipino word below to look up its English definition and sy" +
                "nonyms.";
            // 
            // pnlDictionaryHover
            // 
            this.pnlDictionaryHover.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlDictionaryHover.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlDictionaryHover.Controls.Add(this.btnCloseHover);
            this.pnlDictionaryHover.Controls.Add(this.lblDictWord);
            this.pnlDictionaryHover.Controls.Add(this.lblDictDef);
            this.pnlDictionaryHover.Controls.Add(this.lblDictSyn);
            this.pnlDictionaryHover.Location = new System.Drawing.Point(705, 384);
            this.pnlDictionaryHover.Name = "pnlDictionaryHover";
            this.pnlDictionaryHover.Size = new System.Drawing.Size(333, 175);
            this.pnlDictionaryHover.TabIndex = 4;
            // 
            // btnCloseHover
            // 
            this.btnCloseHover.FlatAppearance.BorderSize = 0;
            this.btnCloseHover.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCloseHover.Font = new System.Drawing.Font("Bahnschrift Light", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCloseHover.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.btnCloseHover.Location = new System.Drawing.Point(300, 3);
            this.btnCloseHover.Name = "btnCloseHover";
            this.btnCloseHover.Size = new System.Drawing.Size(28, 31);
            this.btnCloseHover.TabIndex = 0;
            this.btnCloseHover.Text = "x";
            this.btnCloseHover.Click += new System.EventHandler(this.BtnCloseHover_Click);
            // 
            // lblDictWord
            // 
            this.lblDictWord.Font = new System.Drawing.Font("Arial Rounded MT Bold", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDictWord.ForeColor = System.Drawing.Color.OliveDrab;
            this.lblDictWord.Location = new System.Drawing.Point(10, 16);
            this.lblDictWord.Name = "lblDictWord";
            this.lblDictWord.Size = new System.Drawing.Size(285, 35);
            this.lblDictWord.TabIndex = 1;
            this.lblDictWord.Text = "WORD";
            // 
            // lblDictDef
            // 
            this.lblDictDef.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDictDef.ForeColor = System.Drawing.Color.Black;
            this.lblDictDef.Location = new System.Drawing.Point(10, 72);
            this.lblDictDef.Name = "lblDictDef";
            this.lblDictDef.Size = new System.Drawing.Size(310, 52);
            this.lblDictDef.TabIndex = 2;
            this.lblDictDef.Text = "Definition: English meaning appears here.";
            // 
            // lblDictSyn
            // 
            this.lblDictSyn.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic);
            this.lblDictSyn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblDictSyn.Location = new System.Drawing.Point(10, 124);
            this.lblDictSyn.Name = "lblDictSyn";
            this.lblDictSyn.Size = new System.Drawing.Size(310, 40);
            this.lblDictSyn.TabIndex = 3;
            this.lblDictSyn.Text = "Synonyms: synonym 1, synonym 2";
            // 
            // btnPrev
            // 
            this.btnPrev.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnPrev.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnPrev.FlatAppearance.BorderSize = 0;
            this.btnPrev.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrev.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrev.ForeColor = System.Drawing.Color.Silver;
            this.btnPrev.Location = new System.Drawing.Point(776, 610);
            this.btnPrev.Name = "btnPrev";
            this.btnPrev.Size = new System.Drawing.Size(177, 42);
            this.btnPrev.TabIndex = 6;
            this.btnPrev.Text = "← Naunang Pahina";
            this.btnPrev.Click += new System.EventHandler(this.BtnPrev_Click);
            // 
            // btnNext
            // 
            this.btnNext.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNext.BackColor = System.Drawing.Color.YellowGreen;
            this.btnNext.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnNext.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNext.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNext.ForeColor = System.Drawing.Color.Black;
            this.btnNext.Location = new System.Drawing.Point(976, 610);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(177, 42);
            this.btnNext.TabIndex = 7;
            this.btnNext.Text = "Sunod na Pahina →";
            this.btnNext.UseVisualStyleBackColor = false;
            this.btnNext.Click += new System.EventHandler(this.BtnNext_Click);
            // 
            // pnlSlideContainer
            // 
            this.pnlSlideContainer.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlSlideContainer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(26)))), ((int)(((byte)(27)))));
            this.pnlSlideContainer.Controls.Add(this.rtbSlideText);
            this.pnlSlideContainer.Location = new System.Drawing.Point(103, 212);
            this.pnlSlideContainer.Name = "pnlSlideContainer";
            this.pnlSlideContainer.Padding = new System.Windows.Forms.Padding(24);
            this.pnlSlideContainer.Size = new System.Drawing.Size(1050, 361);
            this.pnlSlideContainer.TabIndex = 8;
            // 
            // rtbSlideText
            // 
            this.rtbSlideText.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(26)))), ((int)(((byte)(27)))));
            this.rtbSlideText.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbSlideText.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rtbSlideText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbSlideText.Font = new System.Drawing.Font("Arial Rounded MT Bold", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtbSlideText.ForeColor = System.Drawing.Color.White;
            this.rtbSlideText.Location = new System.Drawing.Point(24, 24);
            this.rtbSlideText.Name = "rtbSlideText";
            this.rtbSlideText.ReadOnly = true;
            this.rtbSlideText.Size = new System.Drawing.Size(1002, 313);
            this.rtbSlideText.TabIndex = 6;
            this.rtbSlideText.Text = "";
            this.rtbSlideText.MouseClick += new System.Windows.Forms.MouseEventHandler(this.RtbSlideText_MouseClick);
            // 
            // StoryReaderForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(19)))), ((int)(((byte)(20)))));
            this.ClientSize = new System.Drawing.Size(1262, 673);
            this.Controls.Add(this.pnlDictionaryHover);
            this.Controls.Add(this.pnlTopBar);
            this.Controls.Add(this.lblStoryTitle);
            this.Controls.Add(this.lblSlideCounter);
            this.Controls.Add(this.lblHint);
            this.Controls.Add(this.btnPrev);
            this.Controls.Add(this.btnNext);
            this.Controls.Add(this.pnlSlideContainer);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.Name = "StoryReaderForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Kuwento — Daily Filipino Story & Game";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.StoryReaderForm_KeyDown);
            this.pnlTopBar.ResumeLayout(false);
            this.pnlTopBar.PerformLayout();
            this.pnlDictionaryHover.ResumeLayout(false);
            this.pnlSlideContainer.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlTopBar;
        private System.Windows.Forms.Label lblUserBadge;
        private System.Windows.Forms.Button btnLoginLogout;
        private System.Windows.Forms.Label lblTierBadge;
        private System.Windows.Forms.Label lblStoryTitle;
        private System.Windows.Forms.Label lblSlideCounter;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Panel pnlDictionaryHover;
        private System.Windows.Forms.Button btnCloseHover;
        private System.Windows.Forms.Label lblDictWord;
        private System.Windows.Forms.Label lblDictDef;
        private System.Windows.Forms.Label lblDictSyn;
        private System.Windows.Forms.Button btnPrev;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Panel pnlSlideContainer;
        private System.Windows.Forms.RichTextBox rtbSlideText;
    }
}