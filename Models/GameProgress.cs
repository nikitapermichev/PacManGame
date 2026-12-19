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

        /// <summary>Сколько точек осталось на текущем уровне (-1 = не сохранено).</summary>
        public int PelletsRemaining { get; set; }

        /// <summary>Координата X Пакмана (-1 = не сохранено).</summary>
        public double PacmanX { get; set; }

        /// <summary>Координата Y Пакмана (-1 = не сохранено).</summary>
        public double PacmanY { get; set; }

        /// <summary>Направление Пакмана (значение enum Direction).</summary>
        public int PacmanDirection { get; set; }

        /// <summary>Список съеденных клеток текущего уровня в формате "x,y".</summary>
        public List<string> EatenCells { get; set; }

        /// <summary>Создаёт прогресс по умолчанию.</summary>
        public GameProgress()
        {
            Score = 0;
            Lives = 3;
            CurrentLevelIndex = 0;
            LastGameWon = false;
            SelectedSkinId = "verity";
            UnlockedSkins = new List<string>();
            PelletsRemaining = -1;
            PacmanX = -1;
            PacmanY = -1;
            PacmanDirection = 0;
            EatenCells = new List<string>();
        }
    }
}