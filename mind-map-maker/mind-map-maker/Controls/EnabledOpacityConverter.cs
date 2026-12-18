using System.Globalization;

namespace mind_map_maker.Controls;

/// <summary>Shows an enabled command at full strength and a disabled one faded.</summary>
public sealed class EnabledOpacityConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is true ? 1d : 0.4d;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
