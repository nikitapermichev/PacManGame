using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using PacManGame.Models;

namespace PacManGame.Services
{
    /// <summary>
    /// Репозиторий уровней: 5 карт 21×21 из папки Levels.
    /// </summary>
    public class LevelRepository
    {
        private const string CurrentVersion = "Version=3";

        private readonly string _levelsDir;
        private readonly List<LevelData> _levelDatas;
        private readonly List<Level> _levels;
        private readonly List<string> _loadErrors;

        /// <summary>Готовые уровни.</summary>
        public IReadOnlyList<Level> Levels { get { return _levels; } }

        /// <summary>Ошибки загрузки.</summary>
        public IReadOnlyList<string> LoadErrors { get { return _loadErrors; } }

        /// <summary>Папка с txt-уровнями.</summary>
        public string LevelsDirectory { get { return _levelsDir; } }

        /// <summary>Создаёт репозиторий и загружает уровни.</summary>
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
                var defaults = CreateDefaultLevelDatas();
                foreach (LevelData d in defaults)
                {
                    try
                    {
                        Level lvl = new Level(d);
                        _levelDatas.Add(d);
                        _levels.Add(lvl);
                    }
                    catch (Exception ex) { _loadErrors.Add("Встроенный уровень: " + ex.Message); }
                }
            }
        }

        /// <summary>Описания всех уровней.</summary>
        /// <returns>Список описаний.</returns>
        public List<LevelData> ExportLevels() { return _levelDatas; }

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
                    Level level = new Level(data);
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
                if (line.StartsWith(";")) continue;
                if (line.StartsWith("Version=", StringComparison.OrdinalIgnoreCase)) continue;
                if (line.StartsWith("Name=", StringComparison.OrdinalIgnoreCase))
                {
                    name = line.Substring(5).Trim();
                    continue;
                }
                if (line.Length == 0) continue;
                rows.Add(line);
            }

            return new LevelData { Name = name, Index = index, Rows = rows.ToArray() };
        }

        private static void EnsureDefaultFiles(string dir)
        {
            try
            {
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);

                var defaults = CreateDefaultLevelDatas();
                var utf8NoBom = new UTF8Encoding(false);

                for (int i = 0; i < defaults.Count; i++)
                {
                    string path = Path.Combine(dir, string.Format("level{0}.txt", i + 1));
                    bool needWrite = !File.Exists(path);

                    if (!needWrite)
                    {
                        try
                        {
                            string firstLine = File.ReadLines(path).FirstOrDefault();
                            if (firstLine == null || !firstLine.StartsWith(CurrentVersion, StringComparison.OrdinalIgnoreCase))
                                needWrite = true;
                        }
                        catch { needWrite = true; }
                    }

                    if (!needWrite) continue;

                    var lines = new List<string>();
                    lines.Add(CurrentVersion);
                    lines.Add("Name=" + defaults[i].Name);
                    lines.AddRange(defaults[i].Rows);
                    File.WriteAllLines(path, lines, utf8NoBom);
                }
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("[LevelRepository] " + ex.Message); }
        }

        private static List<LevelData> CreateDefaultLevelDatas()
        {
            return new List<LevelData>
            {
                new LevelData { Name = "Classic Big 1", Index = 0, Rows = Map1() },
                new LevelData { Name = "Classic Big 2", Index = 1, Rows = Map2() },
                new LevelData { Name = "Classic Big 3", Index = 2, Rows = Map3() },
                new LevelData { Name = "Classic Big 4", Index = 3, Rows = Map4() },
                new LevelData { Name = "Classic Big 5", Index = 4, Rows = Map5() }
            };
        }

        private static string[] Map1()
        {
            return new[]
            {
                "#####################",
                "#.........#.........#",
                "#.###.###.#.###.###.#",
                "#o###.###.#.###.###o#",
                "#...................#",
                "#.###.#.#####.#.###.#",
                "#.....#...#...#.....#",
                "###.###.#.#.#.###.###",
                "#...#.....#.....#...#",
                "#.#.#####.#.#####.#.#",
                "#.#.....#...#.....#.#",
                "#.#####.#.#.#.#####.#",
                "#.......#...#.......#",
                "###.#####.#.#####.###",
                "#.....#...#...#.....#",
                "#.###.#.#####.#.###.#",
                "#o.................o#",
                "#.###.###.#.###.###.#",
                "#.........#.........#",
                "#G...G....P....G...G#",
                "#####################"
            };
        }

        private static string[] Map2()
        {
            return new[]
            {
                "#####################",
                "#o.......#.#.......o#",
                "#.###.##.#.#.##.###.#",
                "#.#...#.......#...#.#",
                "#.#.#.#.#####.#.#.#.#",
                "#...#.#...#...#.#...#",
                "###.#.###.#.###.#.###",
                "#...#.....#.....#...#",
                "#.###.###.#.###.###.#",
                "#.....#..P....#.....#",
                "#.###.#.#####.#.###.#",
                "#...#...#...#...#...#",
                "###.#.#.#.#.#.#.#.###",
                "#.....#...#...#.....#",
                "#.#####.#.#.#.#####.#",
                "#.......#...#.......#",
                "#o.###.###.###.###.o#",
                "#.........#.........#",
                "###.#####.#.#####.###",
                "#G...G....#....G...G#",
                "#####################"
            };
        }

        private static string[] Map3()
        {
            return new[]
            {
                "#####################",
                "#.........#.........#",
                "#.#####.#.#.#.#####.#",
                "#.#...#.#...#.#...#.#",
                "#.#.#.#.#####.#.#.#.#",
                "#...#...#...#...#...#",
                "###.###.#.#.#.###.###",
                "#o......#...#......o#",
                "#.#####.#.#.#.#####.#",
                "#.#...........#...#.#",
                "#.#.#####.#.#.#.#.#.#",
                "#...#...#.#.#...#...#",
                "###.#.#.#.#.#.###.###",
                "#.....#...#...#.....#",
                "#.#####.#####.#####.#",
                "#.....#.......#.....#",
                "#.###.#.#####.#.###.#",
                "#o....G.G.G.G.G....o#",
                "#........P..........#",
                "#.###.#####.#####.###",
                "#####################"
            };
        }

        private static string[] Map4()
        {
            return new[]
            {
                "#####################",
                "#o.................o#",
                "#.###.#####.#####.###",
                "#...#.....#.....#...#",
                "###.#.###.#.###.#.###",
                "#.....#...#...#.....#",
                "#.#####.#.#.#.#####.#",
                "#.#...#.#...#.#...#.#",
                "#.#.#.#.#####.#.#.#.#",
                "#...#...#...#...#...#",
                "###.###.#.#.#.###.###",
                "#......#..P..#......#",
                "#.####.#.#.#.#.####.#",
                "#....#...#...#....#.#",
                "#.##.#.#####.#.##.#.#",
                "#....#.......#....#.#",
                "#.###########.#######",
                "#....G.G........G.G.#",
                "###.#####.#####.#####",
                "#.........#.........#",
                "#####################"
            };
        }

        private static string[] Map5()
        {
            return new[]
            {
                "#####################",
                "#.....#.......#.....#",
                "#.###.#.#####.#.###.#",
                "#.#...#...#...#...#.#",
                "#.#.#####.#.#####.#.#",
                "#...#.....#.....#...#",
                "###.#.###.#.###.#.###",
                "#o....#.......#....o#",
                "#.###.#.#####.#.###.#",
                "#.....#...#...#.....#",
                "#.#####.#.#.#.#####.#",
                "#.......#...#.......#",
                "###.###.#.#.#.###.###",
                "#...#...#...#...#...#",
                "#.#.#.#####.#####.#.#",
                "#.#...#.......#...#.#",
                "#.#####.#####.#####.#",
                "#....G....P....G....#",
                "###.#####.#.#####.###",
                "#.........#.........#",
                "#####################"
            };
        }
    }
}