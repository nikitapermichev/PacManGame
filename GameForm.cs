using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using PacManGame.Models;
using PacManGame.Services;

namespace PacManGame
{
    /// <summary>
    /// Игровая форма: таймер 60 FPS, управление (WASD/стрелки),
    /// отрисовка лабиринта, Пакмана и призраков.
    /// </summary>
    public partial class GameForm : Form
    {
        private const int CellSize = 32;

        private readonly LevelRepository _repo = new LevelRepository();
        private readonly SaveService _saveService = new SaveService();
        private readonly Timer _timer = new Timer();
        private readonly Stopwatch _watch = new Stopwatch();

        private GameEngine _engine;
        private GameSettings _settings;

        /// <summary>Конструктор игровой формы.</summary>
        public GameForm()
        {
            InitializeComponent();

            _timer.Interval = 16;
            _timer.Tick += Timer_Tick;
        }

        /// <summary>Переводит фокус с кнопок на форму после показа окна.</summary>
        /// <param name="e">Аргументы события.</param>
        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            DropButtonFocus();
        }

        private void DropButtonFocus()
        {
            btnPause.TabStop = false;
            btnExit.TabStop = false;
            ActiveControl = null;
            Focus();
        }

        /// <summary>Перехватывает управляющие клавиши до обработки кнопками формы.</summary>
        /// <param name="msg">Сообщение Windows.</param>
        /// <param name="keyData">Нажатая клавиша.</param>
        /// <returns><c>true</c>, если клавиша обработана.</returns>
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (HandleGameKey(keyData))
                return true;

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void GameForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (HandleGameKey(e.KeyCode))
                e.Handled = true;
        }

        private bool HandleGameKey(Keys key)
        {
            if (_engine == null) return false;

            switch (key)
            {
                case Keys.W:
                case Keys.Up:
                    _engine.SetDirection(Direction.Up);
                    return true;
                case Keys.S:
                case Keys.Down:
                    _engine.SetDirection(Direction.Down);
                    return true;
                case Keys.A:
                case Keys.Left:
                    _engine.SetDirection(Direction.Left);
                    return true;
                case Keys.D:
                case Keys.Right:
                    _engine.SetDirection(Direction.Right);
                    return true;
                case Keys.Escape:
                    TogglePause();
                    return true;
                case Keys.Enter:
                    if (_engine.State == GameState.Victory || _engine.State == GameState.GameOver)
                        Close();
                    return true;
                case Keys.L:
                    _engine.LoseLife();
                    UpdateHud();
                    picCanvas.Invalidate();
                    return true;
            }

            return false;
        }

        /// <summary>
        /// Запускает игру на указанном уровне.
        /// </summary>
        /// <param name="levelIndex">Индекс уровня.</param>
        /// <param name="continueProgress">Признак продолжения сохранённой игры.</param>
        public void StartLevel(int levelIndex, bool continueProgress)
        {
            if (_repo.Levels.Count == 0)
            {
                MessageBox.Show(this, "Не найдено ни одного корректного уровня.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (levelIndex < 0 || levelIndex >= _repo.Levels.Count)
                levelIndex = 0;

            _settings = _saveService.LoadSettings("settings");
            GameProgress progress = continueProgress
                ? _saveService.LoadProgress("progress")
                : new GameProgress();

            LevelData data = _repo.ExportLevels()[levelIndex];
            Level level = new Level(data);

            _engine = new GameEngine(
                level,
                _settings,
                continueProgress ? progress.Score : 0,
                continueProgress ? Math.Max(1, progress.Lives) : 3);

            AdjustLayoutToLevel(level);

            lblLevel.Text = string.Format("Уровень {0}", levelIndex + 1);
            lblState.Visible = false;
            UpdateHud();

            DropButtonFocus();
            _watch.Restart();
            _timer.Start();
            picCanvas.Invalidate();
        }

        private void AdjustLayoutToLevel(Level level)
        {
            int canvasWidth = level.Width * CellSize;
            int canvasHeight = level.Height * CellSize;

            picCanvas.Location = new Point(20, 60);
            picCanvas.Size = new Size(canvasWidth, canvasHeight);

            btnPause.Top = picCanvas.Bottom + 16;
            btnPause.Left = 20;
            btnExit.Top = btnPause.Top;
            btnExit.Left = 20 + btnPause.Width + 16;

            lblState.Location = new Point(20, picCanvas.Top + canvasHeight / 2 - 25);
            lblState.Size = new Size(canvasWidth, 50);

            ClientSize = new Size(
                Math.Max(canvasWidth + 40, 456),
                btnPause.Bottom + 20);
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (_engine == null) return;

            double dt = _watch.Elapsed.TotalSeconds;
            _watch.Restart();

            if (dt > 0.1) dt = 0.1;
            if (dt <= 0) return;

            _engine.Update(dt);
            UpdateHud();
            picCanvas.Invalidate();

            if (_engine.State == GameState.Victory || _engine.State == GameState.GameOver)
            {
                _timer.Stop();
                _watch.Stop();
                SaveProgress();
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
                case GameState.Victory:
                    lblState.Text = "ПОБЕДА! Нажмите Enter";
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
            }
            else if (_engine.State == GameState.Playing)
            {
                _watch.Restart();
                _timer.Start();
            }

            UpdateHud();
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            TogglePause();
            DropButtonFocus();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void GameForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            _timer.Stop();
            _watch.Stop();
            SaveProgress();
        }

        private void SaveProgress()
        {
            if (_engine == null) return;

            try
            {
                var progress = new GameProgress
                {
                    Score = _engine.Score,
                    Lives = _engine.Lives,
                    CurrentLevelIndex = _engine.Level.Index,
                    LastGameWon = _engine.State == GameState.Victory
                };
                _saveService.SaveProgress(progress, "progress");
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[GameForm] Ошибка сохранения прогресса: " + ex.Message);
            }
        }

        private void picCanvas_Paint(object sender, PaintEventArgs e)
        {
            if (_engine == null) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.Black);

            DrawLevel(g);
            DrawPacman(g);
            DrawGhosts(g);
        }

        private void DrawLevel(Graphics g)
        {
            Level lvl = _engine.Level;

            for (int y = 0; y < lvl.Height; y++)
            {
                for (int x = 0; x < lvl.Width; x++)
                {
                    CellType cell = lvl.GetCell(x, y);
                    Rectangle rect = new Rectangle(x * CellSize, y * CellSize, CellSize, CellSize);

                    if (cell == CellType.Wall)
                    {
                        using (var brush = new SolidBrush(Color.FromArgb(0, 0, 140)))
                            g.FillRectangle(brush, rect);

                        using (var pen = new Pen(Color.FromArgb(40, 80, 255), 2))
                            g.DrawRectangle(pen, rect);
                    }
                    else if (cell == CellType.Pellet)
                    {
                        int size = 6;
                        int ox = x * CellSize + (CellSize - size) / 2;
                        int oy = y * CellSize + (CellSize - size) / 2;

                        using (var brush = new SolidBrush(Color.Wheat))
                            g.FillEllipse(brush, ox, oy, size, size);
                    }
                    else if (cell == CellType.PowerPellet)
                    {
                        int size = 12;
                        int ox = x * CellSize + (CellSize - size) / 2;
                        int oy = y * CellSize + (CellSize - size) / 2;

                        bool blink = ((int)(_engine.ElapsedSeconds * 6) % 2) == 0;
                        using (var brush = new SolidBrush(blink ? Color.Gold : Color.Orange))
                            g.FillEllipse(brush, ox, oy, size, size);
                    }
                }
            }
        }

        private void DrawPacman(Graphics g)
        {
            Entity p = _engine.Pacman;

            float cx = (float)(p.X * CellSize + CellSize / 2.0);
            float cy = (float)(p.Y * CellSize + CellSize / 2.0);
            int r = CellSize / 2 - 2;

            float mouth = 5f + 30f * (float)Math.Abs(Math.Sin(_engine.ElapsedSeconds * 10.0));

            float centerAngle;
            switch (p.Direction)
            {
                case Direction.Right: centerAngle = 0f; break;
                case Direction.Down: centerAngle = 90f; break;
                case Direction.Left: centerAngle = 180f; break;
                case Direction.Up: centerAngle = 270f; break;
                default: centerAngle = 0f; break;
            }

            float startAngle = centerAngle + mouth;
            float sweepAngle = 360f - mouth * 2f;

            using (var brush = new SolidBrush(Color.Yellow))
                g.FillPie(brush, cx - r, cy - r, r * 2, r * 2, startAngle, sweepAngle);

            double eyeAngle = (centerAngle - 90.0) * Math.PI / 180.0;
            float ex = cx + (float)Math.Cos(eyeAngle) * r * 0.35f;
            float ey = cy + (float)Math.Sin(eyeAngle) * r * 0.35f;

            using (var brush = new SolidBrush(Color.Black))
                g.FillEllipse(brush, ex - 2, ey - 2, 4, 4);
        }

        private void DrawGhosts(Graphics g)
        {
            foreach (Ghost ghost in _engine.Ghosts)
            {
                float cx = (float)(ghost.X * CellSize + CellSize / 2.0);
                float cy = (float)(ghost.Y * CellSize + CellSize / 2.0);
                float r = CellSize / 2f - 2f;

                Color bodyColor;
                if (ghost.IsFrightened)
                {
                    if (_engine.FrightenedSecondsRemaining < 2.0 &&
                        ((int)(_engine.ElapsedSeconds * 8) % 2 == 0))
                    {
                        bodyColor = Color.White;
                    }
                    else
                    {
                        bodyColor = Color.Blue;
                    }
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

                using (var path = new GraphicsPath())
                {
                    float left = cx - r;
                    float right = cx + r;
                    float top = cy - r;
                    float bottom = cy + r;

                    path.AddLine(left, bottom, left, cy);
                    path.AddArc(left, top, r * 2, r * 2, 180, 180);
                    path.AddLine(right, cy, right, bottom);

                    float step = (r * 2) / 4f;
                    path.AddLine(right, bottom, right - step * 0.5f, bottom - r * 0.25f);
                    path.AddLine(right - step * 0.5f, bottom - r * 0.25f, right - step, bottom);
                    path.AddLine(right - step, bottom, right - step * 1.5f, bottom - r * 0.25f);
                    path.AddLine(right - step * 1.5f, bottom - r * 0.25f, right - step * 2, bottom);
                    path.AddLine(right - step * 2, bottom, right - step * 2.5f, bottom - r * 0.25f);
                    path.AddLine(right - step * 2.5f, bottom - r * 0.25f, left, bottom);

                    path.CloseFigure();

                    using (var brush = new SolidBrush(bodyColor))
                        g.FillPath(brush, path);
                }

                DrawGhostEyes(g, ghost, cx, cy, r);
            }
        }

        private void DrawGhostEyes(Graphics g, Ghost ghost, float cx, float cy, float r)
        {
            float eyeY = cy - r * 0.2f;
            float eyeOffsetX = r * 0.4f;
            float eyeW = r * 0.55f;
            float eyeH = r * 0.65f;

            float lookX = 0f;
            float lookY = 0f;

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
                float shift = ghost.IsFrightened ? 0f : r * 0.15f;

                float pLeftX = leftEyeX + (eyeW - pupilSize) / 2f + lookX * shift;
                float pRightX = rightEyeX + (eyeW - pupilSize) / 2f + lookX * shift;
                float pY = eyeTop + (eyeH - pupilSize) / 2f + lookY * shift;

                g.FillEllipse(pupilBrush, pLeftX, pY, pupilSize, pupilSize);
                g.FillEllipse(pupilBrush, pRightX, pY, pupilSize, pupilSize);
            }
        }
    }
}