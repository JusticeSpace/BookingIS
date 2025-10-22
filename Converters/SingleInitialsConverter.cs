using System;
using System.Globalization;
using System.Windows.Data;

namespace CoworkingIS.Converters
{
    /// <summary>
    /// Конвертер для получения инициалов из одной строки (ФИО)
    /// </summary>
    public class SingleInitialsConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null)
                return "?";

            var fullName = value.ToString().Trim();

            if (string.IsNullOrWhiteSpace(fullName))
                return "?";

            var parts = fullName.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length == 0)
                return "?";

            // Если одно слово - берём первые 2 буквы
            if (parts.Length == 1)
                return parts[0].Substring(0, Math.Min(2, parts[0].Length)).ToUpper();

            // Берём первые буквы первых двух слов (Фамилия Имя -> ФИ)
            var initials = "";

            if (parts.Length > 0 && parts[0].Length > 0)
                initials += parts[0][0].ToString().ToUpper();

            if (parts.Length > 1 && parts[1].Length > 0)
                initials += parts[1][0].ToString().ToUpper();

            return string.IsNullOrEmpty(initials) ? "?" : initials;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}