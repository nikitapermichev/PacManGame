using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PacManGame.Models
{
    /// <summary>
    /// Координата клетки на игровой сетке.
    /// </summary>
    public readonly struct Position : IEquatable<Position>
    {
        /// <summary>Координата X (столбец).</summary>
        public int X { get; }

        /// <summary>Координата Y (строка).</summary>
        public int Y { get; }

        /// <summary>
        /// Создаёт позицию с указанными координатами.
        /// </summary>
        /// <param name="x">Координата по оси X.</param>
        /// <param name="y">Координата по оси Y.</param>
        public Position(int x, int y)
        {
            X = x;
            Y = y;
        }

        /// <inheritdoc/>
        public bool Equals(Position other) => X == other.X && Y == other.Y;

        /// <inheritdoc/>
        public override bool Equals(object obj) => obj is Position && Equals((Position)obj);

        /// <inheritdoc/>
        public override int GetHashCode()
        {
            unchecked
            {
                return (X * 397) ^ Y;
            }
        }

        /// <inheritdoc/>
        public override string ToString() => string.Format("({0},{1})", X, Y);
    }
}
