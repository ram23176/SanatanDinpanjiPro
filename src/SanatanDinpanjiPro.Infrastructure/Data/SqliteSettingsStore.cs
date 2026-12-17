using System.Globalization;
using Microsoft.EntityFrameworkCore;
using SanatanDinpanjiPro.Core.Abstractions;
using SanatanDinpanjiPro.Core.Models;

namespace SanatanDinpanjiPro.Infrastructure.Data;

/// <summary>
/// UserPreferences ↔ AppSettings (Key/Value)। অজানা বা অবৈধ মান পেলে ডিফল্ট ব্যবহার হয় —
/// হাতে সম্পাদিত বা পুরোনো সংস্করণের Database-এও অ্যাপ চালু হতে পারে।
/// </summary>
public sealed class SqliteSettingsStore(IDbContextFactory<AppDbContext> factory) : ISettingsStore
{
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    internal static class Keys
    {
        public const string Language = "Language";
        public const string Theme = "Theme";
        public const string FontScale = "FontScale";
        public const string TimeFormat = "TimeFormat";
        public const string CalculationMethod = "CalculationMethod";
        public const string DefaultCalendar = "DefaultCalendar";
        public const string StartWithWindows = "StartWithWindows";
        public const string KeepRunningInTray = "KeepRunningInTray";
        public const string DesktopWidgetEnabled = "DesktopWidgetEnabled";
        public const string AlarmNotificationsEnabled = "AlarmNotificationsEnabled";
        public const string FirstRunCompletedAt = "FirstRunCompletedAt";
        public const string ActiveLocationId = "ActiveLocationId";
    }

    private static readonly string[] Themes = ["Golden", "Saffron", "Cream", "Maroon", "Dark"];

    public async Task<UserPreferences> LoadPreferencesAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        var map = await db.AppSettings.AsNoTracking().ToDictionaryAsync(s => s.Key, s => s.Value, cancellationToken);
        var d = new UserPreferences();

        string? Get(string key) => map.TryGetValue(key, out var v) ? v : null;
        bool Bool(string key, bool fallback) => bool.TryParse(Get(key), out var b) ? b : fallback;
        T EnumOf<T>(string key, T fallback) where T : struct, Enum =>
            Enum.TryParse<T>(Get(key), out var e) && Enum.IsDefined(e) ? e : fallback;

        var lang = Get(Keys.Language);
        var theme = Get(Keys.Theme);
        var scale = double.TryParse(Get(Keys.FontScale), NumberStyles.Float, Inv, out var s) && s is >= 0.85 and <= 1.4 ? s : d.FontScale;
        DateTimeOffset? firstRun = DateTimeOffset.TryParse(Get(Keys.FirstRunCompletedAt), Inv, DateTimeStyles.RoundtripKind, out var f) ? f : null;

