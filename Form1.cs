using System;
using System.Drawing;
using System.Windows.Forms;
using PacManGame.Models;
using PacManGame.Services;

namespace PacManGame
{
    /// <summary>Главное меню.</summary>
    public partial class Form1 : Form
    {
        private readonly SaveService _saveService = new SaveService();

        /// <summary>Конструктор меню.</summary>
        public Form1()
        {
            InitializeComponent();
            RefreshContinueButton();
            LayoutMenu();
        }

        /// <summary>Пересчёт раскладки при изменении размера.</summary>
        /// <param name="e">Аргументы.</param>
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            LayoutMenu();
        }

        private void LayoutMenu()
        {
            if (lblTitle == null || btnNewGame == null) return;
            int w = ClientSize.Width;
            int h = ClientSize.Height;

            lblTitle.Bounds = new Rectangle(0, 16, w, 100);
            lblProgress.Bounds = new Rectangle(0, 118, w, 28);

            int btnW = Math.Min(420, Math.Max(220, w - 80));
            int btnH = 52;
            int gap = 14;
            int totalH = 5 * btnH + 4 * gap;
            int startY = Math.Max(165, (h - totalH) / 2 + 30);
            int x = (w - btnW) / 2;

            btnNewGame.Bounds = new Rectangle(x, startY, btnW, btnH);
            btnContinue.Bounds = new Rectangle(x, startY + 1 * (btnH + gap), btnW, btnH);
            btnSettings.Bounds = new Rectangle(x, startY + 2 * (btnH + gap), btnW, btnH);
            btnInventory.Bounds = new Rectangle(x, startY + 3 * (btnH + gap), btnW, btnH);
            btnExit.Bounds = new Rectangle(x, startY + 4 * (btnH + gap), btnW, btnH);
        }

        private void RefreshContinueButton()
        {
            try
            {
                var progress = _saveService.LoadProgress("progress");
                bool hasProgress = progress.Score > 0 || progress.CurrentLevelIndex > 0 || progress.Lives < 3;
                btnContinue.Enabled = hasProgress;
                lblProgress.Text = hasProgress
                    ? string.Format("Сохранение: уровень {0}, счёт {1}, жизней {2}",
                        progress.CurrentLevelIndex + 1, progress.Score, progress.Lives)
                    : "Сохранений нет";
            }
            catch (Exception ex)
            {
                btnContinue.Enabled = false;
                lblProgress.Text = "Ошибка загрузки сохранения: " + ex.Message;
            }
        }

        private void btnNewGame_Click(object sender, EventArgs e)
        {
            using (var form = new LevelSelectForm())
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    int levelIndex = _saveService.LoadSettings("settings").CurrentLevelIndex;
                    using (var game = new GameForm())
                    {
                        game.StartLevel(levelIndex, false);
                        game.ShowDialog(this);
                    }
                    RefreshContinueButton();
                }
            }
        }

        private void btnContinue_Click(object sender, EventArgs e)
        {
            try
            {
                var progress = _saveService.LoadProgress("progress");
                using (var game = new GameForm())
                {
                    game.StartLevel(progress.CurrentLevelIndex, true);
                    game.ShowDialog(this);
                }
                RefreshContinueButton();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Ошибка запуска игры: " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            using (var form = new SettingsForm()) form.ShowDialog(this);
        }

        private void btnInventory_Click(object sender, EventArgs e)
        {
            using (var form = new InventoryForm()) form.ShowDialog(this);
        }

        private void btnExit_Click(object sender, EventArgs e) { Close(); }
    }
}