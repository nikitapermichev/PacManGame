using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Media;
using System.Windows.Forms;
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

    /// <summary>Диалог победы с кейсом.</summary>
    public partial class VictoryDialog : Form
    {
        private readonly SaveService _saveService = new SaveService();
        private readonly SkinRepository _skinRepo = new SkinRepository();
        private readonly Random _rng = new Random();

        private string _droppedSkinId;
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
            lblSubtitle.Text = string.Format("Уровень {0} пройден!\r\nСчёт: {1}", levelNumber, score);
            if (!hasNextLevel)
            {
                lblTitle.Text = "ВСЕ УРОВНИ ПРОЙДЕНЫ!";
                btnNext.Enabled = false;
            }
        }

        private void btnCase_Click(object sender, EventArgs e)
        {
            if (_caseOpened) return;
            _caseOpened = true;
            btnCase.Enabled = false;
            btnCase.Text = "Кейс открыт";

            SkinInfo skin = _skinRepo.RollCase(_rng);
            _droppedSkinId = skin.Id;

            GameProgress progress = _saveService.LoadProgress("progress");
            if (progress.UnlockedSkins == null)
                progress.UnlockedSkins = new System.Collections.Generic.List<string> { "classic" };

            bool isNew = !progress.UnlockedSkins.Contains(skin.Id);
            if (isNew)
            {
                progress.UnlockedSkins.Add(skin.Id);
                lblCaseResult.Text = string.Format(
                    "ВЫПАЛ НОВЫЙ СКИН:\r\n{0}\r\nРедкость: {1}\r\n(добавлен в инвентарь)",
                    skin.Name, skin.Rarity);
            }
            else
            {
                progress.Score += 500;
                lblCaseResult.Text = string.Format("Повтор: {0} ({1})\r\nБонус: +500 очков!",
                    skin.Name, skin.Rarity);
            }

            _saveService.SaveProgress(progress, "progress");

            picCaseSkin.Visible = true;
            picCaseSkin.Invalidate();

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
            if (string.IsNullOrEmpty(_droppedSkinId)) return;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.Black);
            float cx = picCaseSkin.ClientSize.Width / 2f;
            float cy = picCaseSkin.ClientSize.Height / 2f;
            float r = Math.Min(cx, cy) - 10f;
            SkinRenderer.Draw(g, _droppedSkinId, cx, cy, r, Direction.Right, 0.35);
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