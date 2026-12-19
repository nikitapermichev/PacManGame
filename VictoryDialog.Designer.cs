namespace PacManGame
{
    partial class VictoryDialog
    {
        private System.ComponentModel.IContainer components = null;

        /// <summary>Освобождение ресурсов.</summary>
        /// <param name="disposing">true для освобождения управляемых ресурсов.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(VictoryDialog));
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.btnCase = new System.Windows.Forms.Button();
            this.roulettePanel = new System.Windows.Forms.Panel();
            this.picCaseSkin = new System.Windows.Forms.PictureBox();
            this.lblCaseResult = new System.Windows.Forms.Label();
            this.btnSpin = new System.Windows.Forms.Button();
            this.btnNext = new System.Windows.Forms.Button();
            this.btnRetry = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.picCaseSkin)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.Gold;
            this.lblTitle.Location = new System.Drawing.Point(20, 18);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(580, 50);
            this.lblTitle.TabIndex = 5;
            this.lblTitle.Text = "ПОБЕДА!";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.LightGray;
            this.lblSubtitle.Location = new System.Drawing.Point(20, 68);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(580, 25);
            this.lblSubtitle.TabIndex = 6;
            this.lblSubtitle.Text = "Уровень 1 пройден! Счёт: 0";
            this.lblSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnCase
            // 
            this.btnCase.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(95)))), ((int)(((byte)(0)))));
            this.btnCase.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCase.FlatAppearance.BorderColor = System.Drawing.Color.Gold;
            this.btnCase.FlatAppearance.BorderSize = 2;
            this.btnCase.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCase.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.btnCase.ForeColor = System.Drawing.Color.Gold;
            this.btnCase.Location = new System.Drawing.Point(160, 104);
            this.btnCase.Name = "btnCase";
            this.btnCase.Size = new System.Drawing.Size(300, 42);
            this.btnCase.TabIndex = 0;
            this.btnCase.Text = "Открыть кейс за уровень";
            this.btnCase.UseVisualStyleBackColor = false;
            this.btnCase.Click += new System.EventHandler(this.btnCase_Click);
            // 
            // roulettePanel
            // 
            this.roulettePanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(12)))), ((int)(((byte)(18)))));
            this.roulettePanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.roulettePanel.Location = new System.Drawing.Point(20, 104);
            this.roulettePanel.Name = "roulettePanel";
            this.roulettePanel.Size = new System.Drawing.Size(580, 150);
            this.roulettePanel.TabIndex = 1;
            this.roulettePanel.Visible = false;
            // 
            // picCaseSkin
            // 
            this.picCaseSkin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(26)))));
            this.picCaseSkin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picCaseSkin.Location = new System.Drawing.Point(20, 266);
            this.picCaseSkin.Name = "picCaseSkin";
            this.picCaseSkin.Size = new System.Drawing.Size(110, 110);
            this.picCaseSkin.TabIndex = 2;
            this.picCaseSkin.TabStop = false;
            this.picCaseSkin.Visible = false;
            this.picCaseSkin.Paint += new System.Windows.Forms.PaintEventHandler(this.picCaseSkin_Paint);
            // 
            // lblCaseResult
            // 
            this.lblCaseResult.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblCaseResult.ForeColor = System.Drawing.Color.LightGreen;
            this.lblCaseResult.Location = new System.Drawing.Point(145, 266);
            this.lblCaseResult.Name = "lblCaseResult";
            this.lblCaseResult.Size = new System.Drawing.Size(455, 110);
            this.lblCaseResult.TabIndex = 3;
            this.lblCaseResult.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnSpin
            // 
            this.btnSpin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(95)))), ((int)(((byte)(0)))));
            this.btnSpin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSpin.FlatAppearance.BorderColor = System.Drawing.Color.Gold;
            this.btnSpin.FlatAppearance.BorderSize = 2;
            this.btnSpin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSpin.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.btnSpin.ForeColor = System.Drawing.Color.Gold;
            this.btnSpin.Location = new System.Drawing.Point(160, 260);
            this.btnSpin.Name = "btnSpin";
            this.btnSpin.Size = new System.Drawing.Size(300, 42);
            this.btnSpin.TabIndex = 4;
            this.btnSpin.Text = "Крутить рулетку";
            this.btnSpin.UseVisualStyleBackColor = false;
            this.btnSpin.Visible = false;
            this.btnSpin.Click += new System.EventHandler(this.btnSpin_Click);
            // 
            // btnNext
            // 
            this.btnNext.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(110)))), ((int)(((byte)(0)))));
            this.btnNext.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNext.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnNext.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNext.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnNext.ForeColor = System.Drawing.Color.White;
            this.btnNext.Location = new System.Drawing.Point(20, 400);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(185, 44);
            this.btnNext.TabIndex = 5;
            this.btnNext.Text = "Следующий уровень";
            this.btnNext.UseVisualStyleBackColor = false;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // btnRetry
            // 
            this.btnRetry.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(120)))));
            this.btnRetry.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRetry.FlatAppearance.BorderColor = System.Drawing.Color.Yellow;
            this.btnRetry.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRetry.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnRetry.ForeColor = System.Drawing.Color.Yellow;
            this.btnRetry.Location = new System.Drawing.Point(215, 400);
            this.btnRetry.Name = "btnRetry";
            this.btnRetry.Size = new System.Drawing.Size(190, 44);
            this.btnRetry.TabIndex = 6;
            this.btnRetry.Text = "Повторить";
            this.btnRetry.UseVisualStyleBackColor = false;
            this.btnRetry.Click += new System.EventHandler(this.btnRetry_Click);
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnExit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExit.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnExit.ForeColor = System.Drawing.Color.White;
            this.btnExit.Location = new System.Drawing.Point(415, 400);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(185, 44);
            this.btnExit.TabIndex = 7;
            this.btnExit.Text = "Выйти в меню";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // VictoryDialog
            // 
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(620, 460);
            this.Controls.Add(this.roulettePanel);
            this.Controls.Add(this.btnSpin);
            this.Controls.Add(this.btnCase);
            this.Controls.Add(this.picCaseSkin);
            this.Controls.Add(this.lblCaseResult);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.btnNext);
            this.Controls.Add(this.btnRetry);
            this.Controls.Add(this.btnExit);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "VictoryDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Уровень пройден";
            this.Load += new System.EventHandler(this.VictoryDialog_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picCaseSkin)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Button btnCase;
        private System.Windows.Forms.Panel roulettePanel;
        private System.Windows.Forms.PictureBox picCaseSkin;
        private System.Windows.Forms.Label lblCaseResult;
        private System.Windows.Forms.Button btnSpin;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Button btnRetry;
        private System.Windows.Forms.Button btnExit;
    }
}