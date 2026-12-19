using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Windows.Forms;
using PacManGame.Models;
using PacManGame.Services;

namespace PacManGame
{
    /// <summary>
    /// Игровая форма: таймер 60 FPS, управление, звук, детализированная графика.
    /// </summary>
    public partial class GameForm : Form
    {
        private const int CellSize = 24;

        private readonly LevelRepository _repo = new LevelRepository();
        private readonly SaveService _saveService = new SaveService();
        private readonly Timer _timer = new Timer();
        private readonly Stopwatch _watch = new Stopwatch();

        private GameEngine _engine;
        private GameSettings _settings;
        private SoundManager _sound;

        private int _currentLevelIndex;
        private Bitmap _mazeBitmap;
        private bool _victoryHandled;
        private bool _musicStarted;
        private int _logicalWidth;
        private int _logicalHeight;
        private string _selectedSkinId = "verity";

        /// <summary>Конструктор.</summary>
        public GameForm()
        {
            InitializeComponent();
            _timer.Interval = 16;
            _timer.Tick += Timer_Tick;
            EnableDoubleBuffering(picCanvas);
        }

        private static void EnableDoubleBuffering(Control control)
        {
            if (control == null) return;
            PropertyInfo prop = typeof(Control).GetProperty(
                "DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
            if (prop != null) prop.SetValue(control, true, null);
        }

        /// <summary>Показ формы.</summary>
        /// <param name="e">Аргументы.</param>
        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            DropButtonFocus();
            StartMusicIfNeeded();
        }

        private void StartMusicIfNeeded()
        {
            if (_musicStarted || _sound == null) return;
            _musicStarted = true;
            try { _sound.StartBackgroundMusic(); }
            catch (Exception ex) { Debug.WriteLine("[GameForm] StartMusic: " + ex.Message); }
        }

        private void DropButtonFocus()
        {
            if (btnPause != null) btnPause.TabStop = false;
            if (btnExit != null) btnExit.TabStop = false;
            ActiveControl = null;
            Focus();
        }

        /// <summary>Перехват клавиш.</summary>
        /// <param name="msg">Сообщение.</param>
        /// <param name="keyData">Клавиша.</param>
        /// <returns>true если обработано.</returns>
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (HandleGameKey(keyData)) return true;
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void GameForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (HandleGameKey(e.KeyCode)) e.Handled = true;
        }

        private bool HandleGameKey(Keys key)
        {
            if (_engine == null) return false;
            switch (key)
            {
                case Keys.F9:
                    SkipLevelForTest();
                    return true;
                case Keys.W:
                case Keys.Up: _engine.SetDirection(Direction.Up); return true;
                case Keys.S:
                case Keys.Down: _engine.SetDirection(Direction.Down); return true;
                case Keys.A:
                case Keys.Left: _engine.SetDirection(Direction.Left); return true;
                case Keys.D:
                case Keys.Right: _engine.SetDirection(Direction.Right); return true;
                case Keys.Escape: TogglePause(); return true;
                case Keys.Enter:
                    if (_engine.State == GameState.GameOver) Close();
                    return true;
                case Keys.L:
                    _engine.LoseLife();
                    UpdateHud();
                    picCanvas.Invalidate();
                    return true;
            }
            return false;
        }

