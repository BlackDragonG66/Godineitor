using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Godineitor.Converters;

public sealed class ResourceKeyToStringConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var key = value as string;
        if (string.IsNullOrWhiteSpace(key))
        {
            return string.Empty;
        }

        var resource = System.Windows.Application.Current.TryFindResource(key);
        return resource?.ToString() ?? key;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return System.Windows.Data.Binding.DoNothing;
    }
}
