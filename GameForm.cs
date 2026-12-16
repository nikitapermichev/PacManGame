using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using PacManGame.Models;
using PacManGame.Services;

namespace PacManGame
{
    /// <summary>
    /// Игровая форма: таймер, управление, отрисовка лабиринта и Пакмана.
    /// </summary>
    public partial class GameForm : Form
    {
        private const int CellSize = 32;

        private readonly LevelRepository _repo = new LevelRepository();
        private readonly SaveService _saveService = new SaveService();
        private readonly Timer _timer = new Timer();

        private GameEngine _engine;
        private GameSettings _settings;
        private DateTime _lastTick;

        /// <summary>
        /// Конструктор игровой формы.
        /// </summary>
        public GameForm()
        {
            InitializeComponent();
            _timer.Interval = 16;
            _timer.Tick += Timer_Tick;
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
            var progress = continueProgress ? _saveService.LoadProgress("progress") : new GameProgress();

            // Создаём свежую копию уровня, чтобы не портить исходные данные репозитория
            LevelData data = _repo.ExportLevels()[levelIndex];
            Level level = new Level(data);

            _engine = new GameEngine(
                level,
                _settings,
                continueProgress ? progress.Score : 0,
                continueProgress ? Math.Max(1, progress.Lives) : 3);

            // Подгоняем размер поля под уровень (на случай отредактированных txt)
            picCanvas.Size = new Size(level.Width * CellSize, level.Height * CellSize);
            lblState.Location = new Point(20, picCanvas.Top + picCanvas.Height / 2 - 25);
            lblState.Size = new Size(picCanvas.Width, 50);

            lblLevel.Text = string.Format("Уровень {0}", levelIndex + 1);
            lblState.Visible = false;
            UpdateHud();

            _lastTick = DateTime.Now;
            _timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (_engine == null) return;

            DateTime now = DateTime.Now;
            double dt = (now - _lastTick).TotalSeconds;
            _lastTick = now;
            if (dt > 0.1) dt = 0.1;

            _engine.Update(dt);
            UpdateHud();
            picCanvas.Invalidate();

            if (_engine.State == GameState.Victory || _engine.State == GameState.GameOver)
            {
                _timer.Stop();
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

        private void GameForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (_engine == null) return;

            switch (e.KeyCode)
            {
                case Keys.Up: _engine.SetDirection(Direction.Up); break;
                case Keys.Down: _engine.SetDirection(Direction.Down); break;
                case Keys.Left: _engine.SetDirection(Direction.Left); break;
                case Keys.Right: _engine.SetDirection(Direction.Right); break;
                case Keys.Escape:
                    _engine.TogglePause();
                    if (_engine.State == GameState.Paused) _timer.Stop();
                    else { _lastTick = DateTime.Now; _timer.Start(); }
                    UpdateHud();
                    break;
                case Keys.Enter:
                    if (_engine.State == GameState.Victory || _engine.State == GameState.GameOver)
                        Close();
                    break;
                case Keys.L:
                    _engine.LoseLife();
                    UpdateHud();
                    picCanvas.Invalidate();
                    break;
            }
            e.Handled = true;
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            if (_engine == null) return;

            _engine.TogglePause();
            if (_engine.State == GameState.Paused) _timer.Stop();
            else { _lastTick = DateTime.Now; _timer.Start(); }
            UpdateHud();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void GameForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            _timer.Stop();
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
                System.Diagnostics.Debug.WriteLine("[GameForm] Ошибка сохранения: " + ex.Message);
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

            float startAngle;
            switch (p.Direction)
            {
                case Direction.Right: startAngle = 0f; break;
                case Direction.Down: startAngle = 90f; break;
                case Direction.Left: startAngle = 180f; break;
                case Direction.Up: startAngle = 270f; break;
                default: startAngle = 0f; break;
            }

            float sweep = 360f - mouth * 2f;
            float start = startAngle + mouth;

            using (var brush = new SolidBrush(Color.Yellow))
                g.FillPie(brush, cx - r, cy - r, r * 2, r * 2, start, sweep);

            float ex = cx + (float)Math.Cos((startAngle + 90) * Math.PI / 180.0) * r * 0.35f;
            float ey = cy + (float)Math.Sin((startAngle + 90) * Math.PI / 180.0) * r * 0.35f;
            using (var brush = new SolidBrush(Color.Black))
                g.FillEllipse(brush, ex - 2, ey - 2, 4, 4);
        }
    }
}