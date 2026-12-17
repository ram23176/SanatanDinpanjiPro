using SanatanDinpanjiPro.Core.Models;

namespace SanatanDinpanjiPro.Core.Abstractions;

/// <summary>Database তৈরি, Migration প্রয়োগ ও অখণ্ডতা যাচাই (Splash Screen-এর প্রকৃত ধাপ)।</summary>
public interface IDatabaseInitializer
{
    Task<DatabaseInitResult> InitializeAsync(CancellationToken cancellationToken = default);
}

/// <param name="SchemaVersion">প্রয়োগ করা Migration-এর সংখ্যা।</param>
/// <param name="MigrationsApplied">এইবার চালুর সময় নতুন প্রয়োগ হওয়া Migration।</param>
/// <param name="Created">Database ফাইল এইবার প্রথম তৈরি হয়েছে কি না।</param>
public sealed record DatabaseInitResult(string DatabasePath, int SchemaVersion, int MigrationsApplied, bool Created);

/// <summary>ব্যবহারকারীর পছন্দ ও সক্রিয় অবস্থান সংরক্ষণ।</summary>
public interface ISettingsStore
{
    Task<UserPreferences> LoadPreferencesAsync(CancellationToken cancellationToken = default);

    Task SavePreferencesAsync(UserPreferences preferences, CancellationToken cancellationToken = default);

    /// <summary>সংরক্ষিত সক্রিয় অবস্থান; না থাকলে null।</summary>
    Task<PlaceInfo?> GetActiveLocationAsync(CancellationToken cancellationToken = default);

    /// <summary>অবস্থান সংরক্ষণ করে সক্রিয় করে (একই GeoNames স্থান আগে থাকলে হালনাগাদ)। Locations.Id ফেরত দেয়।</summary>
    Task<int> SaveActiveLocationAsync(PlaceInfo place, CancellationToken cancellationToken = default);
}

/// <summary>অফলাইন অবস্থান-তালিকা (দেশ → রাজ্য → জেলা → শহর)।</summary>
public interface IGazetteer
{
    bool IsLoaded { get; }

    /// <summary>তালিকার উৎস ও লাইসেন্স (ব্যবহারকারীকে দেখানোর জন্য)।</summary>
    string SourceAttribution { get; }

    Task LoadAsync(CancellationToken cancellationToken = default);

    IReadOnlyList<GazCountry> Countries { get; }

    IReadOnlyList<string> TimeZoneIds { get; }

    GazCountry? Country(string code);

    GazRegion? Region(string key);

    IReadOnlyList<GazRegion> States(string countryCode);

    IReadOnlyList<GazRegion> Districts(string admin1Key);

    /// <summary>দেশ/রাজ্য/জেলা অনুযায়ী জনপদ; জনসংখ্যা অনুযায়ী সাজানো।</summary>
    IReadOnlyList<GazPlace> Places(string countryCode, string? admin1Key = null, string? admin2Key = null);

    GazPlace? Place(long geoNameId);

    /// <summary>বাংলা বা ইংরেজি নামে খোঁজ (শুরুর মিল আগে, তারপর জনসংখ্যা)।</summary>
    IReadOnlyList<GazPlace> Search(string text, string? countryCode = null, int max = 40);

    /// <summary>প্রদত্ত স্থানাঙ্কের নিকটতম জনপদ এবং দূরত্ব (কিমি)।</summary>
    (GazPlace Place, double DistanceKm)? Nearest(double latitude, double longitude);

    /// <summary>তালিকার জনপদ থেকে সংরক্ষণযোগ্য অবস্থান তৈরি।</summary>
    PlaceInfo ToPlaceInfo(GazPlace place);
}
