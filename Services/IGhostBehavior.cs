using System;
using System.Collections.Generic;
using PacManGame.Models;

namespace PacManGame.Services
{
    /// <summary>
    /// Интерфейс стратегии поведения призрака.
    /// </summary>
    public interface IGhostBehavior
    {
        /// <summary>Человекочитаемое название алгоритма.</summary>
        string Name { get; }

        /// <summary>
        /// Выбирает направление движения призрака в клетке согласно стратегии.
        /// </summary>
        /// <param name="level">Текущий уровень.</param>
        /// <param name="ghost">Призрак, выбирающий направление.</param>
        /// <param name="pacman">Пакман (цель преследования).</param>
        /// <param name="available">Доступные направления (без стен и, по возможности, без разворота).</param>
        /// <param name="rng">Генератор случайных чисел.</param>
        /// <returns>Выбранное направление.</returns>
        Direction ChooseDirection(Level level, Ghost ghost, Entity pacman, List<Direction> available, Random rng);
    }
}