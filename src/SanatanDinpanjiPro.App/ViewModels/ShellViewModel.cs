using System.Globalization;
using System.Windows.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using SanatanDinpanjiPro.App.Services;
using SanatanDinpanjiPro.Core.Abstractions;
using SanatanDinpanjiPro.Core.Localization;
using SanatanDinpanjiPro.Core.Models;

namespace SanatanDinpanjiPro.App.ViewModels;

public sealed partial class ShellViewModel : ObservableObject
{
    private readonly IPanchangService _panchang;
    private readonly ThemeService _theme;
    private readonly DispatcherTimer _clock;
    private readonly Dictionary<string, object> _pages = new();
    private DateOnly _statusDate;

    public ShellViewModel(IPanchangService panchang, ThemeService theme)
    {
        _panchang = panchang;
        _theme = theme;
        Location = GeoLocation.Kolkata; // Phase 4-এ First Run Setup থেকে আসবে

        _clock = new DispatcherTimer(TimeSpan.FromSeconds(1), DispatcherPriority.Background, (_, _) => Tick(), Dispatcher.CurrentDispatcher);
        LocalizationService.Instance.LanguageChanged += (_, _) => { _statusDate = default; Tick(); };
        Tick();
        _clock.Start();

        SelectedNav = NavItems[0];
    }

    public GeoLocation Location { get; }

    public IReadOnlyList<NavItem> NavItems { get; } =
    [
        new("dashboard", "Nav.Dashboard", "Icon.Home", 5),
        new("calendar", "Nav.Calendar", "Icon.Calendar", 5),
        new("daily", "Nav.DailyPanchang", "Icon.Book", 6),
        new("festivals", "Nav.Festivals", "Icon.Kalash", 6),
        new("vrats", "Nav.Vrats", "Icon.Lotus", 6),
        new("muhurta", "Nav.Muhurta", "Icon.Hourglass", 7),
        new("converter", "Nav.DateConverter", "Icon.Sparkles", 7),
        new("reminders", "Nav.Reminders", "Icon.Bell", 9),
        new("diary", "Nav.Diary", "Icon.Diary", 8),
        new("widgets", "Nav.Widgets", "Icon.Desktop", 10),
        new("print", "Nav.Print", "Icon.Print", 12),
        new("backup", "Nav.Backup", "Icon.Restore", 11),
        new("settings", "Nav.Settings", "Icon.Settings", 11),
        new("about", "Nav.About", "Icon.Info", 12),
    ];

    [ObservableProperty] private NavItem? _selectedNav;
    [ObservableProperty] private object? _currentPage;
    [ObservableProperty] private string _clockText = string.Empty;
    [ObservableProperty] private string _todayText = string.Empty;
    [ObservableProperty] private string _bengaliDateText = string.Empty;
    [ObservableProperty] private string _tithiText = string.Empty;
    [ObservableProperty] private string _methodText = string.Empty;

    public string LocationText => LocalizationService.Instance.IsBengali ? Location.NameBn : Location.NameEn;

    /// <summary>Status Bar-এর ভাষা নির্বাচন: 0 = বাংলা, 1 = English।</summary>
    public int LanguageIndex
    {
        get => LocalizationService.Instance.IsBengali ? 0 : 1;
        set
        {
            if (value == LanguageIndex) return;
            LocalizationService.Instance.SetLanguage(value == 1 ? "en" : "bn");
            OnPropertyChanged();
        }
    }

    /// <summary>Quick Action টাইল ইত্যাদি থেকে মেনু-key দিয়ে পাতা খোলা।</summary>
    [CommunityToolkit.Mvvm.Input.RelayCommand]
    private void Navigate(string key) => SelectedNav = NavItems.FirstOrDefault(n => n.Key == key) ?? SelectedNav;

    partial void OnSelectedNavChanged(NavItem? value)
    {
        if (value is null) return;
        if (!_pages.TryGetValue(value.Key, out var page))
        {
            page = value.Key switch
            {
                // সেটিংস পাতা Phase 11-এ; ততদিন থিম/লেখার আকার/ভাষার কার্যকর পূর্বরূপ
                "settings" => new GalleryViewModel(_theme),
                _ => new InDevelopmentViewModel(value),
            };
            _pages[value.Key] = page;
        }
        CurrentPage = page;
    }

    private void Tick()
    {
        var now = DateTime.Now;
        var bn = LocalizationService.Instance.IsBengali;
        var time = now.ToString("hh:mm:ss tt", CultureInfo.InvariantCulture);
        if (bn) time = BengaliNumerals.ToBengali(time.Replace("AM", "পূর্বাহ্ণ").Replace("PM", "অপরাহ্ণ"));
        ClockText = time;

        var today = DateOnly.FromDateTime(now);
        if (today == _statusDate) return;
        _statusDate = today;
        UpdateStatus(today, bn);
    }

    private void UpdateStatus(DateOnly today, bool bn)
    {
        var p = _panchang.GetDailyPanchang(today, Location);
        var vara = PanchangNames.Vara(today.DayOfWeek, bn);
        TodayText = bn
            ? $"{vara}, {BengaliNumerals.ToBengali(today.Day)} {PanchangNames.GregorianMonth(today.Month)} {BengaliNumerals.ToBengali(today.Year)}"
            : $"{vara}, {today.Day} {PanchangNames.GregorianMonth(today.Month, false)} {today.Year}";
        var b = p.BengaliDate;
        BengaliDateText = bn
            ? $"{BengaliNumerals.ToBengali(b.Day)} {PanchangNames.BengaliMonth(b.Month)} {BengaliNumerals.ToBengali(b.Year)}"
            : $"{b.Day} {PanchangNames.BengaliMonth(b.Month, false)} {b.Year}";
        TithiText = PanchangNames.TithiWithPaksha(p.UdayaTithi.Index, bn);
        MethodText = bn ? "দৃকসিদ্ধান্ত (লাহিড়ী)" : "Drik (Lahiri)";
        OnPropertyChanged(nameof(LocationText));
    }
}
