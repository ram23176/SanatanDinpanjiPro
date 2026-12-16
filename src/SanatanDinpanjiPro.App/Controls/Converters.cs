using System.Globalization;
using System.Windows;
using System.Windows.Data;
using SanatanDinpanjiPro.Core.Localization;

namespace SanatanDinpanjiPro.App.Controls;

public sealed class NullToCollapsedConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is null || (value is string s && s.Length == 0) ? Visibility.Collapsed : Visibility.Visible;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => throw new NotSupportedException();
}

public sealed class BoolToVisibilityConverter : IValueConverter
{
    public bool Invert { get; set; }

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        (value is true) ^ Invert ? Visibility.Visible : Visibility.Collapsed;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is Visibility v && (v == Visibility.Visible) ^ Invert;
}

/// <summary>
/// Localization key (values[0]) → অনূদিত লেখা। values[1]-এ LocalizationService.Language বাঁধা থাকে,
/// যাতে ভাষা বদলালে Binding আবার মূল্যায়িত হয়।
/// </summary>
public sealed class LocKeyConverter : IMultiValueConverter
{
    public object Convert(object[] values, Type targetType, object? parameter, CultureInfo culture) =>
        values.Length > 0 && values[0] is string key ? Services.LocalizationService.Instance[key] : string.Empty;

    public object[] ConvertBack(object value, Type[] targetTypes, object? parameter, CultureInfo culture) => throw new NotSupportedException();
}

/// <summary>বর্তমান ভাষা বাংলা হলে অঙ্কগুলো বাংলা অঙ্কে রূপান্তর করে।</summary>
public sealed class LocalDigitsConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var s = value switch
        {
            null => string.Empty,
            IFormattable f when parameter is string fmt => f.ToString(fmt, CultureInfo.InvariantCulture),
            _ => value.ToString() ?? string.Empty,
        };
        return Services.LocalizationService.Instance.IsBengali ? BengaliNumerals.ToBengali(s) : s;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => throw new NotSupportedException();
}
