using System.Globalization;
using DepositConnect.Controls;

namespace DepositConnect.Converters;

public sealed class RadioIconConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is true ? Icons.RadioChecked : Icons.RadioUnchecked;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
