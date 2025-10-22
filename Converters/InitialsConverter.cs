using System;
using System.Globalization;
using System.Windows.Data;

namespace CoworkingIS.Converters
{
    /// <summary>
    /// Конвертер для получения инициалов из имени и фамилии
    /// </summary>
    public class InitialsConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values == null || values.Length < 2)
                return "?";

            var firstName = values[0]?.ToString();
            var lastName = values[1]?.ToString();

            if (string.IsNullOrWhiteSpace(firstName) && string.IsNullOrWhiteSpace(lastName))
                return "?";

            var initials = "";

            if (!string.IsNullOrWhiteSpace(firstName) && firstName.Length > 0)
                initials += firstName[0].ToString().ToUpper();

            if (!string.IsNullOrWhiteSpace(lastName) && lastName.Length > 0)
                initials += lastName[0].ToString().ToUpper();

            return string.IsNullOrEmpty(initials) ? "?" : initials;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}