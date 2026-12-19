using System;

namespace PacManGame.Models
{
    /// <summary>
    /// Пользовательские настройки игры.
    /// </summary>
    [Serializable]
    public class GameSettings
    {
        /// <summary>Множитель скорости Пакмана.</summary>
        public double PacmanSpeed { get; set; }

        /// <summary>Множитель скорости призраков.</summary>
        public double GhostSpeed { get; set; }

        /// <summary>Количество призраков (1–4).</summary>
        public int GhostCount { get; set; }

        /// <summary>Громкость (0–100).</summary>
        public int Volume { get; set; }

        /// <summary>Индекс текущего уровня (с 0).</summary>
        public int CurrentLevelIndex { get; set; }

        /// <summary>Создаёт настройки по умолчанию.</summary>
        public GameSettings()
        {
            PacmanSpeed = 1.0;
            GhostSpeed = 0.8;
            GhostCount = 3;
            Volume = 50;
            CurrentLevelIndex = 0;
        }
    }
}