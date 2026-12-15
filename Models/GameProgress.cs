using System;

namespace PacManGame.Models
{
    /// <summary>
    /// Сохраняемый прогресс игры: счёт, жизни, текущий уровень и результат последней игры.
    /// Класс сериализуется в XML, поэтому имеет открытый конструктор без параметров.
    /// </summary>
    [Serializable]
    public class GameProgress
    {
        /// <summary>
        /// Текущий набранный счёт.
        /// </summary>
        public int Score { get; set; }

        /// <summary>
        /// Количество оставшихся жизней Пакмана.
        /// </summary>
        public int Lives { get; set; }

        /// <summary>
        /// Индекс текущего уровня (начиная с 0).
        /// </summary>
        public int CurrentLevelIndex { get; set; }

        /// <summary>
        /// Признак того, что последняя игра завершилась победой.
        /// </summary>
        public bool LastGameWon { get; set; }

        /// <summary>
        /// Создаёт прогресс игры со значениями по умолчанию.
        /// </summary>
        public GameProgress()
        {
            Score = 0;
            Lives = 3;
            CurrentLevelIndex = 0;
            LastGameWon = false;
        }
    }
}