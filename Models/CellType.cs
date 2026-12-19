namespace PacManGame.Models
{
    /// <summary>
    /// Тип клетки игрового лабиринта.
    /// </summary>
    public enum CellType
    {
        /// <summary>Стена.</summary>
        Wall,
        /// <summary>Пустая клетка.</summary>
        Empty,
        /// <summary>Точка.</summary>
        Pellet,
        /// <summary>Энергетик.</summary>
        PowerPellet,
        /// <summary>Телепорт (первая пара).</summary>
        TeleportA,
        /// <summary>Телепорт (вторая пара).</summary>
        TeleportB
    }
}