using System;
using System.Globalization;
using System.Windows.Forms;
using PacManGame.Models;
using PacManGame.Services;

namespace PacManGame
{
    /// <summary>
    /// Диалог настроек игры.
    /// </summary>
    public partial class SettingsForm : Form
    {
        private readonly SaveService _saveService = new SaveService();

        /// <summary>Конструктор.</summary>
        public SettingsForm()
        {
            InitializeComponent();
            LoadSettings();
            trkVolume.Scroll += (s, e) => lblVolumeValue.Text = trkVolume.Value.ToString();
        }

        private void LoadSettings()
        {
            try
            {
                var s = _saveService.LoadSettings("settings");
                txtPacmanSpeed.Text = s.PacmanSpeed.ToString("0.00", CultureInfo.InvariantCulture);
                txtGhostSpeed.Text = s.GhostSpeed.ToString("0.00", CultureInfo.InvariantCulture);

                int ghosts = s.GhostCount;
                if (ghosts < 1) ghosts = 1;
                if (ghosts > 4) ghosts = 4;
                numGhostCount.Value = ghosts;

                trkVolume.Value = Math.Max(trkVolume.Minimum, Math.Min(trkVolume.Maximum, s.Volume));
                lblVolumeValue.Text = trkVolume.Value.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Ошибка загрузки настроек: " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ApplyDefaults();
            }
        }

        private void ApplyDefaults()
        {
            txtPacmanSpeed.Text = "1.00";
            txtGhostSpeed.Text = "0.80";
            numGhostCount.Value = 3;
            trkVolume.Value = 50;
            lblVolumeValue.Text = "50";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                double pacSpeed = InputValidator.ValidateDoubleInRange(
                    txtPacmanSpeed.Text, 0.5, 2.0, "Скорость Пакмана");
                double ghostSpeed = InputValidator.ValidateDoubleInRange(
                    txtGhostSpeed.Text, 0.5, 2.0, "Скорость призраков");
                int ghostCount = InputValidator.ValidateIntInRange(
                    numGhostCount.Value.ToString(), 1, 4, "Количество призраков");

                var current = _saveService.LoadSettings("settings");
                var settings = new GameSettings
                {
                    PacmanSpeed = pacSpeed,
                    GhostSpeed = ghostSpeed,
                    GhostCount = ghostCount,
                    Volume = trkVolume.Value,
                    CurrentLevelIndex = current.CurrentLevelIndex
                };

                _saveService.SaveSettings(settings, "settings");
                MessageBox.Show(this, "Настройки сохранены.", "Готово",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(this, ex.Message, "Некорректный ввод",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (FormatException ex)
            {
                MessageBox.Show(this, ex.Message, "Некорректный ввод",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Ошибка сохранения: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            var r = MessageBox.Show(this, "Сбросить настройки к значениям по умолчанию?",
                "Сброс", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r == DialogResult.Yes) ApplyDefaults();
        }
    }
}