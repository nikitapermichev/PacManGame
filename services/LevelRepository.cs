using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using PacManGame.Models;

namespace PacManGame.Services
{
    /// <summary>
    /// Репозиторий игровых уровней. Загружает уровни из текстовых файлов *.txt
    /// в папке Levels рядом с исполняемым файлом. Если папки или файлов нет —
    /// автоматически создаёт 5 стандартных уровней.
    /// </summary>
    public class LevelRepository
    {
        private readonly string _levelsDir;
        private readonly List<LevelData> _levelDatas;
        private readonly List<Level> _levels;
        private readonly List<string> _loadErrors;

        /// <summary>Готовые к игре разобранные уровни.</summary>
        public IReadOnlyList<Level> Levels { get { return _levels; } }

        /// <summary>Ошибки, возникшие при чтении файлов уровней.</summary>
        public IReadOnlyList<string> LoadErrors { get { return _loadErrors; } }

        /// <summary>Полный путь к папке с текстовыми файлами уровней.</summary>
        public string LevelsDirectory { get { return _levelsDir; } }

        /// <summary>
        /// Создаёт репозиторий, загружает уровни из папки Levels.
        /// </summary>
        public LevelRepository()
        {
            _levelsDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Levels");
            _levelDatas = new List<LevelData>();
            _levels = new List<Level>();
            _loadErrors = new List<string>();

            EnsureDefaultFiles(_levelsDir);
            LoadFromDirectory(_levelsDir);

            if (_levels.Count == 0)
            {
                // Если все файлы оказались битыми — подстрахуемся встроенными уровнями
                _levelDatas.Clear();
                _levelDatas.AddRange(CreateDefaultLevelDatas());
                _levels.AddRange(_levelDatas.Select(d => new Level(d)));
                _loadErrors.Add("Все файлы уровней содержали ошибки. Загружены встроенные уровни по умолчанию.");
            }
        }

        /// <summary>
        /// Возвращает описания всех загруженных уровней.
        /// </summary>
        /// <returns>Список описаний уровней.</returns>
        public List<LevelData> ExportLevels()
        {
            return _levelDatas;
        }

        private void LoadFromDirectory(string dir)
        {
            _levelDatas.Clear();
            _levels.Clear();
            _loadErrors.Clear();

            string[] files = Directory.GetFiles(dir, "*.txt")
                                      .OrderBy(f => f, StringComparer.OrdinalIgnoreCase)
                                      .ToArray();

            int index = 0;
            foreach (string file in files)
            {
                try
                {
                    LevelData data = ReadLevelFile(file, index);
                    Level level = new Level(data); // проверка корректности
                    _levelDatas.Add(data);
                    _levels.Add(level);
                    index++;
                }
                catch (Exception ex)
                {
                    _loadErrors.Add(string.Format("{0}: {1}", Path.GetFileName(file), ex.Message));
                }
            }
        }

        private static LevelData ReadLevelFile(string file, int index)
        {
            string[] rawLines = File.ReadAllLines(file, Encoding.UTF8);
            var rows = new List<string>();
            string name = Path.GetFileNameWithoutExtension(file);

            foreach (string raw in rawLines)
            {
                string line = raw.TrimEnd('\r');
                if (line.StartsWith(";")) continue;       // комментарий
                if (line.StartsWith("Name=", StringComparison.OrdinalIgnoreCase))
                {
                    name = line.Substring(5).Trim();
                    continue;
                }
                if (line.Length == 0) continue;           // пустая строка

                rows.Add(line);
            }

            return new LevelData
            {
                Name = name,
                Index = index,
                Rows = rows.ToArray()
            };
        }

        private static void EnsureDefaultFiles(string dir)
        {
            try
            {
                if (!Directory.Exists(dir))
                    Directory.CreateDirectory(dir);

                string[] existing = Directory.GetFiles(dir, "*.txt");
                if (existing.Length > 0)
                    return;

                var defaults = CreateDefaultLevelDatas();
                var utf8NoBom = new UTF8Encoding(false);

                for (int i = 0; i < defaults.Count; i++)
                {
                    string path = Path.Combine(dir, string.Format("level{0}.txt", i + 1));
                    var lines = new List<string>();
                    lines.Add("Name=" + defaults[i].Name);
                    lines.AddRange(defaults[i].Rows);
                    File.WriteAllLines(path, lines, utf8NoBom);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[LevelRepository] Не удалось создать файлы уровней: " + ex.Message);
            }
        }

        private static List<LevelData> CreateDefaultLevelDatas()
        {
            return new List<LevelData>
            {
                new LevelData
                {
                    Name = "Classic 1",
                    Index = 0,
                    Rows = new[]
                    {
                        "#############",
                        "#............#",
                        "#.##.###.##.#",
                        "#o........o.#",
                        "#.##.#.#.##.#",
                        "#....#P#....#",
                        "#.##.#.#.##.#",
                        "#o........o.#",
                        "#.##.###.##.#",
                        "#............#",
                        "#...G.G.G...#",
                        "#............#",
                        "#############"
                    }
                },
                new LevelData
                {
                    Name = "Classic 2",
                    Index = 1,
                    Rows = new[]
                    {
                        "#############",
                        "#P..........#",
                        "#.##.###.##.#",
                        "#...........#",
                        "#.##.#.#.##.#",
                        "#....#.#....#",
                        "#.##.#.#.##.#",
                        "#o..........#",
                        "#.##.###.##.#",
                        "#...........#",
                        "#G..G..G....#",
                        "#...........#",
                        "#############"
                    }
                },
                new LevelData
                {
                    Name = "Classic 3",
                    Index = 2,
                    Rows = new[]
                    {
                        "#############",
                        "#...........#",
                        "#.###.#.###.#",
                        "#o....#....o#",
                        "#.###.#.###.#",
                        "#...#...#...#",
                        "#.#.#####.#.#",
                        "#..G.GP.G...#",
                        "#.###.#.###.#",
                        "#o....#....o#",
                        "#.###.#.###.#",
                        "#...........#",
                        "#############"
                    }
                },
                new LevelData
                {
                    Name = "Classic 4",
                    Index = 3,
                    Rows = new[]
                    {
                        "#############",
                        "#.....P.....#",
                        "#.###.#.###.#",
                        "#o#.......#o#",
                        "#.#.#####.#.#",
                        "#...#...#...#",
                        "#.###.#.###.#",
                        "#...G.G.G...#",
                        "#.###.#.###.#",
                        "#...#...#...#",
                        "#.#.#####.#.#",
                        "#o#.......#o#",
                        "#############"
                    }
                },
                new LevelData
                {
                    Name = "Classic 5",
                    Index = 4,
                    Rows = new[]
                    {
                        "#############",
                        "#.....#.....#",
                        "#.###.#.###.#",
                        "#o#...#...#o#",
                        "#.#.#.###.#.#",
                        "#...#..P..#.#",
                        "#.###.#.###.#",
                        "#...G.G.G...#",
                        "#.###.#.###.#",
                        "#.#...#...#.#",
                        "#o#.#.#.#.#o#",
                        "#...........#",
                        "#############"
                    }
                }
            };
        }
    }
}