        /// <summary>Запуск уровня.</summary>
        /// <param name="levelIndex">Индекс.</param>
        /// <param name="continueProgress">Продолжать.</param>
        /// <param name="overrideScore">Счёт.</param>
        /// <param name="overrideLives">Жизни.</param>
        public void StartLevel(int levelIndex, bool continueProgress, int? overrideScore = null, int? overrideLives = null)
        {
            if (_repo.Levels.Count == 0)
            {
                MessageBox.Show(this, "Не найдено ни одного корректного уровня.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (levelIndex < 0 || levelIndex >= _repo.Levels.Count) levelIndex = 0;

            _currentLevelIndex = levelIndex;
            _victoryHandled = false;
            _musicStarted = false;

            _settings = _saveService.LoadSettings("settings");
            GameProgress savedProgress = _saveService.LoadProgress("progress");
            _selectedSkinId = string.IsNullOrEmpty(savedProgress.SelectedSkinId)
                ? "verity" : savedProgress.SelectedSkinId;

            int score = overrideScore.HasValue ? overrideScore.Value
                : (continueProgress ? savedProgress.Score : 0);
            int lives = overrideLives.HasValue ? overrideLives.Value
                : (continueProgress ? Math.Max(1, savedProgress.Lives) : 3);

            LevelData data = _repo.ExportLevels()[levelIndex];
            Level level = new Level(data);

            if (_engine != null) _engine.SoundPlayed -= OnGameSound;
            DisposeSound();

            _engine = new GameEngine(level, _settings, score, lives);
            _engine.SoundPlayed += OnGameSound;

            if (continueProgress && savedProgress != null)
            {
                _engine.ImportEatenCells(savedProgress.EatenCells);

                if (savedProgress.PacmanX >= 0 && savedProgress.PacmanY >= 0)
                {
                    _engine.RestorePacman(
                        savedProgress.PacmanX,
                        savedProgress.PacmanY,
                        (Direction)savedProgress.PacmanDirection);
                }
            }

            try { _sound = new SoundManager(_settings.Volume); }
            catch (Exception ex) { Debug.WriteLine("[GameForm] Sound: " + ex); _sound = null; }

            _logicalWidth = level.Width * CellSize;
            _logicalHeight = level.Height * CellSize;

            BuildMazeBitmap(level);
            AdjustLayoutToLevel(level);

            lblLevel.Text = string.Format("Уровень {0}", levelIndex + 1);
            lblState.Visible = false;
            UpdateHud();

            DropButtonFocus();
            _watch.Restart();
            _timer.Start();
            picCanvas.Invalidate();

            if (Visible) StartMusicIfNeeded();
        }

        private void DisposeSound()
        {
            if (_sound == null) return;
            try { _sound.StopAll(); _sound.Dispose(); }
            catch (Exception ex) { Debug.WriteLine("[GameForm] DisposeSound: " + ex.Message); }
            _sound = null;
        }

        private void OnGameSound(GameSound sound)
        {
            if (_sound != null) _sound.PlayEffect(sound);
        }

        // ============================================================
        // Лабиринт
        // ============================================================

        private void BuildMazeBitmap(Level level)
        {
            if (_mazeBitmap != null) { _mazeBitmap.Dispose(); _mazeBitmap = null; }

            int width = level.Width * CellSize;
            int height = level.Height * CellSize;
            _mazeBitmap = new Bitmap(width, height);

            using (Graphics g = Graphics.FromImage(_mazeBitmap))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.FromArgb(4, 4, 12));

                using (var gridPen = new Pen(Color.FromArgb(14, 18, 40), 1))
                {
                    for (int x = 0; x <= level.Width; x++)
                        g.DrawLine(gridPen, x * CellSize, 0, x * CellSize, height);
                    for (int y = 0; y <= level.Height; y++)
                        g.DrawLine(gridPen, 0, y * CellSize, width, y * CellSize);
                }

                var rnd = new Random(level.Width * 1000 + level.Height);
                for (int i = 0; i < 120; i++)
                {
                    int px = rnd.Next(0, width);
                    int py = rnd.Next(0, height);
                    int a = rnd.Next(20, 70);
                    using (var b = new SolidBrush(Color.FromArgb(a, 180, 220, 255)))
                        g.FillEllipse(b, px, py, 2, 2);
                }

                for (int y = 0; y < level.Height; y++)
                {
                    for (int x = 0; x < level.Width; x++)
                    {
                        if (level.GetCell(x, y) != CellType.Wall) continue;

                        RectangleF cellRect = new RectangleF(
                            x * CellSize + 1,
                            y * CellSize + 1,
                            CellSize - 2,
                            CellSize - 2);

                        DrawWallCell(g, cellRect);
                    }
                }
            }
        }

