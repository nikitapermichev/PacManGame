using PacManGame.Models;
using System;
using System.Diagnostics;
using System.Drawing.Printing;
using System.IO;
using System.Xml.Serialization;

namespace PacManGame.Services
{
    /// <summary>
    /// Сервис сохранения и загрузки данных игры (настроек и прогресса) в формате XML.
    /// Использует встроенный механизм System.Xml.Serialization (.NET Framework).
    /// </summary>
    public class SaveService
    {
        private readonly string _xmlDir;

        /// <summary>
        /// Создаёт сервис сохранения в указанном базовом каталоге.
        /// </summary>
        /// <param name="baseDir">Базовый каталог для файлов сохранения. По умолчанию "saves".</param>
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
                Debug.WriteLine("[SaveService] Не удалось создать каталог сохранений: " + ex.Message);
            }
        }

        /// <summary>
        /// Сохраняет настройки игры в XML-файл.
        /// </summary>
        /// <param name="settings">Объект настроек для сохранения.</param>
        /// <param name="fileName">Имя файла без расширения.</param>
        /// <exception cref="ArgumentNullException">Если <paramref name="settings"/> равен null.</exception>
        /// <exception cref="InvalidOperationException">При ошибке записи файла.</exception>
        public void SaveSettings(GameSettings settings, string fileName)
        {
            SaveXml(settings, fileName);
        }

        /// <summary>
        /// Загружает настройки игры из XML-файла.
        /// Если файл отсутствует или повреждён, возвращает настройки по умолчанию.
        /// </summary>
        /// <param name="fileName">Имя файла без расширения.</param>
        /// <returns>Загруженные настройки игры.</returns>
        public GameSettings LoadSettings(string fileName)
        {
            return LoadXml<GameSettings>(fileName);
        }

        /// <summary>
        /// Сохраняет прогресс игры в XML-файл.
        /// </summary>
        /// <param name="progress">Объект прогресса для сохранения.</param>
        /// <param name="fileName">Имя файла без расширения.</param>
        /// <exception cref="ArgumentNullException">Если <paramref name="progress"/> равен null.</exception>
        /// <exception cref="InvalidOperationException">При ошибке записи файла.</exception>
        public void SaveProgress(GameProgress progress, string fileName)
        {
            SaveXml(progress, fileName);
        }

        /// <summary>
        /// Загружает прогресс игры из XML-файла.
        /// Если файл отсутствует или повреждён, возвращает прогресс по умолчанию.
        /// </summary>
        /// <param name="fileName">Имя файла без расширения.</param>
        /// <returns>Загруженный прогресс игры.</returns>
        public GameProgress LoadProgress(string fileName)
        {
            return LoadXml<GameProgress>(fileName);
        }

        /// <summary>
        /// Сохраняет произвольный объект в XML-файл.
        /// </summary>
        /// <typeparam name="T">Тип сохраняемого объекта.</typeparam>
        /// <param name="data">Объект для сохранения.</param>
        /// <param name="fileName">Имя файла без расширения.</param>
        /// <exception cref="ArgumentNullException">Если <paramref name="data"/> равен null.</exception>
        /// <exception cref="InvalidOperationException">При ошибке сериализации или записи.</exception>
        public void SaveXml<T>(T data, string fileName)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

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
                throw new InvalidOperationException("Не удалось сохранить данные в файл: " + ex.Message, ex);
            }
        }

        /// <summary>
        /// Загружает произвольный объект из XML-файла.
        /// Если файл не существует или повреждён, возвращает новый экземпляр типа T.
        /// </summary>
        /// <typeparam name="T">Тип загружаемого объекта.</typeparam>
        /// <param name="fileName">Имя файла без расширения.</param>
        /// <returns>Загруженный объект или новый экземпляр по умолчанию.</returns>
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

        /// <summary>
        /// Возвращает полный путь к каталогу XML-сохранений.
        /// </summary>
        public string XmlDirectory
        {
            get { return _xmlDir; }
        }
    }
}