using System;
using System.Collections.Generic;
using PacManGame.Models;

namespace PacManGame.Services
{
    /// <summary>
    /// Стратегия призрака: случайное блуждание по лабиринту.
    /// </summary>
    public class RandomBehavior : IGhostBehavior
    {
        /// <inheritdoc/>
        public string Name { get { return "Random Wander"; } }

        /// <inheritdoc/>
        public Direction ChooseDirection(Level level, Ghost ghost, Entity pacman, List<Direction> available, Random rng)
        {
            if (available == null || available.Count == 0)
                return Direction.None;

            if (rng == null)
                return available[0];

            return available[rng.Next(available.Count)];
        }
    }
}