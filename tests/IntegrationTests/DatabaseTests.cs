using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SanatanDinpanjiPro.Core.Abstractions;
using SanatanDinpanjiPro.Core.Models;
using SanatanDinpanjiPro.Infrastructure;
using SanatanDinpanjiPro.Infrastructure.Data;

namespace IntegrationTests;

/// <summary>প্রতিটি Test নিজস্ব অস্থায়ী ফোল্ডারে আসল SQLite ফাইল ব্যবহার করে।</summary>
public sealed class DatabaseTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "sdp-it-" + Guid.NewGuid().ToString("N"));
    private readonly ServiceProvider _sp;

    public DatabaseTests()
    {
        _sp = new ServiceCollection().AddSanatanInfrastructure(new AppDataPaths(_root)).BuildServiceProvider();
    }

    public void Dispose()
    {
        _sp.Dispose();
        SqliteConnection.ClearAllPools();
        try { Directory.Delete(_root, true); } catch (IOException) { }
    }

    private IDatabaseInitializer Init => _sp.GetRequiredService<IDatabaseInitializer>();
    private ISettingsStore Store => _sp.GetRequiredService<ISettingsStore>();

    [Fact]
    public async Task Initialize_CreatesDatabase_ThenIsIdempotent()
    {
        var first = await Init.InitializeAsync();
        Assert.True(first.Created);
        Assert.True(File.Exists(first.DatabasePath));
        Assert.Equal(Path.Combine(_root, "data", "sanatan.db"), first.DatabasePath);
        Assert.True(first.SchemaVersion >= 1);
        Assert.Equal(first.SchemaVersion, first.MigrationsApplied);

        var second = await Init.InitializeAsync();
        Assert.False(second.Created);
        Assert.Equal(0, second.MigrationsApplied);
        Assert.Equal(first.SchemaVersion, second.SchemaVersion);

        await using var db = await _sp.GetRequiredService<IDbContextFactory<AppDbContext>>().CreateDbContextAsync();
        var stored = await db.AppSettings.SingleAsync(s => s.Key == DatabaseInitializer.SchemaVersionKey);
        Assert.Equal(first.SchemaVersion.ToString(), stored.Value);
    }

    [Fact]
    public async Task Initialize_RefusesCorruptDatabase_AndDoesNotOverwriteIt()
    {
        var paths = new AppDataPaths(_root);
        Directory.CreateDirectory(paths.DataDir);
        var garbage = new byte[8192];
        new Random(7).NextBytes(garbage);
        await File.WriteAllBytesAsync(paths.DatabaseFile, garbage);

        var ex = await Assert.ThrowsAsync<DatabaseCorruptException>(() => Init.InitializeAsync());
        Assert.Equal(paths.DatabaseFile, ex.DatabasePath);
        SqliteConnection.ClearAllPools();
        Assert.Equal(garbage, await File.ReadAllBytesAsync(paths.DatabaseFile)); // ব্যবহারকারীর ফাইল অক্ষত

        // সম্মতি দিলে: পুরোনো ফাইল সরিয়ে রাখা (মুছে নয়) এবং নতুন Database তৈরি
        var moved = DatabaseInitializer.QuarantineDatabase(paths);
        Assert.Equal(garbage, await File.ReadAllBytesAsync(moved));
        Assert.StartsWith(paths.DatabaseFile + ".corrupt-", moved);
        var fresh = await Init.InitializeAsync();
        Assert.True(fresh.Created);
    }

    [Fact]
    public async Task Preferences_DefaultsBeforeSetup_AndRoundTrip()
    {
        await Init.InitializeAsync();
        var d = await Store.LoadPreferencesAsync();
        Assert.Equal(new UserPreferences(), d);
        Assert.False(d.IsFirstRunCompleted);
        Assert.Equal(CalendarSystemKind.WestBengalBengali, d.DefaultCalendar);
        Assert.Equal("bn", d.Language);

        var p = d with
        {
            Language = "en", Theme = "Dark", FontScale = 1.15, TimeFormat = TimeFormat.Hour24,
            DefaultCalendar = CalendarSystemKind.BangladeshRevised, StartWithWindows = true, KeepRunningInTray = false,
            DesktopWidgetEnabled = true, AlarmNotificationsEnabled = false,
            FirstRunCompletedAt = new DateTimeOffset(2026, 12, 17, 10, 30, 0, TimeSpan.FromHours(5.5)),
        };
        await Store.SavePreferencesAsync(p);
        Assert.Equal(p, await Store.LoadPreferencesAsync());

        // আবার সংরক্ষণ (হালনাগাদ পথ) এবং FirstRun মুছে ফেলা
        var q = p with { Theme = "Saffron", FirstRunCompletedAt = null };
        await Store.SavePreferencesAsync(q);
        Assert.Equal(q, await Store.LoadPreferencesAsync());
    }

    [Fact]
    public async Task Preferences_InvalidStoredValues_FallBackToDefaults()
    {
        await Init.InitializeAsync();
        await using (var db = await _sp.GetRequiredService<IDbContextFactory<AppDbContext>>().CreateDbContextAsync())
        {
            foreach (var (k, v) in new[] { ("Language", "fr"), ("Theme", "Neon"), ("FontScale", "9"), ("TimeFormat", "Hour99"),
                                           ("DefaultCalendar", "42"), ("StartWithWindows", "maybe"), ("FirstRunCompletedAt", "yesterday") })
                db.AppSettings.Add(new AppSettingEntity { Key = k, Value = v, UpdatedAt = DateTime.UtcNow });
            await db.SaveChangesAsync();
        }
        Assert.Equal(new UserPreferences(), await Store.LoadPreferencesAsync());
    }

    [Fact]
    public async Task Preferences_RejectInvalidValuesOnSave()
    {
        await Init.InitializeAsync();
        await Assert.ThrowsAsync<ArgumentException>(() => Store.SavePreferencesAsync(new UserPreferences { Language = "fr" }));
        await Assert.ThrowsAsync<ArgumentException>(() => Store.SavePreferencesAsync(new UserPreferences { Theme = "Neon" }));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => Store.SavePreferencesAsync(new UserPreferences { FontScale = 3 }));
    }

    [Fact]
    public async Task ActiveLocation_SaveUpdateAndCustom()
    {
        await Init.InitializeAsync();
        Assert.Null(await Store.GetActiveLocationAsync());

        var id1 = await Store.SaveActiveLocationAsync(PlaceInfo.Kolkata);
        Assert.Equal(PlaceInfo.Kolkata, await Store.GetActiveLocationAsync());

        // একই GeoNames স্থান আবার সংরক্ষণ করলে নতুন সারি নয়, হালনাগাদ
        var updated = PlaceInfo.Kolkata with { ElevationMeters = 12 };
        Assert.Equal(id1, await Store.SaveActiveLocationAsync(updated));
        Assert.Equal(updated, await Store.GetActiveLocationAsync());

        var custom = new PlaceInfo
        {
            NameEn = "My village", NameBn = "আমার গ্রাম", CountryCode = "IN",
            Latitude = 23.1234, Longitude = 88.4321, ElevationMeters = 20, TimeZoneId = "Asia/Kolkata",
        };
        var id2 = await Store.SaveActiveLocationAsync(custom);
        Assert.NotEqual(id1, id2);
        var loaded = await Store.GetActiveLocationAsync();
        Assert.Equal(custom, loaded);
        Assert.True(loaded!.IsCustom);
    }

    [Theory]
    [InlineData(95, 88, "Asia/Kolkata")]
    [InlineData(22, 200, "Asia/Kolkata")]
    [InlineData(22, 88, "Not/AZone")]
    public async Task ActiveLocation_RejectsInvalidCoordinatesOrTimeZone(double lat, double lon, string tz)
    {
        await Init.InitializeAsync();
        var bad = PlaceInfo.Kolkata with { GeoNameId = null, Latitude = lat, Longitude = lon, TimeZoneId = tz };
        await Assert.ThrowsAnyAsync<Exception>(() => Store.SaveActiveLocationAsync(bad));
        Assert.Null(await Store.GetActiveLocationAsync());
    }

    [Fact]
    public async Task CheckConstraints_GuardTheTableItself()
    {
        await Init.InitializeAsync();
        await using var db = await _sp.GetRequiredService<IDbContextFactory<AppDbContext>>().CreateDbContextAsync();
        db.Locations.Add(new LocationEntity { NameEn = "x", Latitude = 123, Longitude = 0, TimeZoneId = "UTC" });
        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
    }
}
