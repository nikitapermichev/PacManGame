using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Media;
using System.Windows.Forms;
using PacManGame.Controls;
using PacManGame.Models;
using PacManGame.Services;

namespace PacManGame
{
    /// <summary>Выбор действия после победы.</summary>
    public enum VictoryChoice
    {
        /// <summary>Следующий уровень.</summary>
        Next,
        /// <summary>Повторить.</summary>
        Retry,
        /// <summary>Выйти.</summary>
        Exit
    }

    /// <summary>
    /// Диалог победы с рулеткой кейса.
    /// </summary>
    public partial class VictoryDialog : Form
    {
        private readonly SaveService _saveService = new SaveService();
        private readonly SkinRepository _skinRepo = new SkinRepository();
        private readonly Random _rng = new Random();

        private CaseRouletteControl _roulette;
        private SkinInfo _pendingSkin;
        private bool _caseOpened;

        /// <summary>Выбор игрока.</summary>
        public VictoryChoice Choice { get; private set; }

        /// <summary>Создаёт диалог победы.</summary>
        /// <param name="hasNextLevel">Есть ли следующий уровень.</param>
        /// <param name="levelNumber">Номер уровня.</param>
        /// <param name="score">Счёт.</param>
        public VictoryDialog(bool hasNextLevel, int levelNumber, int score)
        {
            InitializeComponent();

            Choice = VictoryChoice.Exit;
            lblSubtitle.Text = string.Format("Уровень {0} пройден!  •  Счёт: {1}", levelNumber, score);

            if (!hasNextLevel)
            {
                lblTitle.Text = "ВСЕ УРОВНИ ПРОЙДЕНЫ!";
                btnNext.Enabled = false;
            }

            _roulette = new CaseRouletteControl();
            _roulette.Dock = DockStyle.Fill;
            _roulette.Visible = true;
            _roulette.SpinFinished += OnSpinFinished;
            roulettePanel.Controls.Add(_roulette);
        }

        private void btnCase_Click(object sender, EventArgs e)
        {
            if (_caseOpened) return;
            _caseOpened = true;

            btnCase.Visible = false;
            roulettePanel.Visible = true;
            btnSpin.Visible = true;
            btnSpin.Enabled = true;
            btnSpin.Text = "Крутить рулетку";
        }

        private void btnSpin_Click(object sender, EventArgs e)
        {
            btnSpin.Enabled = false;
            btnSpin.Text = "Крутим...";
            _roulette.StartSpin(); // без заранее выбранного скина — рулетка сама выберет
        }

        private void OnSpinFinished(SkinInfo skin)
        {
            if (skin == null) return;

            _pendingSkin = skin;
            btnSpin.Visible = false;
            roulettePanel.Visible = true;

            GameProgress progress = _saveService.LoadProgress("progress");
            if (progress.UnlockedSkins == null)
                progress.UnlockedSkins = new System.Collections.Generic.List<string> { "verity" };

            if (!progress.UnlockedSkins.Contains("verity"))
                progress.UnlockedSkins.Add("verity");

            bool isNew = !progress.UnlockedSkins.Contains(skin.Id);
            if (isNew)
            {
                progress.UnlockedSkins.Add(skin.Id);
                lblCaseResult.ForeColor = Color.LightGreen;
                lblCaseResult.Text = string.Format(
                    "НОВЫЙ СКИН\r\n{0}\r\nРедкость: {1}\r\nДобавлен в инвентарь",
                    skin.Name, skin.Rarity);
            }
            else
            {
                progress.Score += 500;
                lblCaseResult.ForeColor = Color.Gold;
                lblCaseResult.Text = string.Format(
                    "ПОВТОР\r\n{0} ({1})\r\nБонус: +500 очков",
                    skin.Name, skin.Rarity);
            }

            _saveService.SaveProgress(progress, "progress");

            picCaseSkin.Visible = true;
            picCaseSkin.Invalidate();
            // звук...
        

            try
            {
                using (var sp = new SoundPlayer())
                {
                    string path = System.IO.Path.Combine(
                        AppDomain.CurrentDomain.BaseDirectory, "Sounds", "powerup.wav");
                    if (System.IO.File.Exists(path))
                    {
                        sp.SoundLocation = path;
                        sp.Play();
                    }
                }
            }
            catch { }
        }

        private void picCaseSkin_Paint(object sender, PaintEventArgs e)
        {
            if (_pendingSkin == null) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.FromArgb(18, 18, 26));

            float cx = picCaseSkin.ClientSize.Width / 2f;
            float cy = picCaseSkin.ClientSize.Height / 2f;
            float r = Math.Min(cx, cy) - 12f;

            SkinRenderer.Draw(g, _pendingSkin.Id, cx, cy, r, Direction.Right, 0.35);
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            Choice = VictoryChoice.Next;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnRetry_Click(object sender, EventArgs e)
        {
            Choice = VictoryChoice.Retry;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Choice = VictoryChoice.Exit;
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}