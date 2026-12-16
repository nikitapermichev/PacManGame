using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PacManGame.Models
{
    /// <summary>
    /// Состояние игры.
    /// </summary>
    public enum GameState
    {
        /// <summary>Игра идёт.</summary>
        Playing,
        /// <summary>Пауза.</summary>
        Paused,
        /// <summary>Проигрыш.</summary>
        GameOver,
        /// <summary>Победа.</summary>
        Victory
    }
}
