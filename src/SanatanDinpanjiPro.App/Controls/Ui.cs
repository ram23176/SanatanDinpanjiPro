using System.Windows;
using System.Windows.Media;

namespace SanatanDinpanjiPro.App.Controls;

/// <summary>
/// Style-গুলোতে ব্যবহৃত Attached Property — আলাদা Control Class ছাড়াই আইকন, উপশিরোনাম ইত্যাদি দেওয়া যায়।
/// উদাহরণ: &lt;Button Style="{StaticResource ActionTile}" ui:Ui.Icon="{StaticResource Icon.Book}" ui:Ui.Subtitle="তিথি · নক্ষত্র" /&gt;
/// </summary>
public static class Ui
{
    public static readonly DependencyProperty IconProperty = DependencyProperty.RegisterAttached(
        "Icon", typeof(Geometry), typeof(Ui), new PropertyMetadata(null));

    public static Geometry? GetIcon(DependencyObject o) => (Geometry?)o.GetValue(IconProperty);
    public static void SetIcon(DependencyObject o, Geometry? v) => o.SetValue(IconProperty, v);

    public static readonly DependencyProperty IconBrushProperty = DependencyProperty.RegisterAttached(
        "IconBrush", typeof(Brush), typeof(Ui), new PropertyMetadata(null));

    public static Brush? GetIconBrush(DependencyObject o) => (Brush?)o.GetValue(IconBrushProperty);
    public static void SetIconBrush(DependencyObject o, Brush? v) => o.SetValue(IconBrushProperty, v);

    public static readonly DependencyProperty SubtitleProperty = DependencyProperty.RegisterAttached(
        "Subtitle", typeof(string), typeof(Ui), new PropertyMetadata(null));

    public static string? GetSubtitle(DependencyObject o) => (string?)o.GetValue(SubtitleProperty);
    public static void SetSubtitle(DependencyObject o, string? v) => o.SetValue(SubtitleProperty, v);

    /// <summary>Card-এর শিরোনামের ডান দিকে অতিরিক্ত কন্টেন্ট (যেমন "সব দেখুন →")।</summary>
    public static readonly DependencyProperty HeaderExtraProperty = DependencyProperty.RegisterAttached(
        "HeaderExtra", typeof(object), typeof(Ui), new PropertyMetadata(null));

    public static object? GetHeaderExtra(DependencyObject o) => o.GetValue(HeaderExtraProperty);
    public static void SetHeaderExtra(DependencyObject o, object? v) => o.SetValue(HeaderExtraProperty, v);

    public static readonly DependencyProperty CornerRadiusProperty = DependencyProperty.RegisterAttached(
        "CornerRadius", typeof(CornerRadius), typeof(Ui), new PropertyMetadata(new CornerRadius(8)));

    public static CornerRadius GetCornerRadius(DependencyObject o) => (CornerRadius)o.GetValue(CornerRadiusProperty);
    public static void SetCornerRadius(DependencyObject o, CornerRadius v) => o.SetValue(CornerRadiusProperty, v);

    /// <summary>TextBox-এ খালি অবস্থায় দেখানো ইঙ্গিত-লেখা।</summary>
    public static readonly DependencyProperty PlaceholderProperty = DependencyProperty.RegisterAttached(
        "Placeholder", typeof(string), typeof(Ui), new PropertyMetadata(null));

    public static string? GetPlaceholder(DependencyObject o) => (string?)o.GetValue(PlaceholderProperty);
    public static void SetPlaceholder(DependencyObject o, string? v) => o.SetValue(PlaceholderProperty, v);
}
