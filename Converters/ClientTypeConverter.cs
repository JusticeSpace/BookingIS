using System;
using System.Globalization;
using System.Windows.Data;

namespace CoworkingIS.Converters
{
    /// <summary>
    /// Конвертер типа клиента: Individual/Company ↔ Физическое лицо/Юридическое лицо
    /// </summary>
    public class ClientTypeConverter : IValueConverter
    {
        // БД → UI (Individual → "Физическое лицо")
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return "Физическое лицо";

            switch (value.ToString())
            {
                case "Individual":
                    return "Физическое лицо";
                case "Company":
                    return "Юридическое лицо";
                default:
                    return value.ToString();
            }
        }

        // UI → БД ("Физическое лицо" → Individual)
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return "Individual";

            switch (value.ToString())
            {
                case "Физическое лицо":
                    return "Individual";
                case "Юридическое лицо":
                    return "Company";
                default:
                    return "Individual";
            }
        }
    }
}