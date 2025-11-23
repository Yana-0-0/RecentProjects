using Avalonia.Data.Converters;
using System;
using System.Globalization;

namespace RecentProjectControl.Converters
{
    /// <summary>
    /// Конвертер для обрезки имени файла с троеточием в середине
    /// </summary>
    public class FileNameTrimConverter : IValueConverter
    {
        /// <summary>
        /// Максимальная длина результата
        /// </summary>
        public int MaxLength { get; set; }

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is not string fileName || string.IsNullOrEmpty(fileName))
                return string.Empty;

            // Определяем максимальную длину из свойства или параметра
            int maxLen = GetMaxLength(parameter);
            
            // Разделяем имя файла и расширение
            int dotIndex = fileName.LastIndexOf('.');
            string namePart = dotIndex > 0 ? fileName.Substring(0, dotIndex) : fileName;
            string extensionPart = dotIndex > 0 ? fileName.Substring(dotIndex + 1) : "";

            // Обрезаем основную часть имени с троеточием в середине
            int allowedLength = maxLen - 3 - extensionPart.Length;
            if (allowedLength > 0 && namePart.Length > allowedLength)
                namePart = namePart.Substring(0, allowedLength) + "...";

            return string.IsNullOrEmpty(extensionPart) ? namePart : $"{namePart}.{extensionPart}";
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