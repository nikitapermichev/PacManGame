using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using PacManGame.Models;
using PacManGame.Services;

namespace PacManGame
{
    /// <summary>
    /// Диалог настроек игры (стилизованный).
    /// </summary>
    public partial class SettingsForm : Form
    {
        private readonly SaveService _saveService = new SaveService();

        /// <summary>Конструктор.</summary>
        public SettingsForm()
        {
            InitializeComponent();
            StyleUi();
            LoadSettings();
            trkVolume.Scroll += (s, e) => lblVolumeValue.Text = trkVolume.Value.ToString();
        }

        private void StyleUi()
        {
            BackColor = Color.FromArgb(8, 10, 30);
            ForeColor = Color.White;

            foreach (var lbl in new[] { lblPacSpeed, lblGhostSpeed, lblGhostCount, lblVolume })
            {
                if (lbl == null) continue;
                lbl.ForeColor = Color.FromArgb(180, 200, 255);
                lbl.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            }

            foreach (var tb in new[] { txtPacmanSpeed, txtGhostSpeed })
            {
                if (tb == null) continue;
                tb.BackColor = Color.FromArgb(20, 24, 60);
                tb.ForeColor = Color.FromArgb(255, 230, 60);
                tb.BorderStyle = BorderStyle.FixedSingle;
                tb.Font = new Font("Consolas", 12F, FontStyle.Bold);
            }

            if (numGhostCount != null)
            {
                numGhostCount.BackColor = Color.FromArgb(20, 24, 60);
                numGhostCount.ForeColor = Color.FromArgb(255, 230, 60);
                numGhostCount.Font = new Font("Consolas", 12F, FontStyle.Bold);
            }

            if (trkVolume != null)
                trkVolume.BackColor = Color.FromArgb(8, 10, 30);

            if (lblVolumeValue != null)
            {
                lblVolumeValue.ForeColor = Color.FromArgb(255, 230, 60);
                lblVolumeValue.Font = new Font("Consolas", 14F, FontStyle.Bold);
            }

            StyleButton(btnSave, Color.FromArgb(20, 110, 40));
            StyleButton(btnCancel, Color.FromArgb(110, 25, 25));
            StyleButton(btnReset, Color.FromArgb(45, 45, 65));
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
            btn.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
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

        private void SettingsForm_Load(object sender, EventArgs e)
        {
            // Обработчик оставлен для совместимости с дизайнером.
        }
    }
}