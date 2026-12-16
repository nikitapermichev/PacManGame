using System;
using PacManGame.Models;

namespace PacManGame.Services
{
    /// <summary>
    /// Игровой движок: движение Пакмана, сбор точек, счёт, жизни и состояния игры.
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

        /// <summary>Время с начала раунда (секунды) — для анимации.</summary>
        public double ElapsedSeconds { get; private set; }

        /// <summary>Буферизованное следующее направление Пакмана.</summary>
        public Direction NextDirection { get; private set; }

        private readonly double _pacmanSpeedCells;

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
        /// Разворот на 180° применяется сразу, поворот — на ближайшем перекрёстке.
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
                // Если стоим и нет направления — пробуем стартовать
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

                // Выравнивание, если мы ровно в центре клетки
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

                // Расстояние до центра следующей клетки в текущем направлении
                double dist;
                switch (Pacman.Direction)
                {
                    case Direction.Right:
                        dist = (Math.Floor(Pacman.X + 0.0001) + 1) - Pacman.X;
                        break;
                    case Direction.Left:
                        dist = Pacman.X - (Math.Ceiling(Pacman.X - 0.0001) - 1);
                        break;
                    case Direction.Down:
                        dist = (Math.Floor(Pacman.Y + 0.0001) + 1) - Pacman.Y;
                        break;
                    case Direction.Up:
                        dist = Pacman.Y - (Math.Ceiling(Pacman.Y - 0.0001) - 1);
                        break;
                    default:
                        dist = 0;
                        break;
                }

                if (dist <= 0.000001)
                {
                    // Уже в центре, но направление не сменилось — выходим
                    break;
                }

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
                    break; // не дошли до центра следующей клетки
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
            }

            if (PelletsRemaining <= 0)
                State = GameState.Victory;
        }
    }
}