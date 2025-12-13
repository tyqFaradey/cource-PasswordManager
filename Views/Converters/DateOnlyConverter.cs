using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Views.Converters;

public class DateOnlyConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is DateOnly date)
        {
            return date.ToDateTime(TimeOnly.MinValue);
        }
        
        return DependencyProperty.UnsetValue;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is DateTime date)
        {
            return DateOnly.FromDateTime(date);
        }
        
        return DependencyProperty.UnsetValue;
    }
}