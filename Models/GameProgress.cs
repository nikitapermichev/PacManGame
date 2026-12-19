using System;
using System.Collections.Generic;

namespace PacManGame.Models
{
    /// <summary>
    /// Сохраняемый прогресс игры: счёт, жизни, текущий уровень, результат и скины.
    /// </summary>
    [Serializable]
    public class GameProgress
    {
        /// <summary>Текущий набранный счёт.</summary>
        public int Score { get; set; }

        /// <summary>Количество оставшихся жизней Пакмана.</summary>
        public int Lives { get; set; }

        /// <summary>Индекс текущего уровня (с 0).</summary>
        public int CurrentLevelIndex { get; set; }

        /// <summary>Признак победы в последней игре.</summary>
        public bool LastGameWon { get; set; }

        /// <summary>Идентификатор выбранного скина.</summary>
        public string SelectedSkinId { get; set; }

        /// <summary>Список открытых скинов.</summary>
        public List<string> UnlockedSkins { get; set; }

        /// <summary>Создаёт прогресс со значениями по умолчанию.</summary>
        public GameProgress()
        {
            Score = 0;
            Lives = 3;
            CurrentLevelIndex = 0;
            LastGameWon = false;
            SelectedSkinId = "classic";
            UnlockedSkins = new List<string> { "classic" };
        }
    }
}