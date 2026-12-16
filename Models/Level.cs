using System;
using System.Collections.Generic;

namespace PacManGame.Models
{
    /// <summary>
    /// Игровой уровень: разобранная сетка, стартовые позиции и подсчёт точек.
    /// </summary>
    public class Level
    {
        /// <summary>Название уровня.</summary>
        public string Name { get; set; }

        /// <summary>Порядковый номер уровня.</summary>
        public int Index { get; set; }

        /// <summary>Ширина сетки в клетках.</summary>
        public int Width { get; private set; }

        /// <summary>Высота сетки в клетках.</summary>
        public int Height { get; private set; }

        /// <summary>Типы клеток уровня.</summary>
        public CellType[,] Cells { get; private set; }

        /// <summary>Стартовая позиция Пакмана.</summary>
        public Position PacmanStart { get; private set; }

        /// <summary>Стартовые позиции призраков.</summary>
        public List<Position> GhostStarts { get; private set; }

        /// <summary>Общее количество точек на уровне.</summary>
        public int TotalPellets { get; private set; }

        /// <summary>Конструктор по умолчанию.</summary>
        public Level()
        {
            Name = string.Empty;
            Cells = new CellType[0, 0];
            GhostStarts = new List<Position>();
        }

        /// <summary>
        /// Создаёт уровень по сериализуемому описанию.
        /// </summary>
        /// <param name="data">Данные уровня.</param>
        public Level(LevelData data) : this()
        {
            if (data == null)
                throw new ArgumentNullException("data");

            Name = data.Name ?? string.Empty;
            Index = data.Index;
            Parse(data.Rows);
        }

        private void Parse(string[] rows)
        {
            if (rows == null || rows.Length == 0)
                throw new ArgumentException("Пустой уровень.");

            Height = rows.Length;
            Width = rows[0].Length;
            foreach (string r in rows)
                if (r.Length != Width)
                    throw new ArgumentException("Строки уровня разной длины.");

            if (Width < 5 || Height < 5)
                throw new ArgumentException("Уровень слишком маленький (минимум 5x5).");

            Cells = new CellType[Width, Height];
            GhostStarts.Clear();
            TotalPellets = 0;

            bool hasPacman = false;

            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    char c = rows[y][x];
                    switch (c)
                    {
                        case '#':
                            Cells[x, y] = CellType.Wall;
                            break;
                        case '.':
                            Cells[x, y] = CellType.Pellet;
                            TotalPellets++;
                            break;
                        case 'o':
                            Cells[x, y] = CellType.PowerPellet;
                            TotalPellets++;
                            break;
                        case 'P':
                            Cells[x, y] = CellType.Empty;
                            PacmanStart = new Position(x, y);
                            hasPacman = true;
                            break;
                        case 'G':
                            Cells[x, y] = CellType.Empty;
                            GhostStarts.Add(new Position(x, y));
                            break;
                        case ' ':
                        case '-':
                        case '_':
                            Cells[x, y] = CellType.Empty;
                            break;
                        default:
                            throw new ArgumentException(
                                string.Format("Неизвестный символ '{0}' в строке {1}, столбце {2}.", c, y + 1, x + 1));
                    }
                }
            }

            if (!hasPacman)
                throw new ArgumentException("В уровне отсутствует старт Пакмана (символ 'P').");

            if (GhostStarts.Count == 0)
                throw new ArgumentException("В уровне отсутствует старт призрака (символ 'G').");
        }

        /// <summary>
        /// Проверяет, является ли клетка стеной или вне поля.
        /// </summary>
        /// <param name="x">Координата X.</param>
        /// <param name="y">Координата Y.</param>
        /// <returns><c>true</c>, если клетка — стена или вне поля.</returns>
        public bool IsWall(int x, int y)
        {
            if (x < 0 || x >= Width || y < 0 || y >= Height) return true;
            return Cells[x, y] == CellType.Wall;
        }

        /// <summary>Возвращает тип клетки.</summary>
        /// <param name="x">Координата X.</param>
        /// <param name="y">Координата Y.</param>
        /// <returns>Тип клетки.</returns>
        public CellType GetCell(int x, int y) => Cells[x, y];

        /// <summary>Устанавливает тип клетки.</summary>
        /// <param name="x">Координата X.</param>
        /// <param name="y">Координата Y.</param>
        /// <param name="cellType">Новый тип клетки.</param>
        public void SetCell(int x, int y, CellType cellType) => Cells[x, y] = cellType;
    }
}