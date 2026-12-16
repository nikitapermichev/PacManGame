using System;
using System.Collections.Generic;
using PacManGame.Models;

namespace PacManGame.Services
{
    /// <summary>
    /// Стратегия призрака: прямое преследование Пакмана (минимизация расстояния до его клетки).
    /// </summary>
    public class ChaseBehavior : IGhostBehavior
    {
        /// <inheritdoc/>
        public string Name { get { return "Direct Chase"; } }

        /// <inheritdoc/>
        public Direction ChooseDirection(Level level, Ghost ghost, Entity pacman, List<Direction> available, Random rng)
        {
            if (available == null || available.Count == 0)
                return Direction.None;

            Position cell = ghost.CellPosition;
            Position target = pacman.CellPosition;

            Direction best = available[0];
            int bestDist = int.MaxValue;

            foreach (Direction d in available)
            {
                Position next = Step(cell, d);
                int dist = Math.Abs(next.X - target.X) + Math.Abs(next.Y - target.Y);
                if (dist < bestDist)
                {
                    bestDist = dist;
                    best = d;
                }
            }

            return best;
        }

        /// <summary>
        /// Возвращает соседнюю клетку в заданном направлении.
        /// </summary>
        /// <param name="cell">Исходная клетка.</param>
        /// <param name="d">Направление шага.</param>
        /// <returns>Соседняя клетка.</returns>
        private static Position Step(Position cell, Direction d)
        {
            switch (d)
            {
                case Direction.Up: return new Position(cell.X, cell.Y - 1);
                case Direction.Down: return new Position(cell.X, cell.Y + 1);
                case Direction.Left: return new Position(cell.X - 1, cell.Y);
                case Direction.Right: return new Position(cell.X + 1, cell.Y);
                default: return cell;
            }
        }
    }
}