namespace PacManGame.Models
{
    /// <summary>
    /// Тип игрового звукового события.
    /// </summary>
    public enum GameSound
    {
        /// <summary>Поедание обычной точки.</summary>
        Pellet,
        /// <summary>Поедание энергетика (бонуса).</summary>
        PowerPellet,
        /// <summary>Поедание испуганного призрака.</summary>
        GhostEaten,
        /// <summary>Потеря жизни.</summary>
        LifeLost,
        /// <summary>Победа на уровне.</summary>
        Victory,
        /// <summary>Игра окончена (нет жизней).</summary>
        GameOver
    }
}