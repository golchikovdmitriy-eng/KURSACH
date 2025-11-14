using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace KURSACH_APTEKA
{
    public class EmptyToVisibilityConverter : IValueConverter
    {
        public static readonly EmptyToVisibilityConverter Instance = new EmptyToVisibilityConverter();

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string str)
            {
                bool isEmpty = string.IsNullOrWhiteSpace(str);
                if (parameter?.ToString() == "Inverse")
                {
                    return isEmpty ? Visibility.Visible : Visibility.Collapsed;
                }
                return isEmpty ? Visibility.Collapsed : Visibility.Visible;
            }
            return Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}


