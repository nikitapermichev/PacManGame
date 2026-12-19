namespace PacManGame
{
    partial class SettingsForm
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
            this.lblPacSpeed = new System.Windows.Forms.Label();
            this.txtPacmanSpeed = new System.Windows.Forms.TextBox();
            this.lblGhostSpeed = new System.Windows.Forms.Label();
            this.txtGhostSpeed = new System.Windows.Forms.TextBox();
            this.lblGhostCount = new System.Windows.Forms.Label();
            this.numGhostCount = new System.Windows.Forms.NumericUpDown();
            this.lblVolume = new System.Windows.Forms.Label();
            this.trkVolume = new System.Windows.Forms.TrackBar();
            this.lblVolumeValue = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numGhostCount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trkVolume)).BeginInit();
            this.SuspendLayout();
            // 
            // lblPacSpeed
            // 
            this.lblPacSpeed.AutoSize = true;
            this.lblPacSpeed.Location = new System.Drawing.Point(20, 20);
            this.lblPacSpeed.Name = "lblPacSpeed";
            this.lblPacSpeed.Size = new System.Drawing.Size(210, 20);
            this.lblPacSpeed.TabIndex = 0;
            this.lblPacSpeed.Text = "Скорость Пакмана (0.5 – 2.0):";
            // 
            // txtPacmanSpeed
            // 
            this.txtPacmanSpeed.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.txtPacmanSpeed.Font = new System.Drawing.Font("Consolas", 12F);
            this.txtPacmanSpeed.ForeColor = System.Drawing.Color.Yellow;
            this.txtPacmanSpeed.Location = new System.Drawing.Point(20, 50);
            this.txtPacmanSpeed.Name = "txtPacmanSpeed";
            this.txtPacmanSpeed.Size = new System.Drawing.Size(200, 26);
            this.txtPacmanSpeed.TabIndex = 1;
            // 
            // lblGhostSpeed
            // 
            this.lblGhostSpeed.AutoSize = true;
            this.lblGhostSpeed.Location = new System.Drawing.Point(20, 95);
            this.lblGhostSpeed.Name = "lblGhostSpeed";
            this.lblGhostSpeed.Size = new System.Drawing.Size(223, 20);
            this.lblGhostSpeed.TabIndex = 2;
            this.lblGhostSpeed.Text = "Скорость призраков (0.5 – 2.0):";
            // 
            // txtGhostSpeed
            // 
            this.txtGhostSpeed.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.txtGhostSpeed.Font = new System.Drawing.Font("Consolas", 12F);
            this.txtGhostSpeed.ForeColor = System.Drawing.Color.Yellow;
            this.txtGhostSpeed.Location = new System.Drawing.Point(20, 125);
            this.txtGhostSpeed.Name = "txtGhostSpeed";
            this.txtGhostSpeed.Size = new System.Drawing.Size(200, 26);
            this.txtGhostSpeed.TabIndex = 3;
            // 
            // lblGhostCount
            // 
            this.lblGhostCount.AutoSize = true;
            this.lblGhostCount.Location = new System.Drawing.Point(20, 170);
            this.lblGhostCount.Name = "lblGhostCount";
            this.lblGhostCount.Size = new System.Drawing.Size(218, 20);
            this.lblGhostCount.TabIndex = 4;
            this.lblGhostCount.Text = "Количество призраков (1 – 4):";
            // 
            // numGhostCount
            // 
            this.numGhostCount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.numGhostCount.Font = new System.Drawing.Font("Consolas", 12F);
            this.numGhostCount.ForeColor = System.Drawing.Color.Yellow;
            this.numGhostCount.Location = new System.Drawing.Point(20, 200);
            this.numGhostCount.Maximum = new decimal(new int[] {
            4,
            0,
            0,
            0});
            this.numGhostCount.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numGhostCount.Name = "numGhostCount";
            this.numGhostCount.Size = new System.Drawing.Size(80, 26);
            this.numGhostCount.TabIndex = 5;
            this.numGhostCount.Value = new decimal(new int[] {
            3,
            0,
            0,
            0});
            // 
            // lblVolume
            // 
            this.lblVolume.AutoSize = true;
            this.lblVolume.Location = new System.Drawing.Point(20, 245);
            this.lblVolume.Name = "lblVolume";
            this.lblVolume.Size = new System.Drawing.Size(147, 20);
            this.lblVolume.TabIndex = 6;
            this.lblVolume.Text = "Громкость (0 – 100):";
            // 
            // trkVolume
            // 
            this.trkVolume.BackColor = System.Drawing.Color.Black;
            this.trkVolume.Location = new System.Drawing.Point(20, 275);
            this.trkVolume.Maximum = 100;
            this.trkVolume.Name = "trkVolume";
            this.trkVolume.Size = new System.Drawing.Size(280, 45);
            this.trkVolume.TabIndex = 7;
            this.trkVolume.TickFrequency = 10;
            // 
            // lblVolumeValue
            // 
            this.lblVolumeValue.Font = new System.Drawing.Font("Consolas", 14F, System.Drawing.FontStyle.Bold);
            this.lblVolumeValue.ForeColor = System.Drawing.Color.Yellow;
            this.lblVolumeValue.Location = new System.Drawing.Point(310, 280);
            this.lblVolumeValue.Name = "lblVolumeValue";
            this.lblVolumeValue.Size = new System.Drawing.Size(60, 30);
            this.lblVolumeValue.TabIndex = 8;
            this.lblVolumeValue.Text = "50";
            this.lblVolumeValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(110)))), ((int)(((byte)(0)))));
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(20, 345);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(130, 40);
            this.btnSave.TabIndex = 9;
            this.btnSave.Text = "Сохранить";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(165, 345);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(130, 40);
            this.btnCancel.TabIndex = 10;
            this.btnCancel.Text = "Отмена";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnReset
            // 
            this.btnReset.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReset.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnReset.ForeColor = System.Drawing.Color.White;
            this.btnReset.Location = new System.Drawing.Point(310, 345);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(130, 40);
            this.btnReset.TabIndex = 11;
            this.btnReset.Text = "По умолчанию";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // SettingsForm
            // 
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(460, 410);
            this.Controls.Add(this.lblPacSpeed);
            this.Controls.Add(this.txtPacmanSpeed);
            this.Controls.Add(this.lblGhostSpeed);
            this.Controls.Add(this.txtGhostSpeed);
            this.Controls.Add(this.lblGhostCount);
            this.Controls.Add(this.numGhostCount);
            this.Controls.Add(this.lblVolume);
            this.Controls.Add(this.trkVolume);
            this.Controls.Add(this.lblVolumeValue);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnReset);
            this.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.ForeColor = System.Drawing.Color.White;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SettingsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Настройки";
            this.Load += new System.EventHandler(this.SettingsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numGhostCount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trkVolume)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblPacSpeed;
        private System.Windows.Forms.TextBox txtPacmanSpeed;
        private System.Windows.Forms.Label lblGhostSpeed;
        private System.Windows.Forms.TextBox txtGhostSpeed;
        private System.Windows.Forms.Label lblGhostCount;
        private System.Windows.Forms.NumericUpDown numGhostCount;
        private System.Windows.Forms.Label lblVolume;
        private System.Windows.Forms.TrackBar trkVolume;
        private System.Windows.Forms.Label lblVolumeValue;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnReset;
    }
}