        return d with
        {
            Language = lang is UserPreferences.LanguageBengali or UserPreferences.LanguageEnglish ? lang : d.Language,
            Theme = theme is not null && Themes.Contains(theme) ? theme : d.Theme,
            FontScale = scale,
            TimeFormat = EnumOf(Keys.TimeFormat, d.TimeFormat),
            CalculationMethod = EnumOf(Keys.CalculationMethod, d.CalculationMethod),
            DefaultCalendar = EnumOf(Keys.DefaultCalendar, d.DefaultCalendar),
            StartWithWindows = Bool(Keys.StartWithWindows, d.StartWithWindows),
            KeepRunningInTray = Bool(Keys.KeepRunningInTray, d.KeepRunningInTray),
            DesktopWidgetEnabled = Bool(Keys.DesktopWidgetEnabled, d.DesktopWidgetEnabled),
            AlarmNotificationsEnabled = Bool(Keys.AlarmNotificationsEnabled, d.AlarmNotificationsEnabled),
            FirstRunCompletedAt = firstRun,
        };
    }

    public async Task SavePreferencesAsync(UserPreferences p, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(p);
        if (p.Language is not (UserPreferences.LanguageBengali or UserPreferences.LanguageEnglish))
            throw new ArgumentException($"Unsupported language '{p.Language}'.", nameof(p));
        if (!Themes.Contains(p.Theme)) throw new ArgumentException($"Unknown theme '{p.Theme}'.", nameof(p));
        if (p.FontScale is < 0.85 or > 1.4) throw new ArgumentOutOfRangeException(nameof(p), "FontScale must be 0.85–1.4.");

        var values = new Dictionary<string, string?>
        {
            [Keys.Language] = p.Language,
            [Keys.Theme] = p.Theme,
            [Keys.FontScale] = p.FontScale.ToString("0.###", Inv),
            [Keys.TimeFormat] = p.TimeFormat.ToString(),
            [Keys.CalculationMethod] = p.CalculationMethod.ToString(),
            [Keys.DefaultCalendar] = p.DefaultCalendar.ToString(),
            [Keys.StartWithWindows] = p.StartWithWindows.ToString(),
            [Keys.KeepRunningInTray] = p.KeepRunningInTray.ToString(),
            [Keys.DesktopWidgetEnabled] = p.DesktopWidgetEnabled.ToString(),
            [Keys.AlarmNotificationsEnabled] = p.AlarmNotificationsEnabled.ToString(),
            [Keys.FirstRunCompletedAt] = p.FirstRunCompletedAt?.ToString("O", Inv),
        };

        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        await using var tx = await db.Database.BeginTransactionAsync(cancellationToken);
        var keys = values.Keys.ToArray();
        var existing = await db.AppSettings.Where(s => keys.Contains(s.Key)).ToDictionaryAsync(s => s.Key, cancellationToken);
        var now = DateTime.UtcNow;
        foreach (var (key, value) in values)
        {
            existing.TryGetValue(key, out var row);
            if (value is null)
            {
                if (row is not null) db.AppSettings.Remove(row);
            }
            else if (row is null)
                db.AppSettings.Add(new AppSettingEntity { Key = key, Value = value, UpdatedAt = now });
            else if (row.Value != value)
            {
                row.Value = value;
                row.UpdatedAt = now;
            }
        }
        await db.SaveChangesAsync(cancellationToken);
        await tx.CommitAsync(cancellationToken);
    }

    public async Task<PlaceInfo?> GetActiveLocationAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        var idText = (await db.AppSettings.AsNoTracking().FirstOrDefaultAsync(s => s.Key == Keys.ActiveLocationId, cancellationToken))?.Value;
        if (!int.TryParse(idText, NumberStyles.Integer, Inv, out var id)) return null;
        var e = await db.Locations.AsNoTracking().FirstOrDefaultAsync(l => l.Id == id, cancellationToken);
        return e is null ? null : ToPlace(e);
    }

    public async Task<int> SaveActiveLocationAsync(PlaceInfo place, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(place);
        _ = place.ToGeoLocation(); // স্থানাঙ্ক, উচ্চতা ও Time Zone যাচাই — অবৈধ হলে এখানেই Exception

        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        await using var tx = await db.Database.BeginTransactionAsync(cancellationToken);
        var now = DateTime.UtcNow;

        LocationEntity? entity = null;
        if (place.GeoNameId is { } gid)
            entity = await db.Locations.FirstOrDefaultAsync(l => l.GeoNameId == gid, cancellationToken);
        if (entity is null)
        {
            entity = new LocationEntity { CreatedAt = now };
            db.Locations.Add(entity);
        }
        Apply(entity, place);
        entity.UpdatedAt = now;
        await db.SaveChangesAsync(cancellationToken);

        var idValue = entity.Id.ToString(Inv);
        var row = await db.AppSettings.FindAsync([Keys.ActiveLocationId], cancellationToken);
        if (row is null) db.AppSettings.Add(new AppSettingEntity { Key = Keys.ActiveLocationId, Value = idValue, UpdatedAt = now });
        else { row.Value = idValue; row.UpdatedAt = now; }
        await db.SaveChangesAsync(cancellationToken);
        await tx.CommitAsync(cancellationToken);
        return entity.Id;
    }

    private static void Apply(LocationEntity e, PlaceInfo p)
    {
        e.GeoNameId = p.GeoNameId;
        e.CountryCode = p.CountryCode;
        e.CountryEn = p.CountryEn;
        e.CountryBn = p.CountryBn;
        e.StateEn = p.StateEn;
        e.StateBn = p.StateBn;
        e.DistrictEn = p.DistrictEn;
        e.DistrictBn = p.DistrictBn;
        e.NameEn = p.NameEn;
        e.NameBn = p.NameBn;
        e.Latitude = p.Latitude;
        e.Longitude = p.Longitude;
        e.ElevationM = p.ElevationMeters;
        e.TimeZoneId = p.TimeZoneId;
    }

    private static PlaceInfo ToPlace(LocationEntity e) => new()
    {
        GeoNameId = e.GeoNameId,
        CountryCode = e.CountryCode,
        CountryEn = e.CountryEn,
        CountryBn = e.CountryBn,
        StateEn = e.StateEn,
        StateBn = e.StateBn,
        DistrictEn = e.DistrictEn,
        DistrictBn = e.DistrictBn,
        NameEn = e.NameEn,
        NameBn = e.NameBn,
        Latitude = e.Latitude,
        Longitude = e.Longitude,
        ElevationMeters = e.ElevationM,
        TimeZoneId = e.TimeZoneId,
    };
}
