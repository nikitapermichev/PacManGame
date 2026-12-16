using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PacManGame.Models
{
    /// <summary>
    /// Базовая сущность игрового мира (Пакман, призрак).
    /// Хранит точную позицию в единицах клеток для плавного движения.
    /// </summary>
    public class Entity
    {
        /// <summary>Точная координата X (в клетках).</summary>
        public double X { get; set; }

        /// <summary>Точная координата Y (в клетках).</summary>
        public double Y { get; set; }

        /// <summary>Текущее направление движения.</summary>
        public Direction Direction { get; set; }

        /// <summary>Скорость в клетках в секунду.</summary>
        public double Speed { get; set; }

        /// <summary>Целочисленная позиция клетки.</summary>
        public Position CellPosition
        {
            get { return new Position((int)System.Math.Round(X), (int)System.Math.Round(Y)); }
        }

        /// <summary>
        /// Создаёт сущность в указанной клетке.
        /// </summary>
        /// <param name="position">Стартовая клетка.</param>
        public Entity(Position position)
        {
            X = position.X;
            Y = position.Y;
            Direction = Direction.None;
            Speed = 6.0;
        }
    }
}
