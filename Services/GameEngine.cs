using System;
using System.Collections.Generic;
using PacManGame.Models;

namespace PacManGame.Services
{
    /// <summary>
    /// Игровой движок: Пакман, призраки, точки, счёт, жизни, состояния игры.
    /// </summary>
    public class GameEngine
    {
        /// <summary>Уровень.</summary>
        public Level Level { get; private set; }

        /// <summary>Пакман.</summary>
        public Entity Pacman { get; private set; }

        /// <summary>Состояние.</summary>
        public GameState State { get; private set; }

        /// <summary>Счёт.</summary>
        public int Score { get; private set; }

        /// <summary>Жизни.</summary>
        public int Lives { get; private set; }

        /// <summary>Оставшиеся точки.</summary>
        public int PelletsRemaining { get; private set; }

        /// <summary>Время (для анимации).</summary>
        public double ElapsedSeconds { get; private set; }

        /// <summary>Следующее направление.</summary>
        public Direction NextDirection { get; private set; }

        /// <summary>Призраки.</summary>
        public IReadOnlyList<Ghost> Ghosts { get { return _ghostManager.Ghosts; } }

        /// <summary>Время испуга.</summary>
        public double FrightenedSecondsRemaining { get { return _ghostManager.FrightenedSecondsRemaining; } }

        /// <summary>Звуковое событие.</summary>
        public event Action<GameSound> SoundPlayed;

        private readonly double _pacmanSpeedCells;
        private readonly GhostManager _ghostManager;

        /// <summary>Создаёт движок.</summary>
        /// <param name="level">Уровень.</param>
        /// <param name="settings">Настройки.</param>
        /// <param name="initialScore">Начальный счёт.</param>
        /// <param name="initialLives">Начальные жизни.</param>
        public GameEngine(Level level, GameSettings settings, int initialScore = 0, int initialLives = 3)
        {
            if (level == null) throw new ArgumentNullException("level");
            if (settings == null) throw new ArgumentNullException("settings");

            Level = level;
            Score = initialScore;
            Lives = initialLives;
            State = GameState.Playing;

            double speedMultiplier = Math.Max(0.5, Math.Min(2.0, settings.PacmanSpeed));
            _pacmanSpeedCells = 6.0 * speedMultiplier;

            PelletsRemaining = level.TotalPellets;
            ResetPacman();
            _ghostManager = new GhostManager(level, settings);
        }

        private void RaiseSound(GameSound sound)
        {
            Action<GameSound> handler = SoundPlayed;
            if (handler != null) handler(sound);
        }

        /// <summary>Возвращает Пакмана на старт.</summary>
        public void ResetPacman()
        {
            Pacman = new Entity(Level.PacmanStart);
            Pacman.Speed = _pacmanSpeedCells;
            Pacman.Direction = Direction.None;
            NextDirection = Direction.None;
        }

        /// <summary>Задаёт направление.</summary>
        /// <param name="direction">Направление.</param>
        public void SetDirection(Direction direction)
        {
            if (State != GameState.Playing) return;
            if (direction == Direction.None) return;

            if (IsOpposite(Pacman.Direction, direction))
            {
                Pacman.Direction = direction;
                NextDirection = Direction.None;
                return;
            }

            NextDirection = direction;
            if (Pacman.Direction == Direction.None && CanMoveFrom(Pacman.CellPosition, direction))
            {
                Pacman.Direction = direction;
                NextDirection = Direction.None;
            }
        }

        /// <summary>Пауза.</summary>
        public void TogglePause()
        {
            if (State == GameState.Playing) State = GameState.Paused;
            else if (State == GameState.Paused) State = GameState.Playing;
        }

        /// <summary>Принудительно завершает уровень победой.</summary>
        public void ForceVictory()
        {
            if (State == GameState.Victory || State == GameState.GameOver) return;

            PelletsRemaining = 0;
            State = GameState.Victory;
            RaiseSound(GameSound.Victory);
        }

        /// <summary>Минус жизнь.</summary>
        public void LoseLife()
        {
            if (State != GameState.Playing && State != GameState.Paused) return;

            Lives--;
            RaiseSound(GameSound.LifeLost);

            if (Lives <= 0)
            {
                Lives = 0;
                State = GameState.GameOver;
                RaiseSound(GameSound.GameOver);
            }
            else
            {
                State = GameState.Playing;
                ResetPacman();
                _ghostManager.ResetAll();
            }
        }

        /// <summary>Обновление.</summary>
        /// <param name="deltaSeconds">Время.</param>
        public void Update(double deltaSeconds)
        {
            if (State != GameState.Playing) return;
            if (deltaSeconds <= 0) return;

            ElapsedSeconds += deltaSeconds;
            UpdatePacmanMovement(deltaSeconds);
            if (State != GameState.Playing) return;

            _ghostManager.Update(Level, Pacman, deltaSeconds);

            int scoreDelta;
            bool caught = _ghostManager.CheckCollisions(Pacman, out scoreDelta);
            if (scoreDelta > 0)
            {
                Score += scoreDelta;
                RaiseSound(GameSound.GhostEaten);
            }

            if (caught) LoseLife();
        }

        /// <summary>Проверка прохода.</summary>
        /// <param name="cell">Клетка.</param>
        /// <param name="direction">Направление.</param>
        /// <returns>true если не стена.</returns>
        public bool CanMoveFrom(Position cell, Direction direction)
        {
            switch (direction)
            {
                case Direction.Up: return !Level.IsWall(cell.X, cell.Y - 1);
                case Direction.Down: return !Level.IsWall(cell.X, cell.Y + 1);
                case Direction.Left: return !Level.IsWall(cell.X - 1, cell.Y);
                case Direction.Right: return !Level.IsWall(cell.X + 1, cell.Y);
                default: return false;
            }
        }

