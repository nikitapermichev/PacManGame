namespace PacManGame.Models
{
    /// <summary>
    /// Призрак игрового мира. Наследует базовую сущность Entity.
    /// </summary>
    public class Ghost : Entity
    {
        /// <summary>Тип призрака (алгоритм поведения).</summary>
        public GhostType Type { get; private set; }

        /// <summary>Стартовая позиция призрака для респауна.</summary>
        public Position StartPosition { get; private set; }

        /// <summary>Признак испуга: призрак уязвим и его можно съесть.</summary>
        public bool IsFrightened { get; set; }

        /// <summary>
        /// Создаёт призрака в указанной стартовой клетке.
        /// </summary>
        /// <param name="start">Стартовая клетка.</param>
        /// <param name="type">Тип призрака.</param>
        public Ghost(Position start, GhostType type) : base(start)
        {
            Type = type;
            StartPosition = start;
            IsFrightened = false;
            Direction = Direction.None;
        }

        /// <summary>
        /// Возвращает призрака на стартовую позицию и сбрасывает состояние испуга.
        /// </summary>
        public void ResetToStart()
        {
            X = StartPosition.X;
            Y = StartPosition.Y;
            Direction = Direction.None;
            IsFrightened = false;
        }
    }
}