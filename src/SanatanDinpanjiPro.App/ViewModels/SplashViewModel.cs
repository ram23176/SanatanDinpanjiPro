using System.Reflection;
using CommunityToolkit.Mvvm.ComponentModel;
using SanatanDinpanjiPro.App.Bootstrapping;
using SanatanDinpanjiPro.App.Services;
using SanatanDinpanjiPro.Core.Localization;
using SanatanDinpanjiPro.Core.Models;

namespace SanatanDinpanjiPro.App.ViewModels;

/// <summary>Splash Screen — শুধু <see cref="StartupPipeline"/>-এর প্রকৃত অগ্রগতি দেখায়।</summary>
public sealed partial class SplashViewModel : ObservableObject, IProgress<StartupProgress>
{
    private static LocalizationService L => LocalizationService.Instance;
    private StartupProgress _last = new(StartupStage.Database, false, 0);
    private string? _dbDetail;
    private DailyPanchang? _today;

    public SplashViewModel()
    {
        Version = Assembly.GetEntryAssembly()?.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion.Split('+')[0] ?? "1.0.0";
        L.LanguageChanged += (_, _) => Refresh();
        Refresh();
    }

    public string Version { get; }

    [ObservableProperty] private string _statusText = "";
    [ObservableProperty] private double _percent;
    [ObservableProperty] private string _percentText = "";
    [ObservableProperty] private string _databaseText = "";
    [ObservableProperty] private string _engineText = "";
    [ObservableProperty] private bool _databaseReady;
    [ObservableProperty] private bool _engineReady;
    [ObservableProperty] private string _versionText = "";

    // আজকের প্রকৃত তারিখ-কার্ড (Engine প্রস্তুত হওয়ার পরেই দেখা যায়)
    [ObservableProperty] private bool _todayVisible;
    [ObservableProperty] private string _todayMonth = "";
    [ObservableProperty] private string _todayDay = "";
    [ObservableProperty] private string _todayVara = "";
    [ObservableProperty] private string _todayGregorian = "";
    [ObservableProperty] private string _todayTithi = "";

    public void Report(StartupProgress value)
    {
        _last = value;
        if (value is { Stage: StartupStage.Database, Completed: true }) _dbDetail = value.Detail;
        Refresh();
    }

    /// <summary>Engine ধাপের ফল — আজকের তারিখ-কার্ডে দেখানোর জন্য।</summary>
    public void ShowToday(DailyPanchang today)
    {
        _today = today;
        Refresh();
    }

    private void Refresh()
    {
        var bn = L.IsBengali;
        var stage = _last.Stage;
        StatusText = L[$"Splash.Stage.{stage}"];
        Percent = Math.Round(_last.Fraction * 100);
        PercentText = DisplayFormat.Number(Percent, "0", bn) + "%";
        VersionText = $"{L["Splash.Version"]} {(bn ? BengaliNumerals.ToBengali(Version) : Version)}";

        DatabaseReady = stage > StartupStage.Database || (stage == StartupStage.Database && _last.Completed);
        EngineReady = stage > StartupStage.CalendarEngine || (stage == StartupStage.CalendarEngine && _last.Completed);
        var dbState = DatabaseReady ? L["Splash.State.Ready"] : stage == StartupStage.Database ? L["Splash.State.Working"] : L["Splash.State.Waiting"];
        if (DatabaseReady && _dbDetail is not null) dbState += $" ({L["Splash.Schema"]} {(bn ? BengaliNumerals.ToBengali(_dbDetail) : _dbDetail)})";
        DatabaseText = $"{L["Splash.Db"]}: {dbState}";
        var engState = EngineReady ? L["Splash.State.Ready"] + " · " + L["Splash.EngineMethod"]
            : stage == StartupStage.CalendarEngine ? L["Splash.State.Working"] : L["Splash.State.Waiting"];
        EngineText = $"{L["Splash.Engine"]}: {engState}";

        if (_today is { } t)
        {
            var b = t.BengaliDate;
            TodayMonth = bn ? $"{PanchangNames.BengaliMonth(b.Month)} {BengaliNumerals.ToBengali(b.Year)}" : $"{PanchangNames.BengaliMonth(b.Month, false)} {b.Year}";
            TodayDay = bn ? BengaliNumerals.ToBengali(b.Day) : b.Day.ToString();
            TodayVara = PanchangNames.Vara(t.Date.DayOfWeek, bn);
            TodayGregorian = DisplayFormat.GregorianDate(t.Date, bn, withWeekday: false);
            TodayTithi = t.Tithis.Count > 0 ? PanchangNames.TithiWithPaksha(UdayaTithi(t), bn) : "";
            TodayVisible = true;
        }
    }

    private static int UdayaTithi(DailyPanchang t) => t.UdayaTithi.Index;
}
