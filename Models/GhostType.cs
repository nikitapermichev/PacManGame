namespace PacManGame.Models
{
    /// <summary>
    /// Тип призрака, определяющий алгоритм его поведения.
    /// </summary>
    public enum GhostType
    {
        /// <summary>Прямое преследование Пакмана.</summary>
        Chaser,
        /// <summary>Попытка зайти наперёд по направлению движения Пакмана.</summary>
        Ambusher,
        /// <summary>Случайное блуждание по лабиринту.</summary>
        Wanderer
    }
}