        private static void DrawWallCell(Graphics g, RectangleF rect)
        {
            using (var glowPen = new Pen(Color.FromArgb(40, 80, 255, 255), 2.5f))
                g.DrawRoundedRectangle(glowPen, rect, 5f);

            using (var brush = new SolidBrush(Color.FromArgb(12, 24, 90)))
                g.FillRoundedRectangle(brush, rect, 5f);

            using (var pen = new Pen(Color.FromArgb(80, 140, 255), 1.5f))
                g.DrawRoundedRectangle(pen, rect, 5f);

            RectangleF innerFrame = new RectangleF(
                rect.X + 3.5f, rect.Y + 3.5f, rect.Width - 7, rect.Height - 7);
            using (var pen2 = new Pen(Color.FromArgb(55, 100, 200), 1f))
                g.DrawRoundedRectangle(pen2, innerFrame, 3.5f);

            RectangleF highlight = new RectangleF(
                rect.X + 3, rect.Y + 3, rect.Width - 6, rect.Height * 0.40f);
            using (var b = new SolidBrush(Color.FromArgb(30, 150, 200, 255)))
                g.FillRoundedRectangle(b, highlight, 3f);

            using (var rivet = new SolidBrush(Color.FromArgb(150, 190, 230, 255)))
            {
                float p = 4f;
                g.FillEllipse(rivet, rect.X + p, rect.Y + p, 2.2f, 2.2f);
                g.FillEllipse(rivet, rect.Right - p - 2.2f, rect.Y + p, 2.2f, 2.2f);
                g.FillEllipse(rivet, rect.X + p, rect.Bottom - p - 2.2f, 2.2f, 2.2f);
                g.FillEllipse(rivet, rect.Right - p - 2.2f, rect.Bottom - p - 2.2f, 2.2f, 2.2f);
            }
        }

        // ============================================================
        // Раскладка / ресайз
        // ============================================================

        private void AdjustLayoutToLevel(Level level)
        {
            int w = level.Width * CellSize + 40;
            int h = level.Height * CellSize + 130;
            if (ClientSize.Width < w || ClientSize.Height < h)
                ClientSize = new Size(Math.Max(ClientSize.Width, w), Math.Max(ClientSize.Height, h));

            LayoutGameControls();
        }

