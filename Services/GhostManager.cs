using System;
using System.Collections.Generic;
using PacManGame.Models;

namespace PacManGame.Services
{
    /// <summary>
    /// Менеджер призраков: инициализация, движение по сетке, выбор направления,
    /// режим испуга и проверка столкновений с Пакманом.
    /// </summary>
    public class GhostManager
    {
        private const double FrightenedDurationDefault = 7.0;
        private const double StartDelaySeconds = 1.0;

        private readonly List<Ghost> _ghosts = new List<Ghost>();
        private readonly Dictionary<GhostType, IGhostBehavior> _behaviors;
        private readonly Random _rng = new Random();

        private readonly double _baseGhostSpeed;

        private double _frightenedTimer;
        private double _startDelay;

        /// <summary>Список всех призраков.</summary>
        public IReadOnlyList<Ghost> Ghosts { get { return _ghosts; } }

        /// <summary>Оставшееся время режима испуга в секундах.</summary>
        public double FrightenedSecondsRemaining { get { return _frightenedTimer; } }

        /// <summary>Признак активного режима испуга.</summary>
        public bool IsFrightenedMode { get { return _frightenedTimer > 0; } }

        /// <summary>
        /// Создаёт менеджер призраков для указанного уровня и настроек.
        /// </summary>
        /// <param name="level">Текущий уровень.</param>
        /// <param name="settings">Настройки игры.</param>
        public GhostManager(Level level, GameSettings settings)
        {
            if (level == null) throw new ArgumentNullException("level");
            if (settings == null) throw new ArgumentNullException("settings");

            double ghostMultiplier = Math.Max(0.5, Math.Min(2.0, settings.GhostSpeed));
            _baseGhostSpeed = 5.0 * ghostMultiplier;

            _behaviors = new Dictionary<GhostType, IGhostBehavior>
            {
                { GhostType.Chaser, new ChaseBehavior() },
                { GhostType.Ambusher, new AmbusherBehavior() },
                { GhostType.Wanderer, new RandomBehavior() }
            };

            CreateGhosts(level);
        }

        private void CreateGhosts(Level level)
        {
            _ghosts.Clear();

            for (int i = 0; i < level.GhostStarts.Count; i++)
            {
                GhostType type;
                switch (i % 3)
                {
                    case 0: type = GhostType.Chaser; break;
                    case 1: type = GhostType.Ambusher; break;
                    default: type = GhostType.Wanderer; break;
                }

                var ghost = new Ghost(level.GhostStarts[i], type);
                ghost.Speed = _baseGhostSpeed;
                _ghosts.Add(ghost);
            }

            _frightenedTimer = 0;
            _startDelay = StartDelaySeconds;
        }

        /// <summary>
        /// Сбрасывает всех призраков на стартовые позиции и снимает испуг.
        /// </summary>
        public void ResetAll()
        {
            foreach (Ghost g in _ghosts)
                g.ResetToStart();

            _frightenedTimer = 0;
            _startDelay = StartDelaySeconds;
        }

        /// <summary>
        /// Включает режим испуга для всех призраков.
        /// </summary>
        /// <param name="seconds">Длительность испуга в секундах.</param>
        public void StartFrightened(double seconds = FrightenedDurationDefault)
        {
            _frightenedTimer = Math.Max(_frightenedTimer, seconds);
            foreach (Ghost g in _ghosts)
                g.IsFrightened = true;
        }

        /// <summary>
        /// Обновляет движение всех призраков на заданный интервал времени.
        /// </summary>
        /// <param name="level">Текущий уровень.</param>
        /// <param name="pacman">Пакман.</param>
        /// <param name="dt">Прошедшее время в секундах.</param>
        public void Update(Level level, Entity pacman, double dt)
        {
            if (dt <= 0) return;

            if (_startDelay > 0)
            {
                _startDelay -= dt;
                return;
            }

            if (_frightenedTimer > 0)
            {
                _frightenedTimer -= dt;
                if (_frightenedTimer <= 0)
                {
                    _frightenedTimer = 0;
                    foreach (Ghost g in _ghosts)
                        g.IsFrightened = false;
                }
            }

            foreach (Ghost ghost in _ghosts)
                UpdateGhostMovement(level, ghost, pacman, dt);
        }

