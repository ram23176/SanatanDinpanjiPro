using System.Windows;

namespace SanatanDinpanjiPro.App.Services;

public enum AppTheme
{
    Golden = 0,
    Saffron = 1,
    Cream = 2,
    Maroon = 3,
    Dark = 4,
}

/// <summary>
/// রানটাইমে থিম ও লেখার আকার (UI Scaling) পরিবর্তন।
/// App.xaml-এর MergedDictionaries[0] সবসময় সক্রিয় Palette; বাকি সব Style DynamicResource ব্যবহার করে।
/// </summary>
public sealed class ThemeService
{
    private static readonly (string Key, double Base)[] FontSizes =
    [
        ("FontSize.Caption", 12), ("FontSize.Body", 14), ("FontSize.Subtitle", 16),
        ("FontSize.Title", 20), ("FontSize.Headline", 26), ("FontSize.Display", 40),
    ];

    public AppTheme CurrentTheme { get; private set; } = AppTheme.Golden;
    public double FontScale { get; private set; } = 1.0;

    public event EventHandler? ThemeChanged;

    public void ApplyTheme(AppTheme theme)
    {
        var app = Application.Current ?? throw new InvalidOperationException("No WPF application.");
        var dict = new ResourceDictionary
        {
            Source = new Uri($"pack://application:,,,/SanatanDinpanjiPro;component/Themes/Palette.{theme}.xaml", UriKind.Absolute),
        };
        var merged = app.Resources.MergedDictionaries;
        // App.xaml-এ Source আপেক্ষিক ("Themes/Palette.Golden.xaml"), এখানে pack URI — তাই দুই রূপই মেলাতে হবে।
        // পরে যুক্ত Dictionary জয়ী হয়, তাই পুরোনো Palette অবশ্যই সরাতে হবে, শুধু সামনে বসালে চলবে না।
        static bool IsPalette(ResourceDictionary d) =>
            d.Source?.OriginalString.Contains("Themes/Palette.", StringComparison.OrdinalIgnoreCase) == true;
        for (int i = merged.Count - 1; i >= 0; i--)
            if (IsPalette(merged[i])) merged.RemoveAt(i);
        merged.Insert(0, dict);
        CurrentTheme = theme;
        ThemeChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <param name="scale">০.৮৫ (ছোট) থেকে ১.৪ (খুব বড়)।</param>
    public void ApplyFontScale(double scale)
    {
        scale = Math.Clamp(scale, 0.85, 1.4);
        var res = Application.Current.Resources;
        foreach (var (key, b) in FontSizes) res[key] = Math.Round(b * scale, 1);
        FontScale = scale;
    }
}
