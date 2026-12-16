using System;
using System.Collections.Generic;
using PacManGame.Models;

namespace PacManGame.Services
{
    /// <summary>
    /// Стратегия призрака: заход наперёд Пакмана (целится в клетку на 4 шага впереди).
    /// </summary>
    public class AmbusherBehavior : IGhostBehavior
    {
        private const int LeadCells = 4;

        /// <inheritdoc/>
        public string Name { get { return "Ambush Ahead"; } }

        /// <inheritdoc/>
        public Direction ChooseDirection(Level level, Ghost ghost, Entity pacman, List<Direction> available, Random rng)
        {
            if (available == null || available.Count == 0)
                return Direction.None;

            Position cell = ghost.CellPosition;
            Position pacCell = pacman.CellPosition;

            int targetX = pacCell.X;
            int targetY = pacCell.Y;

            switch (pacman.Direction)
            {
                case Direction.Up: targetY -= LeadCells; break;
                case Direction.Down: targetY += LeadCells; break;
                case Direction.Left: targetX -= LeadCells; break;
                case Direction.Right: targetX += LeadCells; break;
                default:
                    // Если Пакман стоит, целимся в него самого
                    break;
            }

            Direction best = available[0];
            int bestDist = int.MaxValue;

            foreach (Direction d in available)
            {
                Position next = Step(cell, d);
                int dist = Math.Abs(next.X - targetX) + Math.Abs(next.Y - targetY);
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