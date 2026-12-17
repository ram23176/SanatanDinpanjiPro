using SanatanDinpanjiPro.Core.Abstractions;
using SanatanDinpanjiPro.Core.Models;

namespace SanatanDinpanjiPro.App.Services;

/// <summary>
/// চলমান অ্যাপের বর্তমান পছন্দ ও অবস্থান (Database থেকে লোড করা)। পরিবর্তন সবসময় আগে Database-এ
/// সংরক্ষিত হয়, তারপর এখানে বসে ও Event যায় — সংরক্ষণ ব্যর্থ হলে মেমরির অবস্থা বদলায় না।
/// </summary>
public sealed class AppState(ISettingsStore store)
{
    public UserPreferences Preferences { get; private set; } = new();

    public PlaceInfo Place { get; private set; } = PlaceInfo.Kolkata;

    public GeoLocation Location { get; private set; } = GeoLocation.Kolkata;

    public event EventHandler? PreferencesChanged;

    public event EventHandler? LocationChanged;

    /// <summary>Startup-এ Database থেকে পড়া মান বসানো (সংরক্ষণ ছাড়া)।</summary>
    public void Initialize(UserPreferences preferences, PlaceInfo place)
    {
        Preferences = preferences;
        Place = place;
        Location = place.ToGeoLocation();
    }

    public async Task UpdatePreferencesAsync(Func<UserPreferences, UserPreferences> change)
    {
        var next = change(Preferences);
        if (next == Preferences) return;
        await store.SavePreferencesAsync(next);
        Preferences = next;
        PreferencesChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// UI থেকে ছোট পরিবর্তন (থিম, লেখার আকার, ভাষা) সংরক্ষণ — ব্যর্থ হলে লগ করে, অ্যাপ চলতে থাকে।
    /// পরিবর্তনটি তখনই দৃশ্যমান হয়ে গেছে; শুধু পরের চালুতে মনে রাখা যাবে না।
    /// </summary>
    public async void Persist(Func<UserPreferences, UserPreferences> change)
    {
        try
        {
            await UpdatePreferencesAsync(change);
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            FileLog.Error("Persist preferences", ex);
        }
    }

    public async Task SetLocationAsync(PlaceInfo place)
    {
        var geo = place.ToGeoLocation(); // অবৈধ হলে সংরক্ষণের আগেই Exception
        await store.SaveActiveLocationAsync(place);
        Place = place;
        Location = geo;
        LocationChanged?.Invoke(this, EventArgs.Empty);
    }
}
