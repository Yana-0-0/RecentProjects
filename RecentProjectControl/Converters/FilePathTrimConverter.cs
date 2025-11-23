using Avalonia.Data.Converters;
using System;
using System.Globalization;

namespace RecentProjectControl.Converters
{
    /// <summary>
    /// Конвертер для обрезки пути к файлу с троеточием в конце
    /// </summary>
    public class FilePathTrimConverter : IValueConverter
    {
        /// <summary>
        /// Максимальная длина результата
        /// </summary>
        public int MaxLength { get; set; }

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is not string filePath || string.IsNullOrEmpty(filePath))
                return string.Empty;

            int maxLen = GetMaxLength(parameter);

            // Обрезаем путь с троеточием в конце если превышена длина
            if (filePath.Length <= maxLen)
                return filePath;

            return filePath.Substring(0, maxLen - 3) + "...";
        }

        /// <summary>
        /// Получает максимальную длину из свойства конвертера или параметра
        /// </summary>
        private int GetMaxLength(object parameter)
        {
            int maxLen = MaxLength;
            if (parameter is int paramLen)
                maxLen = paramLen;
            else if (parameter is string paramStr && int.TryParse(paramStr, out int parsedLen))
                maxLen = parsedLen;
            return maxLen;
        }

        /// <summary>
        /// Обратное преобразование не поддерживается
        /// </summary>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }
}