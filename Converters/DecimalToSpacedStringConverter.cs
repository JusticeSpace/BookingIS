using System;
using System.Globalization;
using System.Windows.Data;

namespace CoworkingIS.Converters
{
    /// <summary>
    /// Конвертер для форматирования чисел с пробелами вместо запятых: 245600 → "245 600"
    /// </summary>
    public class DecimalToSpacedStringConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return "0";

            // Поддержка decimal, double, int
            decimal number = 0;

            if (value is decimal dec)
                number = dec;
            else if (value is double dbl)
                number = (decimal)dbl;
            else if (value is int i)
                number = i;
            else
                return value.ToString();

            // Форматируем с разделителями и заменяем запятую на пробел
            return number.ToString("N0", CultureInfo.InvariantCulture).Replace(",", " ");
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException("Обратное преобразование не поддерживается");
        }
    }
}