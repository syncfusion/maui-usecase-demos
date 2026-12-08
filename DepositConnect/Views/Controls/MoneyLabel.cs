using System.Globalization;

namespace DepositConnect.Views.Controls;

/// <summary>Shows a monetary amount, or the masked form when balances are hidden (R8.3).</summary>
public class MoneyLabel : Label
{
    private static readonly CultureInfo Us = CultureInfo.GetCultureInfo("en-US");

    public static readonly BindableProperty AmountProperty =
        BindableProperty.Create(nameof(Amount), typeof(decimal), typeof(MoneyLabel), 0m,
            propertyChanged: (bindable, _, _) => ((MoneyLabel)bindable).UpdateText());

    public static readonly BindableProperty IsMaskedProperty =
        BindableProperty.Create(nameof(IsMasked), typeof(bool), typeof(MoneyLabel), false,
            propertyChanged: (bindable, _, _) => ((MoneyLabel)bindable).UpdateText());

    public decimal Amount
    {
        get => (decimal)GetValue(AmountProperty);
        set => SetValue(AmountProperty, value);
    }

    public bool IsMasked
    {
        get => (bool)GetValue(IsMaskedProperty);
        set => SetValue(IsMaskedProperty, value);
    }

    private void UpdateText() => Text = IsMasked ? "$••••••" : Amount.ToString("$#,##0.00", Us);
}