        private void UpdateGhostMovement(Level level, Ghost ghost, Entity pacman, double dt)
        {
            double speed = _baseGhostSpeed * (ghost.IsFrightened ? 0.6 : 1.0);
            ghost.Speed = speed;

            double remaining = speed * dt;

            while (remaining > 0.000001)
            {
                if (IsAtCenter(ghost))
                {
                    int cx = (int)Math.Round(ghost.X);
                    int cy = (int)Math.Round(ghost.Y);
                    ghost.X = cx;
                    ghost.Y = cy;

                    Position cell = new Position(cx, cy);
                    Direction chosen = ChooseDirection(level, ghost, pacman, cell);

                    if (chosen == Direction.None)
                        break;

                    ghost.Direction = chosen;
                }

                double dist = DistanceToNextCenter(ghost);
                if (dist <= 0.000001)
                    break;

                double move = Math.Min(remaining, dist);

                switch (ghost.Direction)
                {
                    case Direction.Right: ghost.X += move; break;
                    case Direction.Left: ghost.X -= move; break;
                    case Direction.Down: ghost.Y += move; break;
                    case Direction.Up: ghost.Y -= move; break;
                    default:
                        return;
                }

                remaining -= move;

                if (move < dist - 0.000001)
                    break;
            }
        }

        private Direction ChooseDirection(Level level, Ghost ghost, Entity pacman, Position cell)
        {
            var allValid = new List<Direction>();

            if (!level.IsWall(cell.X, cell.Y - 1)) allValid.Add(Direction.Up);
            if (!level.IsWall(cell.X, cell.Y + 1)) allValid.Add(Direction.Down);
            if (!level.IsWall(cell.X - 1, cell.Y)) allValid.Add(Direction.Left);
            if (!level.IsWall(cell.X + 1, cell.Y)) allValid.Add(Direction.Right);

            if (allValid.Count == 0)
                return Direction.None;

            var available = new List<Direction>();
            Direction opposite = GetOpposite(ghost.Direction);

            foreach (Direction d in allValid)
            {
                if (ghost.Direction != Direction.None && d == opposite)
                    continue;
                available.Add(d);
            }

            if (available.Count == 0)
                available = allValid;

            if (ghost.IsFrightened)
            {
                return available[_rng.Next(available.Count)];
            }

            IGhostBehavior behavior;
            if (!_behaviors.TryGetValue(ghost.Type, out behavior))
                behavior = _behaviors[GhostType.Wanderer];

            return behavior.ChooseDirection(level, ghost, pacman, available, _rng);
        }

        /// <summary>
        /// Проверяет столкновения призраков с Пакманом.
        /// </summary>
        /// <param name="pacman">Пакман.</param>
        /// <param name="scoreDelta">Начисленные очки (за съеденных призраков).</param>
        /// <returns><c>true</c>, если Пакман пойман обычным призраком.</returns>
        public bool CheckCollisions(Entity pacman, out int scoreDelta)
        {
            scoreDelta = 0;

            for (int i = 0; i < _ghosts.Count; i++)
            {
                Ghost g = _ghosts[i];
                double dx = g.X - pacman.X;
                double dy = g.Y - pacman.Y;

                if (Math.Abs(dx) + Math.Abs(dy) > 0.75)
                    continue;

                if (g.IsFrightened)
                {
                    g.ResetToStart();
                    scoreDelta += 200;
                }
                else
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Проверяет, находится ли сущность ровно в центре клетки.
        /// </summary>
        /// <param name="e">Сущность.</param>
        /// <returns><c>true</c>, если координаты близки к целым.</returns>
        private static bool IsAtCenter(Entity e)
        {
            return Math.Abs(e.X - Math.Round(e.X)) < 0.001 &&
                   Math.Abs(e.Y - Math.Round(e.Y)) < 0.001;
        }

        /// <summary>
        /// Вычисляет расстояние до центра следующей клетки в текущем направлении движения.
        /// </summary>
        /// <param name="e">Сущность.</param>
        /// <returns>Расстояние в клетках.</returns>
        private static double DistanceToNextCenter(Entity e)
        {
            switch (e.Direction)
            {
                case Direction.Right: return (Math.Floor(e.X + 0.0001) + 1) - e.X;
                case Direction.Left: return e.X - (Math.Ceiling(e.X - 0.0001) - 1);
                case Direction.Down: return (Math.Floor(e.Y + 0.0001) + 1) - e.Y;
                case Direction.Up: return e.Y - (Math.Ceiling(e.Y - 0.0001) - 1);
                default: return 0;
            }
        }

        /// <summary>
        /// Возвращает противоположное направление.
        /// </summary>
        /// <param name="d">Исходное направление.</param>
        /// <returns>Противоположное направление или None.</returns>
        private static Direction GetOpposite(Direction d)
        {
            switch (d)
            {
                case Direction.Up: return Direction.Down;
                case Direction.Down: return Direction.Up;
                case Direction.Left: return Direction.Right;
                case Direction.Right: return Direction.Left;
                default: return Direction.None;
            }
        }
    }
}