using System;
using System.Collections.Generic;

namespace PacManGame.Models
{
    /// <summary>
    /// Сохраняемый прогресс игры.
    /// </summary>
    [Serializable]
    public class GameProgress
    {
        /// <summary>Текущий счёт.</summary>
        public int Score { get; set; }

        /// <summary>Количество жизней.</summary>
        public int Lives { get; set; }

        /// <summary>Индекс текущего уровня.</summary>
        public int CurrentLevelIndex { get; set; }

        /// <summary>Победа в последней игре.</summary>
        public bool LastGameWon { get; set; }

        /// <summary>Выбранный скин.</summary>
        public string SelectedSkinId { get; set; }

        /// <summary>Открытые скины.</summary>
        public List<string> UnlockedSkins { get; set; }

        /// <summary>Создаёт прогресс по умолчанию.</summary>
        public GameProgress()
        {
            Score = 0;
            Lives = 3;
            CurrentLevelIndex = 0;
            LastGameWon = false;
            SelectedSkinId = "verity";
            UnlockedSkins = new List<string>();
        }
    }
}