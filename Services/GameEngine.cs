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

        /// <summary>Время с начала раунда (секунды) — используется для анимации.</summary>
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
        /// Разворот назад применяется сразу, поворот — на ближайшем перекрёстке.
        /// </summary>
        /// <param name="direction">Новое направление.</param>
        public void SetDirection(Direction direction)
        {
            if (State != GameState.Playing) return;
            if (direction == Direction.None) return;

            // Разворот на 180° можно делать сразу
            if (IsOpposite(Pacman.Direction, direction))
            {
                Pacman.Direction = direction;
                NextDirection = Direction.None;
                return;
            }

            NextDirection = direction;

            // Если стоим — пробуем стартовать сразу
            if (Pacman.Direction == Direction.None &&
                CanMoveFrom(Pacman.CellPosition, direction))
            {
                Pacman.Direction = direction;
                NextDirection = Direction.None;
            }
        }

        /// <summary>
        /// Переключает паузу.
        /// </summary>
        public void TogglePause()
        {
            if (State == GameState.Playing) State = GameState.Paused;
            else if (State == GameState.Paused) State = GameState.Playing;
        }

        /// <summary>
        /// Снимает одну жизнь; при нуле жизней ставит GameOver.
        /// </summary>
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

        private void UpdatePacmanMovement(double dt)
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
                    return;
                }
            }

            double remaining = Pacman.Speed * dt;

            while (remaining > 0.0001)
            {
                Position cell = Pacman.CellPosition;
                double dx = Pacman.X - cell.X;
                double dy = Pacman.Y - cell.Y;

                // В центре клетки — выравниваем и проверяем поворот/стену
                if (Math.Abs(dx) < 0.001 && Math.Abs(dy) < 0.001)
                {
                    Pacman.X = cell.X;
                    Pacman.Y = cell.Y;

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

                double distToCenter = GetDistanceToCenter(Pacman, cell);
                double move = Math.Min(remaining, distToCenter);

                ApplyDirectionStep(Pacman, Pacman.Direction, move);
                remaining -= move;

                if (move < distToCenter - 0.0001)
                    break; // не дошли до центра следующей клетки
            }
        }

        private static double GetDistanceToCenter(Entity e, Position cell)
        {
            switch (e.Direction)
            {
                case Direction.Up: return Math.Abs(e.Y - (cell.Y - 1));
                case Direction.Down: return Math.Abs((cell.Y + 1) - e.Y);
                case Direction.Left: return Math.Abs(e.X - (cell.X - 1));
                case Direction.Right: return Math.Abs((cell.X + 1) - e.X);
                default: return 0;
            }
        }

        private static void ApplyDirectionStep(Entity e, Direction d, double amount)
        {
            switch (d)
            {
                case Direction.Up: e.Y -= amount; break;
                case Direction.Down: e.Y += amount; break;
                case Direction.Left: e.X -= amount; break;
                case Direction.Right: e.X += amount; break;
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