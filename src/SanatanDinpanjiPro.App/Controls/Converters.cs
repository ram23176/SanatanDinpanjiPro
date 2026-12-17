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

/// <summary>
/// RadioButton ↔ enum/int/string: মান ConverterParameter-এর সমান হলে true।
/// ConvertBack-এ শুধু true হলে প্যারামিটারটি লক্ষ্য-টাইপে রূপান্তর করে ফেরত দেয়।
/// </summary>
public sealed class EqualsToBoolConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is not null && parameter is not null && string.Equals(value.ToString(), parameter.ToString(), StringComparison.Ordinal);

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not true || parameter is null) return Binding.DoNothing;
        var p = parameter.ToString()!;
        var t = Nullable.GetUnderlyingType(targetType) ?? targetType;
        if (t.IsEnum) return Enum.Parse(t, p);
        if (t == typeof(int)) return int.Parse(p, CultureInfo.InvariantCulture);
        if (t == typeof(bool)) return bool.Parse(p);
        return p;
    }
}

/// <summary>মান ConverterParameter-এর সমান হলে Visible (যেমন Setup-এর ধাপ)।</summary>
public sealed class EqualsToVisibilityConverter : IValueConverter
{
    public bool Invert { get; set; }

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        (value is not null && parameter is not null && string.Equals(value.ToString(), parameter.ToString(), StringComparison.Ordinal)) ^ Invert
            ? Visibility.Visible : Visibility.Collapsed;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => throw new NotSupportedException();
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
