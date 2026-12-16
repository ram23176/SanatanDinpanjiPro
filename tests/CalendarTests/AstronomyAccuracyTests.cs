using CosineKitty;
using SanatanDinpanjiPro.Calendar.Astronomy;
using Xunit.Abstractions;

namespace CalendarTests;

/// <summary>
/// স্তর ১: সূর্য ও চন্দ্রের apparent ecliptic-of-date longitude — NASA JPL Horizons (DE441)-এর সঙ্গে তুলনা।
/// TT Fixture: শুধু Ephemeris-এর নির্ভুলতা (ΔT-মুক্ত)।
/// UT Fixture: ΔT মডেলসহ বাস্তব ব্যবহারের নির্ভুলতা; ২০৫০-এর পরে ΔT নিজেই অনিশ্চিত পূর্বাভাস,
/// তাই সেই সীমার জন্য আলাদা (শিথিল) সহনসীমা — Documentation/CALENDAR_VALIDATION_PLAN.md দেখুন।
/// </summary>
[Trait("Category", "Accuracy")]
public class AstronomyAccuracyTests(ITestOutputHelper output)
{
    private static readonly DateTime J2000 = new(2000, 1, 1, 12, 0, 0, DateTimeKind.Utc);

    [Theory]
    [InlineData("horizons_sun_longitude_tt.json", "Sun", 0.005)]
    [InlineData("horizons_moon_longitude_tt.json", "Moon", 0.01)]
    public void Ephemeris_MatchesHorizons_InTT(string file, string body, double toleranceDeg)
    {
        var fx = FixtureLoader.LoadLongitude(file);
        var errs = fx.Cases.Select(c => (c.Utc, Err: Error(body, AstroTime.FromTerrestrialTime((c.Utc - J2000).TotalDays), c.Expected))).ToList();
        Report(body + " [TT]", fx, errs);
        Assert.All(errs, e => Assert.True(Math.Abs(e.Err) <= toleranceDeg, $"{body} {e.Utc:yyyy-MM-dd}: {e.Err * 3600:F1}\""));
    }

    [Theory]
    [InlineData("horizons_sun_longitude.json", "Sun", 1900, 2049, 0.01)]
    [InlineData("horizons_moon_longitude.json", "Moon", 1900, 2049, 0.02)]
    [InlineData("horizons_sun_longitude.json", "Sun", 2050, 2100, 0.01)]
    [InlineData("horizons_moon_longitude.json", "Moon", 2050, 2100, 0.03)]
    public void Position_MatchesHorizons_InUT(string file, string body, int fromYear, int toYear, double toleranceDeg)
    {
        var fx = FixtureLoader.LoadLongitude(file);
        var errs = fx.Cases.Where(c => c.Utc.Year >= fromYear && c.Utc.Year <= toYear)
            .Select(c => (c.Utc, Err: Error(body, SkyPositions.ToAstroTime(c.Utc), c.Expected))).ToList();
        Assert.NotEmpty(errs);
        Report($"{body} [UT {fromYear}-{toYear}]", fx, errs);
        Assert.All(errs, e => Assert.True(Math.Abs(e.Err) <= toleranceDeg, $"{body} {e.Utc:yyyy-MM-dd}: {e.Err * 3600:F1}\""));
    }

    private static double Error(string body, AstroTime t, double expected)
    {
        var actual = body == "Sun" ? SkyPositions.SunTropical(t) : SkyPositions.MoonTropical(t);
        return AngleMath.Norm180(actual - expected);
    }

    private void Report(string label, Fixture fx, List<(DateTime Utc, double Err)> errs)
    {
        var max = errs.MaxBy(e => Math.Abs(e.Err));
        var rms = Math.Sqrt(errs.Average(e => e.Err * e.Err));
        output.WriteLine($"{label}: n={errs.Count} max={Math.Abs(max.Err) * 3600:F2}\" at {max.Utc:yyyy-MM-dd} mean={errs.Average(e => e.Err) * 3600:F2}\" rms={rms * 3600:F2}\"");
        output.WriteLine($"Source: {fx.Source} (retrieved {fx.Retrieved})");
    }
}
