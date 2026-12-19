using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using PacManGame.Models;
using PacManGame.Services;

namespace PacManGame
{
    /// <summary>
    /// Диалог выбора уровня для новой игры (стилизованный).
    /// </summary>
    public partial class    LevelSelectForm : Form
    {
        private readonly LevelRepository _repo = new LevelRepository();
        private readonly SaveService _saveService = new SaveService();

        /// <summary>Название выбранного пользователем уровня.</summary>
        public string SelectedLevelName { get; private set; }

        /// <summary>Конструктор диалога выбора уровня.</summary>
        public LevelSelectForm()
        {
            InitializeComponent();
            StyleUi();
            PopulateLevels();
        }

        private void StyleUi()
        {
            BackColor = Color.FromArgb(8, 10, 30);
            ForeColor = Color.White;

            if (lstLevels != null)
            {
                lstLevels.BackColor = Color.FromArgb(16, 20, 48);
                lstLevels.ForeColor = Color.FromArgb(255, 230, 60);
                lstLevels.BorderStyle = BorderStyle.FixedSingle;
                lstLevels.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            }

            if (lblInfo != null)
            {
                lblInfo.BackColor = Color.FromArgb(16, 20, 48);
                lblInfo.ForeColor = Color.FromArgb(200, 220, 255);
                lblInfo.BorderStyle = BorderStyle.FixedSingle;
                lblInfo.Font = new Font("Consolas", 11F);
            }

            StyleButton(btnStart, Color.FromArgb(20, 110, 40));
            StyleButton(btnBack, Color.FromArgb(110, 25, 25));
        }

        private void StyleButton(Button btn, Color back)
        {
            if (btn == null) return;

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(
                Math.Min(255, back.R + 30),
                Math.Min(255, back.G + 30),
                Math.Min(255, back.B + 30));
            btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(
                Math.Max(0, back.R - 20),
                Math.Max(0, back.G - 20),
                Math.Max(0, back.B - 20));
            btn.BackColor = back;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
        }

        private void PopulateLevels()
        {
            lstLevels.Items.Clear();
            foreach (var lvl in _repo.Levels)
            {
                lstLevels.Items.Add(string.Format("{0}. {1}", lvl.Index + 1, lvl.Name));
            }
            if (lstLevels.Items.Count > 0)
                lstLevels.SelectedIndex = 0;
        }

        private void lstLevels_SelectedIndexChanged(object sender, EventArgs e)
        {
            int idx = lstLevels.SelectedIndex;
            if (idx < 0 || idx >= _repo.Levels.Count)
            {
                lblInfo.Text = "";
                return;
            }
            var lvl = _repo.Levels[idx];
            lblInfo.Text = string.Format(
                "Уровень:       {0}\r\n" +
                "Размер:        {1} x {2}\r\n" +
                "Точек:         {3}\r\n" +
                "Призраков:     {4}\r\n" +
                "Старт Пакмана: {5}",
                lvl.Name, lvl.Width, lvl.Height,
                lvl.TotalPellets, lvl.GhostStarts.Count, lvl.PacmanStart);
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            int idx = lstLevels.SelectedIndex;
            if (idx < 0) return;

            try
            {
                var settings = _saveService.LoadSettings("settings");
                settings.CurrentLevelIndex = idx;
                _saveService.SaveSettings(settings, "settings");

                // Берём существующий прогресс, чтобы сохранить скины и выбранный скин
                GameProgress existing = _saveService.LoadProgress("progress");

                var progress = new GameProgress
                {
                    Score = 0,
                    Lives = 3,
                    CurrentLevelIndex = idx,
                    LastGameWon = false,
                    SelectedSkinId = string.IsNullOrEmpty(existing.SelectedSkinId)
        ? "verity"
        : existing.SelectedSkinId,
                    UnlockedSkins = existing.UnlockedSkins != null && existing.UnlockedSkins.Count > 0
        ? new List<string>(existing.UnlockedSkins)
        : new List<string> { "verity" },
                    PelletsRemaining = -1,
                    PacmanX = -1,
                    PacmanY = -1,
                    PacmanDirection = 0,
                    EatenCells = new List<string>()
                };

                if (!progress.UnlockedSkins.Contains("verity"))
                    progress.UnlockedSkins.Insert(0, "verity");

                if (string.IsNullOrEmpty(progress.SelectedSkinId) ||
                    !progress.UnlockedSkins.Contains(progress.SelectedSkinId))
                {
                    progress.SelectedSkinId = "verity";
                }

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

        private void LevelSelectForm_Load(object sender, EventArgs e)
        {
            // Обработчик оставлен для совместимости с дизайнером.
        }
    }
}