        /// <summary>Возвращает список съеденных клеток для сохранения.</summary>
        /// <returns>Список "x,y".</returns>
        public List<string> ExportEatenCells()
        {
            return Level.ExportEatenCells();
        }

        /// <summary>Восстанавливает съеденные клетки из сохранения.</summary>
        /// <param name="cells">Список "x,y".</param>
        public void ImportEatenCells(IEnumerable<string> cells)
        {
            Level.ImportEatenCells(cells);
            PelletsRemaining = Level.TotalPellets;

            if (PelletsRemaining <= 0)
            {
                State = GameState.Victory;
                RaiseSound(GameSound.Victory);
            }
        }

        /// <summary>Восстанавливает позицию Пакмана.</summary>
        /// <param name="x">Координата X.</param>
        /// <param name="y">Координата Y.</param>
        /// <param name="dir">Направление.</param>
        public void RestorePacman(double x, double y, Direction dir)
        {
            Pacman.X = x;
            Pacman.Y = y;
            Pacman.Direction = dir;
            NextDirection = Direction.None;
        }

        private static bool IsOpposite(Direction a, Direction b)
        {
            return (a == Direction.Up && b == Direction.Down) ||
                   (a == Direction.Down && b == Direction.Up) ||
                   (a == Direction.Left && b == Direction.Right) ||
                   (a == Direction.Right && b == Direction.Left);
        }

        private static bool IsAtCenter(Entity e)
        {
            return Math.Abs(e.X - Math.Round(e.X)) < 0.0001 &&
                   Math.Abs(e.Y - Math.Round(e.Y)) < 0.0001;
        }

        private void UpdatePacmanMovement(double dt)
        {
            double remaining = Pacman.Speed * dt;
            while (remaining > 0.000001)
            {
                if (Pacman.Direction == Direction.None)
                {
                    if (NextDirection != Direction.None && CanMoveFrom(Pacman.CellPosition, NextDirection))
                    {
                        Pacman.Direction = NextDirection;
                        NextDirection = Direction.None;
                    }
                    else break;
                }

                if (IsAtCenter(Pacman))
                {
                    int cx = (int)Math.Round(Pacman.X);
                    int cy = (int)Math.Round(Pacman.Y);
                    Pacman.X = cx; Pacman.Y = cy;

                    Position cell = new Position(cx, cy);
                    if (NextDirection != Direction.None && CanMoveFrom(cell, NextDirection))
                    {
                        Pacman.Direction = NextDirection;
                        NextDirection = Direction.None;
                    }
                    if (!CanMoveFrom(cell, Pacman.Direction))
                    {
                        Pacman.Direction = Direction.None;
                        break;
                    }

                    TryEatPellet(cell);
                    TryTeleportPacman(cell);
                }

                double dist;
                switch (Pacman.Direction)
                {
                    case Direction.Right: dist = (Math.Floor(Pacman.X + 0.0001) + 1) - Pacman.X; break;
                    case Direction.Left: dist = Pacman.X - (Math.Ceiling(Pacman.X - 0.0001) - 1); break;
                    case Direction.Down: dist = (Math.Floor(Pacman.Y + 0.0001) + 1) - Pacman.Y; break;
                    case Direction.Up: dist = Pacman.Y - (Math.Ceiling(Pacman.Y - 0.0001) - 1); break;
                    default: dist = 0; break;
                }

                if (dist <= 0.000001) break;
                double move = Math.Min(remaining, dist);

                switch (Pacman.Direction)
                {
                    case Direction.Right: Pacman.X += move; break;
                    case Direction.Left: Pacman.X -= move; break;
                    case Direction.Down: Pacman.Y += move; break;
                    case Direction.Up: Pacman.Y -= move; break;
                }

                remaining -= move;
                if (move < dist - 0.000001) break;
            }
        }

        /// <summary>
        /// Если Пакман стоит в клетке телепорта, переносит его в парную клетку.
        /// </summary>
        /// <param name="cell">Клетка Пакмана.</param>
        private void TryTeleportPacman(Position cell)
        {
            if (!Level.HasTeleport) return;

            Position target;
            if (!Level.TryGetTeleportTarget(cell, out target)) return;

            Pacman.X = target.X;
            Pacman.Y = target.Y;
            NextDirection = Direction.None;
        }

        private void TryEatPellet(Position cell)
        {
            if (cell.X < 0 || cell.X >= Level.Width || cell.Y < 0 || cell.Y >= Level.Height) return;

            CellType c = Level.GetCell(cell.X, cell.Y);
            if (c == CellType.Pellet)
            {
                Level.SetCell(cell.X, cell.Y, CellType.Empty);
                Level.MarkEaten(cell.X, cell.Y);
                PelletsRemaining--;
                Score += 10;
                RaiseSound(GameSound.Pellet);
            }
            else if (c == CellType.PowerPellet)
            {
                Level.SetCell(cell.X, cell.Y, CellType.Empty);
                Level.MarkEaten(cell.X, cell.Y);
                PelletsRemaining--;
                Score += 50;
                _ghostManager.StartFrightened();
                RaiseSound(GameSound.PowerPellet);
            }

            if (PelletsRemaining <= 0)
            {
                State = GameState.Victory;
                RaiseSound(GameSound.Victory);
            }
        }
    }
}