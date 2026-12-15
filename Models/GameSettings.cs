using System;

namespace PacManGame.Models
{
    /// <summary>
    /// Пользовательские настройки игры (сложность и громкость).
    /// Класс сериализуется в XML, поэтому имеет открытый конструктор без параметров
    /// и публичные свойства с геттерами и сеттерами.
    /// </summary>
    [Serializable]
    public class GameSettings
    {
        /// <summary>
        /// Множитель скорости Пакмана.
        /// </summary>
        public double PacmanSpeed { get; set; }

        /// <summary>
        /// Множитель скорости призраков.
        /// </summary>
        public double GhostSpeed { get; set; }

        /// <summary>
        /// Уровень громкости звука в диапазоне от 0 до 100.
        /// </summary>
        public int Volume { get; set; }

        /// <summary>
        /// Индекс текущего выбранного уровня (начиная с 0).
        /// </summary>
        public int CurrentLevelIndex { get; set; }

        /// <summary>
        /// Создаёт настройки игры со значениями по умолчанию.
        /// </summary>
        public GameSettings()
        {
            PacmanSpeed = 1.0;
            GhostSpeed = 0.8;
            Volume = 50;
            CurrentLevelIndex = 0;
        }
    }
}