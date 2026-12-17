using System.Diagnostics;
using SanatanDinpanjiPro.App.Services;
using SanatanDinpanjiPro.Core.Abstractions;
using SanatanDinpanjiPro.Core.Models;

namespace SanatanDinpanjiPro.App.Bootstrapping;

public enum StartupStage
{
    Database,
    Settings,
    CalendarEngine,
    Locations,
    Ready,
}

/// <param name="Fraction">০–১; শুধু কোনো ধাপ প্রকৃতপক্ষে শেষ হলে বাড়ে।</param>
public sealed record StartupProgress(StartupStage Stage, bool Completed, double Fraction, string? Detail = null);

public sealed record StartupResult(
    UserPreferences Preferences,
    PlaceInfo Place,
    DatabaseInitResult Database,
    DailyPanchang Today,
    bool NeedsSetup,
    TimeSpan Elapsed);

/// <summary>
/// Splash Screen-এর পেছনের প্রকৃত চালু-প্রক্রিয়া। প্রতিটি ধাপ বাস্তব কাজ করে এবং শেষ হলেই Progress বাড়ে —
/// কোনো কৃত্রিম বিলম্ব বা অনুমিত শতাংশ নেই।
///   ১. Database: ফোল্ডার, অখণ্ডতা যাচাই, Migration
///   ২. Settings: পছন্দ ও অবস্থান পড়া, থিম/ভাষা প্রয়োগ
///   ৩. Calendar Engine: নির্বাচিত অবস্থানে আজকের সম্পূর্ণ পঞ্জিকা গণনা
///   ৪. (শুধু প্রথমবার) অবস্থান-তালিকা লোড — Setup-এর জন্য
/// </summary>
public sealed class StartupPipeline(
    IDatabaseInitializer database,
    ISettingsStore settings,
    IPanchangService panchang,
    IGazetteer gazetteer,
    AppState state)
{
    // ধাপগুলোর আপেক্ষিক ওজন (সাধারণ কম্পিউটারে মাপা সময়ের অনুপাতে); মোট সবসময় ১-এ স্বাভাবিক করা হয়
    private const double WDatabase = 0.35, WSettings = 0.10, WEngine = 0.40, WLocations = 0.15;

    /// <param name="applyVisuals">Settings লোডের পর UI Thread-এ থিম/ভাষা প্রয়োগের জন্য।</param>
    /// <param name="forceSetup">ডেভেলপার/সহায়তার জন্য: Setup আবার দেখানো।</param>
    public async Task<StartupResult> RunAsync(IProgress<StartupProgress> progress, Action<UserPreferences> applyVisuals, bool forceSetup = false, CancellationToken ct = default)
    {
        var sw = Stopwatch.StartNew();
        double done = 0, total = WDatabase + WSettings + WEngine, shown = 0; // অবস্থান-তালিকার ধাপ লাগবে কিনা Settings-এর পরে জানা যাবে

        void Report(StartupStage stage, bool completed, double weight = 0, string? detail = null)
        {
            if (completed) done += weight;
            shown = Math.Max(shown, Math.Min(1, done / total)); // মোট ওজন বাড়লেও বার কখনো পিছোয় না
            progress.Report(new StartupProgress(stage, completed, stage == StartupStage.Ready ? 1 : shown, detail));
        }

        // ১. Database (Migration-এ Sync I/O থাকে, তাই Thread Pool-এ)
        Report(StartupStage.Database, false);
        var db = await Task.Run(() => database.InitializeAsync(ct), ct);
        Report(StartupStage.Database, true, WDatabase, $"v{db.SchemaVersion}");

        // ২. Settings
        Report(StartupStage.Settings, false);
        var prefs = await Task.Run(() => settings.LoadPreferencesAsync(ct), ct);
        var place = await Task.Run(() => settings.GetActiveLocationAsync(ct), ct) ?? PlaceInfo.Kolkata;
        GeoLocation geo;
        try
        {
            geo = place.ToGeoLocation();
        }
        catch (Exception ex) when (ex is ArgumentException or TimeZoneNotFoundException or InvalidTimeZoneException)
        {
            // সংরক্ষিত অবস্থান এই কম্পিউটারে অচল (যেমন Time Zone নেই) — কলকাতা দিয়ে চালু, Setup-এ আবার বেছে নেওয়া যাবে
            FileLog.Error("Stored location unusable, falling back to Kolkata", ex);
            place = PlaceInfo.Kolkata;
            geo = place.ToGeoLocation();
        }
        state.Initialize(prefs, place);
        applyVisuals(prefs);
        var needsSetup = forceSetup || !prefs.IsFirstRunCompleted;
        if (needsSetup) total += WLocations;
        Report(StartupStage.Settings, true, WSettings);

        // ৩. Calendar Engine — আজকের পঞ্জিকা (Astronomy Engine-এর প্রথম ব্যবহার, Cache গরম হয়)
        Report(StartupStage.CalendarEngine, false);
        var today = DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow, geo.TimeZone).DateTime);
        DailyPanchang daily;
        try
        {
            daily = await Task.Run(() => panchang.GetDailyPanchang(today, geo, prefs.CalculationMethod), ct);
        }
        catch (NotSupportedException ex)
        {
            // সংরক্ষিত পদ্ধতি (যেমন সূর্যসিদ্ধান্ত) এখনো বাস্তবায়িত নয় — দৃক পদ্ধতিতে ফিরে যাওয়া
            FileLog.Error($"Method {prefs.CalculationMethod} unsupported, using DrikLahiri", ex);
            prefs = prefs with { CalculationMethod = CalculationMethod.DrikLahiri };
            state.Initialize(prefs, place);
            daily = await Task.Run(() => panchang.GetDailyPanchang(today, geo, CalculationMethod.DrikLahiri), ct);
        }
        Report(StartupStage.CalendarEngine, true, WEngine);

        // ৪. অবস্থান-তালিকা (শুধু Setup লাগলে; নইলে প্রথম প্রয়োজনে Lazy লোড)
        if (needsSetup)
        {
            Report(StartupStage.Locations, false);
            await gazetteer.LoadAsync(ct);
            Report(StartupStage.Locations, true, WLocations);
        }

        Report(StartupStage.Ready, true);
        return new StartupResult(prefs, place, db, daily, needsSetup, sw.Elapsed);
    }
}
