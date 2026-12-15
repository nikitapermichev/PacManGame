using System.Collections.Generic;

namespace PacManGame.Services
{
    /// <summary>
    /// Временная заглушка репозитория уровней для проверки работы форм.
    /// Позже будет заменена на полноценную реализацию с моделями Level/LevelData.
    /// </summary>
    public class LevelRepository
    {
        /// <summary>
        /// Список уровней (заглушка из 5 тестовых элементов).
        /// </summary>
        public IReadOnlyList<LevelStub> Levels { get; private set; }

        /// <summary>
        /// Создаёт репозиторий с 5 тестовыми уровнями.
        /// </summary>
        public LevelRepository()
        {
            Levels = new List<LevelStub>
            {
                CreateStub(0, "Classic 1", 13, 13, 66, 3, "(6,5)"),
                CreateStub(1, "Classic 2", 13, 13, 64, 3, "(1,1)"),
                CreateStub(2, "Classic 3", 13, 13, 68, 3, "(6,7)"),
                CreateStub(3, "Classic 4", 13, 13, 62, 3, "(6,1)"),
                CreateStub(4, "Classic 5", 13, 13, 60, 3, "(7,5)")
            };
        }

        private static LevelStub CreateStub(
            int index, string name, int width, int height,
            int pellets, int ghosts, string pacmanStart)
        {
            var ghostList = new List<string>();
            for (int i = 0; i < ghosts; i++)
                ghostList.Add("G" + (i + 1));

            return new LevelStub
            {
                Index = index,
                Name = name,
                Width = width,
                Height = height,
                TotalPellets = pellets,
                GhostStarts = ghostList,
                PacmanStart = pacmanStart
            };
        }
    }

    /// <summary>
    /// Упрощённая модель уровня для заглушки (используется только для отображения в списке).
    /// </summary>
    public class LevelStub
    {
        /// <summary>Порядковый номер уровня.</summary>
        public int Index { get; set; }

        /// <summary>Название уровня.</summary>
        public string Name { get; set; }

        /// <summary>Ширина сетки.</summary>
        public int Width { get; set; }

        /// <summary>Высота сетки.</summary>
        public int Height { get; set; }

        /// <summary>Количество точек на уровне.</summary>
        public int TotalPellets { get; set; }

        /// <summary>Список стартовых позиций призраков.</summary>
        public List<string> GhostStarts { get; set; }

        /// <summary>Стартовая позиция Пакмана.</summary>
        public string PacmanStart { get; set; }
    }
}