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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.btnCase = new System.Windows.Forms.Button();
            this.picCaseSkin = new System.Windows.Forms.PictureBox();
            this.lblCaseResult = new System.Windows.Forms.Label();
            this.btnNext = new System.Windows.Forms.Button();
            this.btnRetry = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.picCaseSkin)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.Gold;
            this.lblTitle.Location = new System.Drawing.Point(20, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(400, 45);
            this.lblTitle.Text = "ПОБЕДА!";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.White;
            this.lblSubtitle.Location = new System.Drawing.Point(20, 60);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(400, 45);
            this.lblSubtitle.Text = "Уровень пройден!\r\nСчёт: 0";
            this.lblSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnCase
            // 
            this.btnCase.BackColor = System.Drawing.Color.FromArgb(140, 90, 0);
            this.btnCase.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCase.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCase.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnCase.ForeColor = System.Drawing.Color.Gold;
            this.btnCase.Location = new System.Drawing.Point(20, 110);
            this.btnCase.Name = "btnCase";
            this.btnCase.Size = new System.Drawing.Size(400, 42);
            this.btnCase.Text = "Открыть кейс за уровень";
            this.btnCase.UseVisualStyleBackColor = false;
            this.btnCase.Click += new System.EventHandler(this.btnCase_Click);
            // 
            // picCaseSkin
            // 
            this.picCaseSkin.BackColor = System.Drawing.Color.Black;
            this.picCaseSkin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picCaseSkin.Location = new System.Drawing.Point(20, 160);
            this.picCaseSkin.Name = "picCaseSkin";
            this.picCaseSkin.Size = new System.Drawing.Size(95, 95);
            this.picCaseSkin.Visible = false;
            this.picCaseSkin.Paint += new System.Windows.Forms.PaintEventHandler(this.picCaseSkin_Paint);
            // 
            // lblCaseResult
            // 
            this.lblCaseResult.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblCaseResult.ForeColor = System.Drawing.Color.LightGreen;
            this.lblCaseResult.Location = new System.Drawing.Point(125, 160);
            this.lblCaseResult.Name = "lblCaseResult";
            this.lblCaseResult.Size = new System.Drawing.Size(295, 95);
            this.lblCaseResult.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnNext
            // 
            this.btnNext.BackColor = System.Drawing.Color.FromArgb(0, 110, 0);
            this.btnNext.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNext.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnNext.ForeColor = System.Drawing.Color.White;
            this.btnNext.Location = new System.Drawing.Point(20, 265);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(400, 40);
            this.btnNext.Text = "Следующий уровень";
            this.btnNext.UseVisualStyleBackColor = false;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // btnRetry
            // 
            this.btnRetry.BackColor = System.Drawing.Color.FromArgb(0, 0, 110);
            this.btnRetry.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRetry.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnRetry.ForeColor = System.Drawing.Color.Yellow;
            this.btnRetry.Location = new System.Drawing.Point(20, 311);
            this.btnRetry.Name = "btnRetry";
            this.btnRetry.Size = new System.Drawing.Size(400, 40);
            this.btnRetry.Text = "Повторить";
            this.btnRetry.UseVisualStyleBackColor = false;
            this.btnRetry.Click += new System.EventHandler(this.btnRetry_Click);
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.FromArgb(110, 0, 0);
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnExit.ForeColor = System.Drawing.Color.White;
            this.btnExit.Location = new System.Drawing.Point(20, 357);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(400, 40);
            this.btnExit.Text = "Выйти в меню";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // VictoryDialog
            // 
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(440, 415);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.btnCase);
            this.Controls.Add(this.picCaseSkin);
            this.Controls.Add(this.lblCaseResult);
            this.Controls.Add(this.btnNext);
            this.Controls.Add(this.btnRetry);
            this.Controls.Add(this.btnExit);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "VictoryDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Уровень пройден";
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Button btnCase;
        private System.Windows.Forms.PictureBox picCaseSkin;
        private System.Windows.Forms.Label lblCaseResult;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Button btnRetry;
        private System.Windows.Forms.Button btnExit;
    }
}