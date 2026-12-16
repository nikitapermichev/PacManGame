using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PacManGame.Models
{
    /// <summary>
    /// Направление движения сущности в игровом мире.
    /// </summary>
    public enum Direction
    {
        /// <summary>Нет движения.</summary>
        None,
        /// <summary>Вверх.</summary>
        Up,
        /// <summary>Вниз.</summary>
        Down,
        /// <summary>Влево.</summary>
        Left,
        /// <summary>Вправо.</summary>
        Right
    }
}
