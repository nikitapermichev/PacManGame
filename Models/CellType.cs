using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PacManGame.Models
{
    /// <summary>
    /// Тип клетки игрового лабиринта.
    /// </summary>
    public enum CellType
    {
        /// <summary>Стена.</summary>
        Wall,
        /// <summary>Пустая клетка.</summary>
        Empty,
        /// <summary>Точка (пелета).</summary>
        Pellet,
        /// <summary>Бонусная точка.</summary>
        PowerPellet
    }
}
