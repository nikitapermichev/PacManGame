using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Xml.Serialization;
using PacManGame.Models;

namespace PacManGame.Services
{
    /// <summary>
    /// Сервис сохранения и загрузки данных игры в XML.
    /// </summary>
    public class SaveService
    {
        private readonly string _xmlDir;

        /// <summary>
        /// Создаёт сервис сохранения в указанном базовом каталоге.
        /// </summary>
        /// <param name="baseDir">Базовый каталог (по умолчанию "saves").</param>
        public SaveService(string baseDir = "saves")
        {
            if (string.IsNullOrWhiteSpace(baseDir))
                baseDir = "saves";

            _xmlDir = Path.Combine(baseDir, "xml");

            try
            {
                Directory.CreateDirectory(_xmlDir);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[SaveService] Не удалось создать каталог: " + ex.Message);
            }
        }

        /// <summary>Сохраняет настройки в XML.</summary>
        /// <param name="settings">Настройки.</param>
        /// <param name="fileName">Имя файла без расширения.</param>
        public void SaveSettings(GameSettings settings, string fileName)
        {
            SaveXml(settings, fileName);
        }

        /// <summary>Загружает настройки из XML.</summary>
        /// <param name="fileName">Имя файла без расширения.</param>
        /// <returns>Настройки.</returns>
        public GameSettings LoadSettings(string fileName)
        {
            GameSettings result = LoadXml<GameSettings>(fileName);
            if (result == null) result = new GameSettings();

            if (result.Volume < 0) result.Volume = 0;
            if (result.Volume > 100) result.Volume = 100;
            if (result.GhostCount < 1) result.GhostCount = 1;
            if (result.GhostCount > 4) result.GhostCount = 4;
            if (result.PacmanSpeed < 0.5) result.PacmanSpeed = 0.5;
            if (result.PacmanSpeed > 2.0) result.PacmanSpeed = 2.0;
            if (result.GhostSpeed < 0.5) result.GhostSpeed = 0.5;
            if (result.GhostSpeed > 2.0) result.GhostSpeed = 2.0;

            return result;
        }

        /// <summary>Сохраняет прогресс в XML.</summary>
        /// <param name="progress">Прогресс.</param>
        /// <param name="fileName">Имя файла без расширения.</param>
        public void SaveProgress(GameProgress progress, string fileName)
        {
            SaveXml(progress, fileName);
        }

        /// <summary>
        /// Загружает прогресс из XML, нормализует список скинов
        /// (удаляет дубликаты, мигрирует classic → verity, гарантирует verity).
        /// </summary>
        /// <param name="fileName">Имя файла без расширения.</param>
        /// <returns>Прогресс.</returns>
        public GameProgress LoadProgress(string fileName)
        {
            GameProgress result = LoadXml<GameProgress>(fileName);
            if (result == null) result = new GameProgress();

            var unique = new List<string>();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            if (result.UnlockedSkins != null)
            {
                foreach (string id in result.UnlockedSkins)
                {
                    if (string.IsNullOrWhiteSpace(id)) continue;
                    string trimmed = id.Trim();

                    if (trimmed.Equals("classic", StringComparison.OrdinalIgnoreCase))
                        trimmed = "verity";

                    if (seen.Add(trimmed))
                        unique.Add(trimmed);
                }
            }

            if (!seen.Contains("verity"))
            {
                unique.Insert(0, "verity");
                seen.Add("verity");
            }

            result.UnlockedSkins = unique;

            if (string.IsNullOrEmpty(result.SelectedSkinId) ||
                result.SelectedSkinId == "classic" ||
                !result.UnlockedSkins.Contains(result.SelectedSkinId))
            {
                result.SelectedSkinId = "verity";
            }

            if (result.Lives < 0) result.Lives = 0;
            if (result.Score < 0) result.Score = 0;

            return result;
        }

        /// <summary>Сохраняет произвольный объект в XML.</summary>
        /// <typeparam name="T">Тип объекта.</typeparam>
        /// <param name="data">Объект.</param>
        /// <param name="fileName">Имя файла.</param>
        public void SaveXml<T>(T data, string fileName)
        {
            if (data == null) throw new ArgumentNullException("data");

            string safeName = InputValidator.ValidateFileName(fileName);
            string path = Path.Combine(_xmlDir, safeName + ".xml");

            try
            {
                Directory.CreateDirectory(_xmlDir);
                var serializer = new XmlSerializer(typeof(T));
                using (var stream = new FileStream(path, FileMode.Create, FileAccess.Write))
                {
                    serializer.Serialize(stream, data);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[SaveService] Ошибка сохранения XML: " + ex);
                throw new InvalidOperationException("Не удалось сохранить данные: " + ex.Message, ex);
            }
        }

        /// <summary>Загружает произвольный объект из XML.</summary>
        /// <typeparam name="T">Тип объекта.</typeparam>
        /// <param name="fileName">Имя файла.</param>
        /// <returns>Объект или новый экземпляр.</returns>
        public T LoadXml<T>(string fileName) where T : new()
        {
            string safeName = InputValidator.ValidateFileName(fileName);
            string path = Path.Combine(_xmlDir, safeName + ".xml");

            if (!File.Exists(path))
                return new T();

            try
            {
                var serializer = new XmlSerializer(typeof(T));
                using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read))
                {
                    object result = serializer.Deserialize(stream);
                    return result != null ? (T)result : new T();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[SaveService] Ошибка загрузки XML: " + ex.Message);
                return new T();
            }
        }

        /// <summary>Путь к каталогу сохранений.</summary>
        public string XmlDirectory
        {
            get { return _xmlDir; }
        }
    }
}