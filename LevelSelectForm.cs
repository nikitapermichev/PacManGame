using System;
using System.Collections.Generic;
using System.Windows.Forms;
using PacManGame.Models;
using PacManGame.Services;

namespace PacManGame
{
    /// <summary>
    /// Диалог выбора уровня для новой игры.
    /// </summary>
    public partial class LevelSelectForm : Form
    {
        private readonly LevelRepository _repo = new LevelRepository();
        private readonly SaveService _saveService = new SaveService();

        /// <summary>Название выбранного пользователем уровня.</summary>
        public string SelectedLevelName { get; private set; }

        /// <summary>Конструктор диалога выбора уровня.</summary>
        public LevelSelectForm()
        {
            InitializeComponent();
            PopulateLevels();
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
                        : new List<string> { "verity" }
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
    }
}