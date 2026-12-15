using System;
using System.Drawing;
using System.Windows.Forms;
using PacManGame.Models;
using PacManGame.Services;

namespace PacManGame
{
    /// <summary>
    /// Диалог выбора уровня для новой игры.
    /// </summary>
    public class LevelSelectForm : Form
    {
        private readonly LevelRepository _repo = new LevelRepository();
        private readonly SaveService _saveService = new SaveService();

        private ListBox _lstLevels;
        private Label _lblInfo;
        private Button _btnStart;
        private Button _btnBack;

        /// <summary>
        /// Название выбранного пользователем уровня.
        /// </summary>
        public string SelectedLevelName { get; private set; }

        /// <summary>
        /// Конструктор диалога выбора уровня.
        /// </summary>
        public LevelSelectForm()
        {
            BuildUi();
            PopulateLevels();
        }

        private void BuildUi()
        {
            Text = "Выбор уровня";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(560, 460);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.Black;
            ForeColor = Color.White;
            Font = new Font("Segoe UI", 11F);

            _lstLevels = new ListBox
            {
                Left = 20,
                Top = 20,
                Width = 240,
                Height = 350,
                BackColor = Color.FromArgb(20, 20, 20),
                ForeColor = Color.Yellow,
                Font = new Font("Segoe UI", 12F),
                BorderStyle = BorderStyle.FixedSingle
            };
            _lstLevels.SelectedIndexChanged += lstLevels_SelectedIndexChanged;

            _lblInfo = new Label
            {
                Left = 280,
                Top = 20,
                Width = 260,
                Height = 350,
                BorderStyle = BorderStyle.FixedSingle,
                TextAlign = ContentAlignment.TopLeft,
                Padding = new Padding(10),
                BackColor = Color.FromArgb(20, 20, 20),
                ForeColor = Color.LightGray,
                Font = new Font("Consolas", 11F)
            };

            _btnStart = new Button
            {
                Text = "Начать",
                Left = 280,
                Top = 385,
                Width = 125,
                Height = 40,
                BackColor = Color.FromArgb(0, 110, 0),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            _btnStart.Click += btnStart_Click;

            _btnBack = new Button
            {
                Text = "Назад",
                Left = 415,
                Top = 385,
                Width = 125,
                Height = 40,
                BackColor = Color.FromArgb(110, 0, 0),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            _btnBack.Click += btnBack_Click;

            Controls.AddRange(new Control[] { _lstLevels, _lblInfo, _btnStart, _btnBack });
        }

        private void PopulateLevels()
        {
            _lstLevels.Items.Clear();
            foreach (var lvl in _repo.Levels)
            {
                _lstLevels.Items.Add(string.Format("{0}. {1}", lvl.Index + 1, lvl.Name));
            }
            if (_lstLevels.Items.Count > 0)
                _lstLevels.SelectedIndex = 0;
        }

        private void lstLevels_SelectedIndexChanged(object sender, EventArgs e)
        {
            int idx = _lstLevels.SelectedIndex;
            if (idx < 0 || idx >= _repo.Levels.Count)
            {
                _lblInfo.Text = "";
                return;
            }
            var lvl = _repo.Levels[idx];
            _lblInfo.Text = string.Format(
                "Уровень:      {0}\r\n" +
                "Размер:       {1} x {2}\r\n" +
                "Точек:        {3}\r\n" +
                "Призраков:    {4}\r\n" +
                "Старт Пакмана:{5}",
                lvl.Name, lvl.Width, lvl.Height,
                lvl.TotalPellets, lvl.GhostStarts.Count, lvl.PacmanStart);
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            int idx = _lstLevels.SelectedIndex;
            if (idx < 0) return;

            try
            {
                var settings = _saveService.LoadSettings("settings");
                settings.CurrentLevelIndex = idx;
                _saveService.SaveSettings(settings, "settings");

                var progress = new GameProgress
                {
                    Score = 0,
                    Lives = 3,
                    CurrentLevelIndex = idx,
                    LastGameWon = false
                };
                _saveService.SaveProgress(progress, "progress");

                SelectedLevelName = _repo.Levels[idx].Name;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Ошибка сброса прогресса: " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // LevelSelectForm
            // 
            this.ClientSize = new System.Drawing.Size(284, 261);
            this.Name = "LevelSelectForm";
            this.Load += new System.EventHandler(this.LevelSelectForm_Load);
            this.ResumeLayout(false);

        }

        private void LevelSelectForm_Load(object sender, EventArgs e)
        {

        }
    }
}