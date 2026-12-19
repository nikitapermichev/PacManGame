using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using PacManGame.Models;
using PacManGame.Services;

namespace PacManGame
{
    /// <summary>
    /// Главное меню игры Pac-Man (стилизованное).
    /// </summary>
    public partial class Form1 : Form
    {
        private readonly SaveService _saveService = new SaveService();

        private Bitmap _backgroundBitmap;
        private Button _hoveredButton;

        /// <summary>Конструктор меню.</summary>
        public Form1()
        {
            InitializeComponent();

            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);

            RefreshContinueButton();
            ApplyButtonStyles();
            LayoutMenu();
        }

        private void ApplyButtonStyles()
        {
            foreach (var btn in new[] { btnNewGame, btnContinue, btnSettings, btnInventory, btnExit })
            {
                if (btn == null) continue;

                btn.FlatAppearance.BorderSize = 0;
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, 50, 150);
                btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(20, 25, 90);
                btn.BackColor = Color.FromArgb(15, 20, 70);
                btn.ForeColor = Color.FromArgb(255, 225, 60);
                btn.Cursor = Cursors.Hand;
                btn.Font = new Font("Segoe UI", 15F, FontStyle.Bold);

                btn.MouseEnter += (s, e) =>
                {
                    _hoveredButton = (Button)s;
                    Invalidate();
                };
                btn.MouseLeave += (s, e) =>
                {
                    _hoveredButton = null;
                    Invalidate();
                };
            }

            // Особый цвет для «Продолжить» (акцент) и «Выход» (тревожный)
            btnContinue.BackColor = Color.FromArgb(20, 90, 40);
            btnContinue.ForeColor = Color.White;
            btnExit.BackColor = Color.FromArgb(90, 20, 20);
            btnExit.ForeColor = Color.White;
        }

        /// <summary>Пересчёт раскладки при изменении размера.</summary>
        /// <param name="e">Аргументы.</param>
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            LayoutMenu();
            RebuildBackground();
        }

        private void RebuildBackground()
        {
            if (_backgroundBitmap != null)
            {
                _backgroundBitmap.Dispose();
                _backgroundBitmap = null;
            }

            int w = Math.Max(1, ClientSize.Width);
            int h = Math.Max(1, ClientSize.Height);
            _backgroundBitmap = new Bitmap(w, h);

            using (Graphics g = Graphics.FromImage(_backgroundBitmap))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;

                // Вертикальный градиент
                using (var bg = new LinearGradientBrush(
                    new Rectangle(0, 0, w, h),
                    Color.FromArgb(8, 10, 30),
                    Color.FromArgb(2, 2, 10),
                    LinearGradientMode.Vertical))
                {
                    bg.WrapMode = WrapMode.TileFlipXY;
                    g.FillRectangle(bg, 0, 0, w, h);
                }

                // Сетка
                using (var gridPen = new Pen(Color.FromArgb(18, 40, 90), 1))
                {
                    for (int x = 0; x < w; x += 40)
                        g.DrawLine(gridPen, x, 0, x, h);
                    for (int y = 0; y < h; y += 40)
                        g.DrawLine(gridPen, 0, y, w, y);
                }

                // Звёзды
                var rnd = new Random(1337);
                for (int i = 0; i < 120; i++)
                {
                    int sx = rnd.Next(0, w);
                    int sy = rnd.Next(0, h);
                    int a = rnd.Next(30, 140);
                    int size = rnd.Next(1, 3);
                    using (var star = new SolidBrush(Color.FromArgb(a, 200, 220, 255)))
                        g.FillEllipse(star, sx, sy, size, size);
                }
            }
        }

        /// <summary>Отрисовка фона и неонового заголовка.</summary>
        /// <param name="e">Аргументы.</param>
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            if (_backgroundBitmap != null)
                e.Graphics.DrawImage(_backgroundBitmap, 0, 0);
            else
                RebuildBackground();

            // Тень/неон под заголовком
            string title = "PAC-MAN";
            using (var font = new Font("Segoe UI", 56F, FontStyle.Bold))
            using (var sf = new StringFormat { Alignment = StringAlignment.Center })
            {
                float y = 20f;
                using (var shadowBrush = new SolidBrush(Color.FromArgb(120, 0, 0, 0)))
                    e.Graphics.DrawString(title, font, shadowBrush,
                        new RectangleF(0, y + 4, ClientSize.Width, 120), sf);

                using (var glowBrush = new SolidBrush(Color.FromArgb(70, 255, 220, 0)))
                    e.Graphics.DrawString(title, font, glowBrush,
                        new RectangleF(0, y + 2, ClientSize.Width, 120), sf);

                using (var textBrush = new SolidBrush(Color.FromArgb(255, 230, 50)))
                    e.Graphics.DrawString(title, font, textBrush,
                        new RectangleF(0, y, ClientSize.Width, 120), sf);
            }
        }

        private void LayoutMenu()
        {
            if (lblTitle == null || btnNewGame == null) return;

            int w = ClientSize.Width;
            int h = ClientSize.Height;

            lblTitle.Visible = false;
            lblProgress.Visible = true;

            int statusW = Math.Min(460, Math.Max(280, w - 100));
            int statusX = (w - statusW) / 2;
            lblProgress.Bounds = new Rectangle(statusX, 150, statusW, 32);
            lblProgress.TextAlign = ContentAlignment.MiddleCenter;

            int btnW = Math.Min(420, Math.Max(240, w - 120));
            int btnH = 54;
            int gap = 16;
            int totalH = 5 * btnH + 4 * gap;
            int startY = Math.Max(205, (h - totalH) / 2 + 40);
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
                    ? string.Format("Сохранение:  уровень {0}   •   счёт {1}   •   жизней {2}",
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

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}