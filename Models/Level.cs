using System;
using System.Collections.Generic;

namespace PacManGame.Models
{
    /// <summary>
    /// Игровой уровень: разобранная сетка, стартовые позиции и подсчёт точек.
    /// </summary>
    public class Level
    {
        /// <summary>Позиция телепорта A.</summary>
        public Position TeleportA { get; private set; }

        /// <summary>Позиция телепорта B.</summary>
        public Position TeleportB { get; private set; }

        /// <summary>Есть ли на уровне оба телепорта.</summary>
        public bool HasTeleport
        {
            get { return _hasTeleportA && _hasTeleportB; }
        }

        private bool _hasTeleportA;
        private bool _hasTeleportB;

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

        /// <summary>Флаги съеденных клеток (true — точка/энергетик съедены).</summary>
        public bool[,] Eaten { get; private set; }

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
            Eaten = new bool[0, 0];
            GhostStarts = new List<Position>();
            _hasTeleportA = false;
            _hasTeleportB = false;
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
            Eaten = new bool[Width, Height];
            GhostStarts.Clear();
            TotalPellets = 0;
            _hasTeleportA = false;
            _hasTeleportB = false;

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
                        case 'T':
                            Cells[x, y] = CellType.Empty;
                            TeleportA = new Position(x, y);
                            _hasTeleportA = true;
                            break;
                        case 't':
                            Cells[x, y] = CellType.Empty;
                            TeleportB = new Position(x, y);
                            _hasTeleportB = true;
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

        /// <summary>Проверяет, является ли клетка стеной или вне поля.</summary>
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

        /// <summary>Помечает клетку как съеденную.</summary>
        /// <param name="x">Координата X.</param>
        /// <param name="y">Координата Y.</param>
        public void MarkEaten(int x, int y)
        {
            if (x >= 0 && x < Width && y >= 0 && y < Height)
                Eaten[x, y] = true;
        }

        /// <summary>Возвращает список съеденных клеток в формате "x,y".</summary>
        /// <returns>Список строк.</returns>
        public List<string> ExportEatenCells()
        {
            var list = new List<string>();
            for (int y = 0; y < Height; y++)
                for (int x = 0; x < Width; x++)
                    if (Eaten[x, y])
                        list.Add(x + "," + y);
            return list;
        }

        /// <summary>Восстанавливает съеденные клетки из списка "x,y".</summary>
        /// <param name="cells">Список строк "x,y".</param>
        public void ImportEatenCells(IEnumerable<string> cells)
        {
            if (cells == null) return;

            foreach (string s in cells)
            {
                string[] parts = s.Split(',');
                if (parts.Length != 2) continue;

                int x, y;
                if (int.TryParse(parts[0], out x) && int.TryParse(parts[1], out y))
                {
                    if (x >= 0 && x < Width && y >= 0 && y < Height)
                    {
                        Eaten[x, y] = true;
                        CellType c = Cells[x, y];
                        if (c == CellType.Pellet || c == CellType.PowerPellet)
                        {
                            Cells[x, y] = CellType.Empty;
                            TotalPellets--;
                            if (TotalPellets < 0) TotalPellets = 0;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Возвращает парную клетку телепорта, если указанная клетка — телепорт.
        /// </summary>
        /// <param name="cell">Клетка, в которую вошёл персонаж.</param>
        /// <param name="target">Парная клетка телепорта.</param>
        /// <returns><c>true</c>, если клетка является телепортом.</returns>
        public bool TryGetTeleportTarget(Position cell, out Position target)
        {
            target = cell;

            if (!HasTeleport) return false;

            if (cell.Equals(TeleportA))
            {
                target = TeleportB;
                return true;
            }

            if (cell.Equals(TeleportB))
            {
                target = TeleportA;
                return true;
            }

            return false;
        }
    }
}