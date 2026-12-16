using System;
using System.Collections.Generic;
using PacManGame.Models;

namespace PacManGame.Services
{
    /// <summary>
    /// Игровой движок: Пакман, призраки, сбор точек, счёт, жизни и состояния игры.
    /// </summary>
    public class GameEngine
    {
        /// <summary>Текущий уровень.</summary>
        public Level Level { get; private set; }

        /// <summary>Пакман.</summary>
        public Entity Pacman { get; private set; }

        /// <summary>Текущее состояние игры.</summary>
        public GameState State { get; private set; }

        /// <summary>Текущий счёт.</summary>
        public int Score { get; private set; }

        /// <summary>Оставшиеся жизни.</summary>
        public int Lives { get; private set; }

        /// <summary>Сколько точек осталось съесть.</summary>
        public int PelletsRemaining { get; private set; }

        /// <summary>Время с начала раунда (секунды) для анимации.</summary>
        public double ElapsedSeconds { get; private set; }

        /// <summary>Буферизованное следующее направление Пакмана.</summary>
        public Direction NextDirection { get; private set; }

        /// <summary>Список призраков.</summary>
        public IReadOnlyList<Ghost> Ghosts { get { return _ghostManager.Ghosts; } }

        /// <summary>Оставшееся время режима испуга.</summary>
        public double FrightenedSecondsRemaining { get { return _ghostManager.FrightenedSecondsRemaining; } }

        private readonly double _pacmanSpeedCells;
        private readonly GhostManager _ghostManager;

        /// <summary>
        /// Создаёт движок для указанного уровня.
        /// </summary>
        /// <param name="level">Уровень игры.</param>
        /// <param name="settings">Пользовательские настройки.</param>
        /// <param name="initialScore">Начальный счёт.</param>
        /// <param name="initialLives">Начальное число жизней.</param>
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

        /// <summary>
        /// Возвращает Пакмана на стартовую позицию.
        /// </summary>
        public void ResetPacman()
        {
            Pacman = new Entity(Level.PacmanStart);
            Pacman.Speed = _pacmanSpeedCells;
            Pacman.Direction = Direction.None;
            NextDirection = Direction.None;
        }

        /// <summary>
        /// Задаёт желаемое направление Пакмана.
        /// </summary>
        /// <param name="direction">Новое направление.</param>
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

            if (Pacman.Direction == Direction.None &&
                CanMoveFrom(Pacman.CellPosition, direction))
            {
                Pacman.Direction = direction;
                NextDirection = Direction.None;
            }
        }

        /// <summary>Переключает паузу.</summary>
        public void TogglePause()
        {
            if (State == GameState.Playing) State = GameState.Paused;
            else if (State == GameState.Paused) State = GameState.Playing;
        }

        /// <summary>Снимает одну жизнь; при нуле жизней ставит GameOver.</summary>
        public void LoseLife()
        {
            if (State != GameState.Playing && State != GameState.Paused) return;

            Lives--;
            if (Lives <= 0)
            {
                Lives = 0;
                State = GameState.GameOver;
            }
            else
            {
                State = GameState.Playing;
                ResetPacman();
                _ghostManager.ResetAll();
            }
        }

        /// <summary>
        /// Обновляет состояние игры на заданный интервал времени.
        /// </summary>
        /// <param name="deltaSeconds">Прошедшее время в секундах.</param>
        public void Update(double deltaSeconds)
        {
            if (State != GameState.Playing) return;
            if (deltaSeconds <= 0) return;

            ElapsedSeconds += deltaSeconds;
            UpdatePacmanMovement(deltaSeconds);

            if (State != GameState.Playing)
                return;

            _ghostManager.Update(Level, Pacman, deltaSeconds);

            int scoreDelta;
            bool caught = _ghostManager.CheckCollisions(Pacman, out scoreDelta);
            if (scoreDelta > 0)
                Score += scoreDelta;

            if (caught)
                LoseLife();
        }

        /// <summary>
        /// Проверяет, можно ли двигаться из клетки в заданном направлении.
        /// </summary>
        /// <param name="cell">Текущая клетка.</param>
        /// <param name="direction">Направление.</param>
        /// <returns><c>true</c>, если впереди не стена.</returns>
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

        /// <summary>Проверяет, являются ли направления противоположными.</summary>
        /// <param name="a">Первое направление.</param>
        /// <param name="b">Второе направление.</param>
        /// <returns><c>true</c>, если направления противоположны.</returns>
        private static bool IsOpposite(Direction a, Direction b)
        {
            return (a == Direction.Up && b == Direction.Down) ||
                   (a == Direction.Down && b == Direction.Up) ||
                   (a == Direction.Left && b == Direction.Right) ||
                   (a == Direction.Right && b == Direction.Left);
        }

        /// <summary>Проверяет, находится ли сущность в центре клетки.</summary>
        /// <param name="e">Сущность.</param>
        /// <returns><c>true</c>, если координаты близки к целым.</returns>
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
                    if (NextDirection != Direction.None &&
                        CanMoveFrom(Pacman.CellPosition, NextDirection))
                    {
                        Pacman.Direction = NextDirection;
                        NextDirection = Direction.None;
                    }
                    else
                    {
                        break;
                    }
                }

                if (IsAtCenter(Pacman))
                {
                    int cx = (int)Math.Round(Pacman.X);
                    int cy = (int)Math.Round(Pacman.Y);
                    Pacman.X = cx;
                    Pacman.Y = cy;

                    Position cell = new Position(cx, cy);

                    if (NextDirection != Direction.None &&
                        CanMoveFrom(cell, NextDirection))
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

                if (dist <= 0.000001)
                    break;

                double move = Math.Min(remaining, dist);

                switch (Pacman.Direction)
                {
                    case Direction.Right: Pacman.X += move; break;
                    case Direction.Left: Pacman.X -= move; break;
                    case Direction.Down: Pacman.Y += move; break;
                    case Direction.Up: Pacman.Y -= move; break;
                }

                remaining -= move;

                if (move < dist - 0.000001)
                    break;
            }
        }

        private void TryEatPellet(Position cell)
        {
            if (cell.X < 0 || cell.X >= Level.Width ||
                cell.Y < 0 || cell.Y >= Level.Height)
            {
                return;
            }

            CellType c = Level.GetCell(cell.X, cell.Y);
            if (c == CellType.Pellet)
            {
                Level.SetCell(cell.X, cell.Y, CellType.Empty);
                PelletsRemaining--;
                Score += 10;
            }
            else if (c == CellType.PowerPellet)
            {
                Level.SetCell(cell.X, cell.Y, CellType.Empty);
                PelletsRemaining--;
                Score += 50;
                _ghostManager.StartFrightened();
            }

            if (PelletsRemaining <= 0)
                State = GameState.Victory;
        }
    }
}