        /// <summary>Ресайз.</summary>
        /// <param name="e">Аргументы.</param>
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            LayoutGameControls();
            if (picCanvas != null) picCanvas.Invalidate();
        }

        private void LayoutGameControls()
        {
            if (picCanvas == null) return;

            const int topHud = 48;
            const int bottomBar = 56;

            int canvasW = Math.Max(100, ClientSize.Width - 24);
            int canvasH = Math.Max(100, ClientSize.Height - topHud - bottomBar);
            picCanvas.Bounds = new Rectangle(12, topHud, canvasW, canvasH);

            int totalBtnW = 200 + 16 + 200;
            int btnX = Math.Max(12, (ClientSize.Width - totalBtnW) / 2);
            int btnY = ClientSize.Height - 46;

            btnPause.Bounds = new Rectangle(btnX, btnY, 200, 36);
            btnExit.Bounds = new Rectangle(btnX + 216, btnY, 200, 36);

            lblScore.Location = new Point(16, 16);
            lblLives.Location = new Point(Math.Max(16, ClientSize.Width / 2 - 60), 16);
            lblLevel.Location = new Point(Math.Max(16, ClientSize.Width - lblLevel.Width - 16), 16);

            lblState.Bounds = new Rectangle(
                picCanvas.Left,
                picCanvas.Top + (picCanvas.Height - 50) / 2,
                picCanvas.Width,
                50);
        }

        // ============================================================
        // Игровой цикл
        // ============================================================

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (_engine == null) return;

            double dt = _watch.Elapsed.TotalSeconds;
            _watch.Restart();
            if (dt > 0.1) dt = 0.1;
            if (dt <= 0) return;

            StartMusicIfNeeded();
            _engine.Update(dt);
            UpdateHud();
            picCanvas.Invalidate();

            if (_sound != null)
            {
                bool siren = _engine.State == GameState.Playing &&
                             _engine.FrightenedSecondsRemaining <= 0;
                _sound.SetSirenActive(siren);
            }

            if (_engine.State == GameState.Victory && !_victoryHandled)
            {
                _victoryHandled = true;
                _timer.Stop();
                _watch.Stop();
                if (_sound != null) { _sound.SetSirenActive(false); _sound.StopBackgroundMusic(); }
                SaveProgressForVictory();
                BeginInvoke(new Action(ShowVictoryDialog));
                return;
            }

            if (_engine.State == GameState.GameOver)
            {
                _timer.Stop();
                _watch.Stop();
                if (_sound != null) { _sound.SetSirenActive(false); _sound.StopBackgroundMusic(); }
                SaveProgress();
            }
        }

        private void SaveProgressForVictory()
        {
            if (_engine == null) return;
            bool hasNext = _currentLevelIndex + 1 < _repo.Levels.Count;
            int savedIndex = hasNext ? _currentLevelIndex + 1 : _currentLevelIndex;
            try
            {
                GameProgress existing = _saveService.LoadProgress("progress");
                existing.Score = _engine.Score;
                existing.Lives = _engine.Lives;
                existing.CurrentLevelIndex = savedIndex;
                existing.LastGameWon = true;
                existing.SelectedSkinId = _selectedSkinId;

                existing.PelletsRemaining = -1;
                existing.PacmanX = -1;
                existing.PacmanY = -1;
                existing.PacmanDirection = 0;
                existing.EatenCells = new System.Collections.Generic.List<string>();

                _saveService.SaveProgress(existing, "progress");
            }
            catch (Exception ex) { Debug.WriteLine("[GameForm] Save victory: " + ex.Message); }
        }

        private void ShowVictoryDialog()
        {
            if (_engine == null) return;

            bool hasNext = _currentLevelIndex + 1 < _repo.Levels.Count;
            int currentScore = _engine.Score;

            using (var dialog = new VictoryDialog(hasNext, _currentLevelIndex + 1, currentScore))
            {
                dialog.ShowDialog(this);
                switch (dialog.Choice)
                {
                    case VictoryChoice.Next:
                        if (hasNext) StartLevel(_currentLevelIndex + 1, false, currentScore, 3);
                        else Close();
                        break;
                    case VictoryChoice.Retry:
                        StartLevel(_currentLevelIndex, false);
                        break;
                    default:
                        Close();
                        break;
                }
            }
        }

        private void UpdateHud()
        {
            if (_engine == null) return;

            lblScore.Text = "Счёт: " + _engine.Score;
            lblLives.Text = "Жизни: " + _engine.Lives;

            switch (_engine.State)
            {
                case GameState.Paused:
                    lblState.Text = "ПАУЗА (Esc — продолжить)";
                    lblState.Visible = true;
                    break;
                case GameState.GameOver:
                    lblState.Text = "ИГРА ОКОНЧЕНА. Нажмите Enter";
                    lblState.Visible = true;
                    break;
                default:
                    lblState.Visible = false;
                    break;
            }
        }

        private void TogglePause()
        {
            if (_engine == null) return;
            _engine.TogglePause();

            if (_engine.State == GameState.Paused)
            {
                _timer.Stop();
                _watch.Stop();
                if (_sound != null) { _sound.StopBackgroundMusic(); _sound.SetSirenActive(false); }
            }
            else if (_engine.State == GameState.Playing)
            {
                _musicStarted = false;
                StartMusicIfNeeded();
                _watch.Restart();
                _timer.Start();
            }
            UpdateHud();
        }

        /// <summary>Тестовое мгновенное прохождение уровня (клавиша F9).</summary>
        private void SkipLevelForTest()
        {
            if (_engine == null) return;
            _engine.ForceVictory();
        }

        private void btnPause_Click(object sender, EventArgs e) { TogglePause(); DropButtonFocus(); }
        private void btnExit_Click(object sender, EventArgs e) { Close(); }

        private void GameForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            _timer.Stop();
            _watch.Stop();
            SaveProgress();
            if (_engine != null) _engine.SoundPlayed -= OnGameSound;
            DisposeSound();
            if (_mazeBitmap != null) { _mazeBitmap.Dispose(); _mazeBitmap = null; }
        }

        private void SaveProgress()
        {
            if (_engine == null) return;
            try
            {
                GameProgress existing = _saveService.LoadProgress("progress");
                existing.Score = _engine.Score;
                existing.Lives = _engine.Lives;
                existing.CurrentLevelIndex = _currentLevelIndex;
                existing.LastGameWon = _engine.State == GameState.Victory;
                existing.SelectedSkinId = _selectedSkinId;

                existing.PelletsRemaining = _engine.PelletsRemaining;
                existing.PacmanX = _engine.Pacman.X;
                existing.PacmanY = _engine.Pacman.Y;
                existing.PacmanDirection = (int)_engine.Pacman.Direction;
                existing.EatenCells = _engine.ExportEatenCells();

                _saveService.SaveProgress(existing, "progress");
            }
            catch (Exception ex) { Debug.WriteLine("[GameForm] Save: " + ex.Message); }
        }

        // ============================================================
        // Отрисовка
        // ============================================================

        private void picCanvas_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.FromArgb(4, 4, 12));

            if (_engine == null || _logicalWidth <= 0 || _logicalHeight <= 0) return;

            float scaleX = (float)picCanvas.ClientSize.Width / _logicalWidth;
            float scaleY = (float)picCanvas.ClientSize.Height / _logicalHeight;
            float scale = Math.Min(scaleX, scaleY);
            if (scale <= 0.001f) return;

            float offsetX = (picCanvas.ClientSize.Width - _logicalWidth * scale) / 2f;
            float offsetY = (picCanvas.ClientSize.Height - _logicalHeight * scale) / 2f;

            g.TranslateTransform(offsetX, offsetY);
            g.ScaleTransform(scale, scale);

            if (_mazeBitmap != null) g.DrawImage(_mazeBitmap, 0, 0);

            DrawPellets(g);
            DrawTeleports(g);
            DrawPacman(g);
            DrawGhosts(g);
            DrawLivesIcons(g);
        }

        private void DrawPellets(Graphics g)
        {
            Level lvl = _engine.Level;
            double t = _engine.ElapsedSeconds;

            for (int y = 0; y < lvl.Height; y++)
            {
                for (int x = 0; x < lvl.Width; x++)
                {
                    CellType cell = lvl.GetCell(x, y);
                    float cx = x * CellSize + CellSize / 2f;
                    float cy = y * CellSize + CellSize / 2f;

                    if (cell == CellType.Pellet)
                    {
                        float pulse = 1f + 0.15f * (float)Math.Sin(t * 4.0 + x * 0.3 + y * 0.2);
                        float size = 6.5f * pulse;

                        using (var glow = new SolidBrush(Color.FromArgb(55, 255, 255, 200)))
                            g.FillEllipse(glow, cx - size, cy - size, size * 2, size * 2);

                        using (var brush = new SolidBrush(Color.FromArgb(255, 245, 210)))
                            g.FillEllipse(brush, cx - size / 2f, cy - size / 2f, size, size);

                        using (var spec = new SolidBrush(Color.FromArgb(160, 255, 255, 255)))
                            g.FillEllipse(spec, cx - size / 4f, cy - size / 3f, size / 3f, size / 3f);
                    }
                    else if (cell == CellType.PowerPellet)
                    {
                        float pulse = 1f + 0.20f * (float)Math.Sin(t * 6.0 + x);
                        float size = 13f * pulse;
                        bool blink = ((int)(t * 6) % 2) == 0;
                        Color core = blink ? Color.Gold : Color.Orange;

                        using (var rayPen = new Pen(Color.FromArgb(90, core), 1.6f))
                        {
                            for (int k = 0; k < 6; k++)
                            {
                                double ang = k * Math.PI / 3 + t * 1.5;
                                float len = size * 1.15f;
                                float rx = cx + (float)Math.Cos(ang) * len;
                                float ry = cy + (float)Math.Sin(ang) * len;
                                g.DrawLine(rayPen, cx, cy, rx, ry);
                            }
                        }

                        using (var glow = new SolidBrush(Color.FromArgb(90, core)))
                            g.FillEllipse(glow, cx - size, cy - size, size * 2, size * 2);

                        using (var brush = new SolidBrush(core))
                            g.FillEllipse(brush, cx - size / 2f, cy - size / 2f, size, size);

                        using (var pen = new Pen(Color.White, 1.5f))
                            g.DrawEllipse(pen, cx - size / 2f, cy - size / 2f, size, size);
                    }
                }
            }
        }

        private void DrawTeleports(Graphics g)
        {
            Level lvl = _engine.Level;
            if (!lvl.HasTeleport) return;

            DrawTeleportPortal(g, lvl.TeleportA, Color.Cyan, _engine.ElapsedSeconds);
            DrawTeleportPortal(g, lvl.TeleportB, Color.Magenta, _engine.ElapsedSeconds);
        }

        private void DrawTeleportPortal(Graphics g, Position pos, Color color, double t)
        {
            float cx = pos.X * CellSize + CellSize / 2f;
            float cy = pos.Y * CellSize + CellSize / 2f;
            float r = CellSize * 0.38f;

            using (var glow = new SolidBrush(Color.FromArgb(70, color)))
                g.FillEllipse(glow, cx - r * 1.3f, cy - r * 1.3f, r * 2.6f, r * 2.6f);

            for (int i = 0; i < 3; i++)
            {
                float rr = r * (1f - i * 0.28f);
                float alpha = 0.9f - i * 0.25f;
                float angle = (float)(t * 180.0 + i * 60.0);

                using (var pen = new Pen(Color.FromArgb((int)(255 * alpha), color), 2f))
                {
                    pen.DashStyle = DashStyle.Dash;
                    pen.DashOffset = angle;
                    g.DrawEllipse(pen, cx - rr, cy - rr, rr * 2, rr * 2);
                }
            }

            using (var core = new SolidBrush(color))
                g.FillEllipse(core, cx - r * 0.18f, cy - r * 0.18f, r * 0.36f, r * 0.36f);
        }

        private void DrawPacman(Graphics g)
        {
            Entity p = _engine.Pacman;
            float cx = (float)(p.X * CellSize + CellSize / 2.0);
            float cy = (float)(p.Y * CellSize + CellSize / 2.0);
            float r = CellSize / 2f - 2f;

            SkinRenderer.Draw(g, _selectedSkinId, cx, cy, r, p.Direction, _engine.ElapsedSeconds);
        }

        private void DrawGhosts(Graphics g)
        {
            foreach (Ghost ghost in _engine.Ghosts)
            {
                float cx = (float)(ghost.X * CellSize + CellSize / 2.0);
                float cy = (float)(ghost.Y * CellSize + CellSize / 2.0);
                float r = CellSize / 2f - 2f;

                Color bodyColor;
                bool frightened = ghost.IsFrightened;
                if (frightened)
                {
                    if (_engine.FrightenedSecondsRemaining < 2.0 &&
                        ((int)(_engine.ElapsedSeconds * 8) % 2 == 0))
                        bodyColor = Color.White;
                    else
                        bodyColor = Color.RoyalBlue;
                }
                else
                {
                    switch (ghost.Type)
                    {
                        case GhostType.Chaser: bodyColor = Color.Red; break;
                        case GhostType.Ambusher: bodyColor = Color.HotPink; break;
                        default: bodyColor = Color.Cyan; break;
                    }
                }

                using (var shadow = new SolidBrush(Color.FromArgb(70, 0, 0, 0)))
                    g.FillEllipse(shadow, cx - r + 2.5f, cy - r + 3f, r * 2, r * 2);

                DrawGhostPath(g, cx, cy, r, bodyColor, _engine.ElapsedSeconds, frightened);
                DrawGhostEyes(g, ghost, cx, cy, r);

                using (var hl = new SolidBrush(Color.FromArgb(70, 255, 255, 255)))
                    g.FillEllipse(hl, cx - r * 0.55f, cy - r * 0.75f, r * 0.55f, r * 0.35f);
            }
        }

        private static void DrawGhostPath(Graphics g, float cx, float cy, float r,
            Color bodyColor, double elapsed, bool frightened)
        {
            using (var path = new GraphicsPath())
            {
                float left = cx - r;
                float right = cx + r;
                float top = cy - r;
                float bottom = cy + r;

                path.AddArc(left, top, r * 2, r * 2, 180, 180);
                path.AddLine(right, cy, right, bottom - 2f);

                int waves = 4;
                float waveW = (r * 2) / waves;
                float waveH = r * 0.32f;
                float phase = (float)(Math.Sin(elapsed * 5.0) * 1.5f);

                float x = right;
                bool down = true;
                for (int i = 0; i < waves; i++)
                {
                    float nextX = x - waveW;
                    float midX = (x + nextX) / 2f;
                    float ctrlY = down ? bottom + phase : bottom - waveH + phase;
                    float endY = down ? bottom : bottom - waveH;
                    path.AddBezier(x, bottom, midX, ctrlY, midX, ctrlY, nextX, endY);
                    x = nextX;
                    down = !down;
                }

                path.AddLine(left, bottom, left, cy);
                path.CloseFigure();

                using (var brush = new SolidBrush(bodyColor))
                    g.FillPath(brush, path);

                using (var pen = new Pen(Color.FromArgb(120, 255, 255, 255), 1f))
                    g.DrawPath(pen, path);
            }
        }

        private void DrawGhostEyes(Graphics g, Ghost ghost, float cx, float cy, float r)
        {
            float eyeY = cy - r * 0.15f;
            float eyeOffsetX = r * 0.42f;
            float eyeW = r * 0.50f;
            float eyeH = r * 0.60f;

            float lookX = 0f, lookY = 0f;
            switch (ghost.Direction)
            {
                case Direction.Left: lookX = -1f; break;
                case Direction.Right: lookX = 1f; break;
                case Direction.Up: lookY = -1f; break;
                case Direction.Down: lookY = 1f; break;
            }

            using (var whiteBrush = new SolidBrush(Color.White))
            using (var pupilBrush = new SolidBrush(ghost.IsFrightened ? Color.Blue : Color.DarkBlue))
            {
                float leftEyeX = cx - eyeOffsetX - eyeW / 2f;
                float rightEyeX = cx + eyeOffsetX - eyeW / 2f;
                float eyeTop = eyeY - eyeH / 2f;

                g.FillEllipse(whiteBrush, leftEyeX, eyeTop, eyeW, eyeH);
                g.FillEllipse(whiteBrush, rightEyeX, eyeTop, eyeW, eyeH);

                float pupilSize = eyeW * 0.5f;
                float shift = ghost.IsFrightened ? 0f : r * 0.14f;

                float pLeftX = leftEyeX + (eyeW - pupilSize) / 2f + lookX * shift;
                float pRightX = rightEyeX + (eyeW - pupilSize) / 2f + lookX * shift;
                float pY = eyeTop + (eyeH - pupilSize) / 2f + lookY * shift;

                g.FillEllipse(pupilBrush, pLeftX, pY, pupilSize, pupilSize);
                g.FillEllipse(pupilBrush, pRightX, pY, pupilSize, pupilSize);

                using (var glint = new SolidBrush(Color.FromArgb(200, 255, 255, 255)))
                {
                    g.FillEllipse(glint, pLeftX + pupilSize * 0.15f, pY + pupilSize * 0.10f,
                        pupilSize * 0.30f, pupilSize * 0.30f);
                    g.FillEllipse(glint, pRightX + pupilSize * 0.15f, pY + pupilSize * 0.10f,
                        pupilSize * 0.30f, pupilSize * 0.30f);
                }
            }

            if (ghost.IsFrightened)
            {
                using (var mouthPen = new Pen(Color.White, Math.Max(1.5f, r * 0.10f)))
                {
                    float mY = cy + r * 0.35f;
                    float mW = r * 0.9f;
                    PointF[] pts = new PointF[7];
                    for (int i = 0; i <= 6; i++)
                    {
                        float t = i / 6f;
                        pts[i] = new PointF(
                            cx - mW / 2f + mW * t,
                            mY + (i % 2 == 0 ? 0f : r * 0.12f));
                    }
                    g.DrawCurve(mouthPen, pts);
                }
            }
        }

        private void DrawLivesIcons(Graphics g)
        {
            if (_engine == null) return;
            int lives = _engine.Lives;
            if (lives <= 0) return;

            float r = 6f;
            float startX = 8f;
            float y = _logicalHeight - 12f;

            for (int i = 0; i < lives; i++)
            {
                float x = startX + i * (r * 2.4f);
                using (var brush = new SolidBrush(Color.FromArgb(255, 230, 0)))
                    g.FillPie(brush, x - r, y - r, r * 2, r * 2, 40, 280);
                using (var outline = new Pen(Color.FromArgb(180, 140, 0), 1.2f))
                    g.DrawArc(outline, x - r, y - r, r * 2, r * 2, 40, 280);
            }
        }

        private void GameForm_Load(object sender, EventArgs e)
        {
            // Для совместимости с дизайнером.
        }
    }

    /// <summary>
    /// Вспомогательные методы рисования скруглённых прямоугольников.
    /// </summary>
    internal static class GraphicsExtensions
    {
        /// <summary>Путь скруглённого прямоугольника.</summary>
        /// <param name="rect">Прямоугольник.</param>
        /// <param name="radius">Радиус.</param>
        /// <returns>Путь.</returns>
        public static GraphicsPath RoundedRect(RectangleF rect, float radius)
        {
            var path = new GraphicsPath();
            float d = radius * 2f;

            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        /// <summary>Заливка скруглённого прямоугольника.</summary>
        /// <param name="g">Контекст.</param>
        /// <param name="brush">Кисть.</param>
        /// <param name="rect">Прямоугольник.</param>
        /// <param name="radius">Радиус.</param>
        public static void FillRoundedRectangle(this Graphics g, Brush brush, RectangleF rect, float radius)
        {
            using (GraphicsPath path = RoundedRect(rect, radius))
                g.FillPath(brush, path);
        }

        /// <summary>Контур скруглённого прямоугольника.</summary>
        /// <param name="g">Контекст.</param>
        /// <param name="pen">Перо.</param>
        /// <param name="rect">Прямоугольник.</param>
        /// <param name="radius">Радиус.</param>
        public static void DrawRoundedRectangle(this Graphics g, Pen pen, RectangleF rect, float radius)
        {
            using (GraphicsPath path = RoundedRect(rect, radius))
                g.DrawPath(pen, path);
        }
    }
}