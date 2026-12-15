using System;
using System.Globalization;
using System.IO;

namespace PacManGame.Services
{
    /// <summary>
    /// Статический класс для проверки корректности пользовательского ввода
    /// (числа, диапазоны, имена файлов).
    /// </summary>
    public static class InputValidator
    {
        /// <summary>
        /// Проверяет, что строка содержит целое число в заданном диапазоне.
        /// </summary>
        /// <param name="input">Введённая пользователем строка.</param>
        /// <param name="min">Минимально допустимое значение.</param>
        /// <param name="max">Максимально допустимое значение.</param>
        /// <param name="fieldName">Имя поля для формирования текста ошибки.</param>
        /// <returns>Проверенное целое число.</returns>
        /// <exception cref="ArgumentException">Если строка пуста или состоит из пробелов.</exception>
        /// <exception cref="FormatException">Если строку нельзя преобразовать в целое число.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Если число выходит за границы диапазона.</exception>
        public static int ValidateIntInRange(string input, int min, int max, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(input))
                throw new ArgumentException(
                    string.Format("Поле '{0}' не может быть пустым.", fieldName));

            int value;
            if (!int.TryParse(input.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out value))
                throw new FormatException(
                    string.Format("Поле '{0}' должно быть целым числом.", fieldName));

            if (value < min || value > max)
                throw new ArgumentOutOfRangeException(
                    "input",
                    string.Format("Поле '{0}' должно быть в диапазоне [{1}; {2}].", fieldName, min, max));

            return value;
        }

        /// <summary>
        /// Проверяет, что строка содержит число с плавающей точкой в заданном диапазоне.
        /// Поддерживает как точку, так и запятую в качестве разделителя дробной части.
        /// </summary>
        /// <param name="input">Введённая пользователем строка.</param>
        /// <param name="min">Минимально допустимое значение.</param>
        /// <param name="max">Максимально допустимое значение.</param>
        /// <param name="fieldName">Имя поля для формирования текста ошибки.</param>
        /// <returns>Проверенное число с плавающей точкой.</returns>
        /// <exception cref="ArgumentException">Если строка пуста или состоит из пробелов.</exception>
        /// <exception cref="FormatException">Если строку нельзя преобразовать в число или получено NaN/бесконечность.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Если число выходит за границы диапазона.</exception>
        public static double ValidateDoubleInRange(string input, double min, double max, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(input))
                throw new ArgumentException(
                    string.Format("Поле '{0}' не может быть пустым.", fieldName));

            string normalized = input.Trim().Replace(',', '.');

            double value;
            if (!double.TryParse(
                    normalized,
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out value))
            {
                throw new FormatException(
                    string.Format("Поле '{0}' должно быть числом.", fieldName));
            }

            if (double.IsNaN(value) || double.IsInfinity(value))
                throw new FormatException(
                    string.Format("Поле '{0}' содержит некорректное число.", fieldName));

            if (value < min || value > max)
                throw new ArgumentOutOfRangeException(
                    "input",
                    string.Format("Поле '{0}' должно быть в диапазоне [{1}; {2}].", fieldName, min, max));

            return value;
        }

        /// <summary>
        /// Проверяет корректность имени файла (без расширения).
        /// </summary>
        /// <param name="fileName">Имя файла для проверки.</param>
        /// <returns>Очищенное от пробелов по краям имя файла.</returns>
        /// <exception cref="ArgumentException">Если имя пустое, содержит запрещённые символы или слишком длинное.</exception>
        public static string ValidateFileName(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                throw new ArgumentException("Имя файла не может быть пустым.");

            string trimmed = fileName.Trim();

            char[] invalidChars = Path.GetInvalidFileNameChars();
            if (trimmed.IndexOfAny(invalidChars) >= 0)
                throw new ArgumentException("Имя файла содержит недопустимые символы.");

            if (trimmed.Length > 100)
                throw new ArgumentException("Имя файла слишком длинное (максимум 100 символов).");

            return trimmed;
        }
    }
}