using System.Collections.ObjectModel;
using System.Windows.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SanatanDinpanjiPro.App.Services;

namespace SanatanDinpanjiPro.App.ViewModels;

/// <summary>যে মডিউল এখনো তৈরি হয়নি — সৎভাবে তা জানায়, কোনো নকল বোতাম দেখায় না।</summary>
public sealed partial class InDevelopmentViewModel(NavItem item) : ObservableObject
{
    public NavItem Item { get; } = item;
}

public sealed record ThemeOption(AppTheme Theme, string NameKey, Brush Sidebar, Brush Body);

/// <summary>
/// থিম ও UI উপাদান পর্যবেক্ষণ: থিম ও লেখার আকার তাৎক্ষণিক বদলায় (ভাষা: নিচের Status Bar)।
/// (স্থায়ীভাবে সংরক্ষণ Phase 8/11-এ Settings Database যুক্ত হলে।)
/// </summary>
public sealed partial class GalleryViewModel : ObservableObject
{
    private readonly ThemeService _theme;

    public GalleryViewModel(ThemeService theme)
    {
        _theme = theme;
        _fontScale = theme.FontScale;
        _selectedTheme = ThemeOptions.First(o => o.Theme == theme.CurrentTheme);
    }

    public IReadOnlyList<ThemeOption> ThemeOptions { get; } =
    [
        new(AppTheme.Golden, "Theme.Golden", Swatch("#8E0B0B"), Swatch("#FFF3D9")),
        new(AppTheme.Saffron, "Theme.Saffron", Swatch("#D8661C"), Swatch("#FFEBD2")),
        new(AppTheme.Cream, "Theme.Cream", Swatch("#F3DFB4"), Swatch("#FFFDF8")),
        new(AppTheme.Maroon, "Theme.Maroon", Swatch("#5E0E30"), Swatch("#F9E7E3")),
        new(AppTheme.Dark, "Theme.Dark", Swatch("#1A0505"), Swatch("#2A1D17")),
    ];

    public ObservableCollection<string> SampleItems { get; } = ["কলকাতা, পশ্চিমবঙ্গ", "ঢাকা, বাংলাদেশ", "নবদ্বীপ, নদিয়া", "শ্রীক্ষেত্র পুরী, ওড়িশা"];

    [ObservableProperty] private ThemeOption _selectedTheme;
    [ObservableProperty] private double _fontScale;
    [ObservableProperty] private double _sampleVolume = 80;
    [ObservableProperty] private bool _sampleToggle = true;
    [ObservableProperty] private string _sampleText = string.Empty;

    partial void OnSelectedThemeChanged(ThemeOption value) => _theme.ApplyTheme(value.Theme);
    partial void OnFontScaleChanged(double value) => _theme.ApplyFontScale(value);

    [RelayCommand]
    private void ResetTheme() => SelectedTheme = ThemeOptions[0];

    [RelayCommand]
    private void ResetFontScale() => FontScale = 1.0;

    [RelayCommand]
    private void ToggleLanguage() =>
        LocalizationService.Instance.SetLanguage(LocalizationService.Instance.IsBengali ? "en" : "bn");

    private static SolidColorBrush Swatch(string hex)
    {
        var b = new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex));
        b.Freeze();
        return b;
    }
}
