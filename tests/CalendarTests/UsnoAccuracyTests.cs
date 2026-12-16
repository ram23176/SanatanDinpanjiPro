using System.Globalization;
using System.Text.Json;
using SanatanDinpanjiPro.Calendar.Systems;
using Xunit.Abstractions;
using RiseSetCalc = SanatanDinpanjiPro.Calendar.Astronomy.RiseSet;

namespace CalendarTests;

/// <summary>স্তর ১: উদয়-অস্ত ও অমাবস্যা/পূর্ণিমা — USNO-এর সঙ্গে তুলনা (USNO মিনিটে রাউন্ড করে)।</summary>
[Trait("Category", "Accuracy")]
public class UsnoAccuracyTests(ITestOutputHelper output)
{
    [Theory]
    [InlineData("sunrise", true, true, 1.0)]
    [InlineData("sunset", true, false, 1.0)]
    [InlineData("moonrise", false, true, 2.0)]
    [InlineData("moonset", false, false, 2.0)]
    public void RiseSet_MatchesUsno(string field, bool sun, bool rise, double toleranceMinutes)
    {
        using var doc = JsonDocument.Parse(File.ReadAllText(FixtureLoader.PathOf("usno_rise_set.json")));
        var errors = new List<(string Label, double Min)>();
        foreach (var c in doc.RootElement.GetProperty("cases").EnumerateArray())
        {
            if (!c.TryGetProperty(field, out var v) || v.ValueKind != JsonValueKind.String) continue; // ঐ দিনে ঘটনা নেই
            var tz = TimeSpan.FromHours(c.GetProperty("tzHours").GetDouble());
            var date = DateTime.ParseExact(c.GetProperty("date").GetString()!, "yyyy-MM-dd", CultureInfo.InvariantCulture);
            var expectedLocal = date + TimeSpan.ParseExact(v.GetString()!, @"hh\:mm", CultureInfo.InvariantCulture);
            var expectedUtc = DateTime.SpecifyKind(expectedLocal - tz, DateTimeKind.Utc);
            var midnightUtc = DateTime.SpecifyKind(date - tz, DateTimeKind.Utc);

            var actual = RiseSetCalc.Find(sun, rise, c.GetProperty("lat").GetDouble(), c.GetProperty("lon").GetDouble(), 0, midnightUtc, 1.0);
            Assert.True(actual is not null, $"{field} missing for {c.GetProperty("city")} {date:yyyy-MM-dd}");
            errors.Add(($"{c.GetProperty("city").GetString()} {date:yyyy-MM-dd}", (actual!.Value - expectedUtc).TotalMinutes));
        }

        Assert.NotEmpty(errors);
        var worst = errors.MaxBy(e => Math.Abs(e.Min));
        output.WriteLine($"{field}: n={errors.Count} worst={worst.Min:F2} min ({worst.Label}) mean={errors.Average(e => e.Min):F2}");
        Assert.All(errors, e => Assert.True(Math.Abs(e.Min) <= toleranceMinutes, $"{field} {e.Label}: {e.Min:F2} min"));
    }

    [Fact]
    public void NewAndFullMoons_MatchUsno()
    {
        using var doc = JsonDocument.Parse(File.ReadAllText(FixtureLoader.PathOf("usno_moon_phases.json")));
        var cases = doc.RootElement.GetProperty("cases").EnumerateArray()
            .Select(c => (Utc: DateTime.Parse(c.GetProperty("utc").GetString()!, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal),
                          Full: c.GetProperty("phase").GetString() == "Full Moon"))
            .ToList();
        Assert.NotEmpty(cases);

        var worst = 0.0;
        foreach (var (utc, full) in cases)
        {
            var found = LunarCalendar.NewAndFullMoons(utc.AddDays(-2), utc.AddDays(2));
            var match = Assert.Single(found, f => f.IsFullMoon == full);
            var diff = (match.Utc - utc).TotalMinutes;
            worst = Math.Max(worst, Math.Abs(diff));
            Assert.True(Math.Abs(diff) <= 2.0, $"{(full ? "Full" : "New")} moon {utc:yyyy-MM-dd HH:mm}: {diff:F2} min");
        }
        output.WriteLine($"phases: n={cases.Count} worst={worst:F2} min");
    }
}
