using PacManGame.Models;
using PacManGame.Services;
using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.Windows.Forms;

namespace PacManGame
{
    /// <summary>
    /// Диалог настроек игры: скорости и громкость.
    /// </summary>
    public class SettingsForm : Form
    {
        private readonly SaveService _saveService = new SaveService();

        private TextBox _txtPacmanSpeed;
        private TextBox _txtGhostSpeed;
        private TrackBar _trkVolume;
        private Label _lblVolumeValue;
        private Button _btnSave;
        private Button _btnCancel;
        private Button _btnReset;

        /// <summary>
        /// Конструктор диалога настроек.
        /// </summary>
        public SettingsForm()
        {
            BuildUi();
            LoadSettings();
        }

        private void BuildUi()
        {
            Text = "Настройки";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(460, 380);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.Black;
            ForeColor = Color.White;
            Font = new Font("Segoe UI", 11F);

            var lbl1 = new Label { Text = "Скорость Пакмана (0.5 – 2.0):", Left = 20, Top = 20, AutoSize = true };
            _txtPacmanSpeed = new TextBox
            {
                Left = 20,
                Top = 50,
                Width = 200,
                BackColor = Color.FromArgb(30, 30, 30),
                ForeColor = Color.Yellow,
                Font = new Font("Consolas", 12F)
            };

            var lbl2 = new Label { Text = "Скорость призраков (0.5 – 2.0):", Left = 20, Top = 95, AutoSize = true };
            _txtGhostSpeed = new TextBox
            {
                Left = 20,
                Top = 125,
                Width = 200,
                BackColor = Color.FromArgb(30, 30, 30),
                ForeColor = Color.Yellow,
                Font = new Font("Consolas", 12F)
            };

            var lbl3 = new Label { Text = "Громкость (0 – 100):", Left = 20, Top = 170, AutoSize = true };
            _trkVolume = new TrackBar
            {
                Left = 20,
                Top = 200,
                Width = 280,
                Minimum = 0,
                Maximum = 100,
                TickFrequency = 10,
                BackColor = Color.Black
            };

            _lblVolumeValue = new Label
            {
                Left = 310,
                Top = 205,
                Width = 60,
                AutoSize = false,
                Text = "50",
                Font = new Font("Consolas", 14F, FontStyle.Bold),
                ForeColor = Color.Yellow,
                TextAlign = ContentAlignment.MiddleCenter
            };

            _trkVolume.Scroll += (s, e) => _lblVolumeValue.Text = _trkVolume.Value.ToString();

            _btnSave = MakeButton("Сохранить", Color.FromArgb(0, 110, 0), 20, 300, 130);
            _btnSave.Click += btnSave_Click;

            _btnCancel = MakeButton("Отмена", Color.FromArgb(110, 0, 0), 165, 300, 130);
            _btnCancel.Click += btnCancel_Click;

            _btnReset = MakeButton("По умолчанию", Color.FromArgb(60, 60, 60), 310, 300, 130);
            _btnReset.Click += btnReset_Click;

            Controls.AddRange(new Control[]
            {
                lbl1, _txtPacmanSpeed,
                lbl2, _txtGhostSpeed,
                lbl3, _trkVolume, _lblVolumeValue,
                _btnSave, _btnCancel, _btnReset

            });
        }

        private Button MakeButton(string text, Color backColor, int left, int top, int width)
        {
            var btn = new Button
            {
                Text = text,
                Left = left,
                Top = top,
                Width = width,
                Height = 40,
                BackColor = backColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderColor = Color.Gray;
            return btn;
        }

        private void LoadSettings()
        {
            try
            {
                var s = _saveService.LoadSettings("settings");
                _txtPacmanSpeed.Text = s.PacmanSpeed.ToString("0.00", CultureInfo.InvariantCulture);
                _txtGhostSpeed.Text = s.GhostSpeed.ToString("0.00", CultureInfo.InvariantCulture);
                _trkVolume.Value = Math.Max(0, Math.Min(100, s.Volume));
                _lblVolumeValue.Text = _trkVolume.Value.ToString();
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
            _txtPacmanSpeed.Text = "1.00";
            _txtGhostSpeed.Text = "0.80";
            _trkVolume.Value = 50;
            _lblVolumeValue.Text = "50";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                double pacSpeed = InputValidator.ValidateDoubleInRange(
                    _txtPacmanSpeed.Text, 0.5, 2.0, "Скорость Пакмана");
                double ghostSpeed = InputValidator.ValidateDoubleInRange(
                    _txtGhostSpeed.Text, 0.5, 2.0, "Скорость призраков");
                int volume = _trkVolume.Value;

                var current = _saveService.LoadSettings("settings");

                var settings = new GameSettings
                {
                    PacmanSpeed = pacSpeed,
                    GhostSpeed = ghostSpeed,
                    Volume = volume,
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
            if (r == DialogResult.Yes)
                ApplyDefaults();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // SettingsForm
            // 
            this.ClientSize = new System.Drawing.Size(284, 261);
            this.Name = "SettingsForm";
            this.Load += new System.EventHandler(this.SettingsForm_Load);
            this.ResumeLayout(false);

        }

        private void SettingsForm_Load(object sender, EventArgs e)
        {

        }
    }
}