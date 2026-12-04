using System.Globalization;
using DepositConnect.Controls;

namespace DepositConnect.Converters;

public sealed class ExpandIconConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is true ? Icons.ExpandLess : Icons.ExpandMore;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
