using SanatanDinpanjiPro.Calendar;
using SanatanDinpanjiPro.Calendar.Astronomy;
using SanatanDinpanjiPro.Core.Localization;
using SanatanDinpanjiPro.Core.Models;
using Xunit.Abstractions;

namespace CalendarTests;

/// <summary>অভ্যন্তরীণ সামঞ্জস্য পরীক্ষা (বাহ্যিক রেফারেন্স ছাড়া)।</summary>
public class SanityTests(ITestOutputHelper output)
{
    private readonly PanchangService _svc = new();

    [Fact]
    public void Nutation_IsInArcsecondsRange()
    {
        var t = SkyPositions.ToAstroTime(new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc));
        var dpsiDeg = SkyPositions.NutationLongitude(t);
        Assert.InRange(Math.Abs(dpsiDeg * 3600), 0.0, 19.0);
    }

    [Fact]
    public void Lahiri_MatchesDefinitionAtEpoch()
    {
        // সংজ্ঞা: ১৯৫৬-০৩-২১ 0h TT-তে সত্য অয়নাংশ ২৩°১৫′০০.৬৫৮″
        var t = CosineKitty.AstroTime.FromTerrestrialTime(2435553.5 - 2451545.0);
        var trueAyan = SkyPositions.Ayanamsa(t);
        var expected = 23 + 15 / 60.0 + 0.658 / 3600.0;
        Assert.InRange((trueAyan - expected) * 3600, -0.5, 0.5);
    }

    [Fact]
    public void ElementsAreContiguousAndCoverTheDay()
    {
        var p = _svc.GetDailyPanchang(new DateOnly(2026, 12, 16), GeoLocation.Kolkata);
        Assert.NotNull(p.SunriseUtc);
        foreach (var list in new[] { p.Tithis, p.Nakshatras, p.Yogas, p.Karanas })
        {
            Assert.True(list[0].StartUtc <= p.SunriseUtc);
            Assert.True(list[^1].EndUtc >= p.NextSunriseUtc);
            for (var i = 1; i < list.Count; i++) Assert.Equal(list[i - 1].EndUtc, list[i].StartUtc);
        }
    }

    [Fact]
    public void BengaliDate_RoundTrips()
    {
        var loc = GeoLocation.Kolkata;
        for (var d = new DateOnly(2025, 1, 1); d < new DateOnly(2027, 1, 1); d = d.AddDays(7))
        {
            var b = _svc.GetBengaliDate(d, loc);
            Assert.InRange(b.MonthLengthDays, 29, 32);
            Assert.Equal(d, _svc.FromBengaliDate(b.Year, b.Month, b.Day, loc));
        }
    }

    [Fact]
    public void PrintSample()
    {
        var loc = GeoLocation.Kolkata;
        foreach (var d in new[] { new DateOnly(2026, 12, 16), new DateOnly(2026, 4, 14), new DateOnly(2026, 4, 15) })
        {
            var p = _svc.GetDailyPanchang(d, loc);
            string L(DateTime? u) => u is null ? "-" : loc.ToLocal(u.Value).ToString("dd MMM HH:mm:ss");
            output.WriteLine($"== {d:yyyy-MM-dd} {d.DayOfWeek}  ayanamsa={p.AyanamsaDegrees:F5}");
            output.WriteLine($"Bengali {p.BengaliDate.Day} {PanchangNames.BengaliMonth(p.BengaliDate.Month)} {p.BengaliDate.Year} (len {p.BengaliDate.MonthLengthDays})");
            output.WriteLine($"Sunrise {L(p.SunriseUtc)} Sunset {L(p.SunsetUtc)} Moonrise {L(p.MoonriseUtc)} Moonset {L(p.MoonsetUtc)}");
            foreach (var t in p.Tithis) output.WriteLine($" Tithi {PanchangNames.TithiWithPaksha(t.Index)} {L(t.StartUtc)} -> {L(t.EndUtc)}");
            foreach (var t in p.Nakshatras) output.WriteLine($" Nakshatra {PanchangNames.Nakshatra(t.Index)} -> {L(t.EndUtc)}");
            foreach (var t in p.Yogas) output.WriteLine($" Yoga {PanchangNames.Yoga(t.Index)} -> {L(t.EndUtc)}");
            foreach (var t in p.Karanas) output.WriteLine($" Karana {PanchangNames.Karana(t.Index)} -> {L(t.EndUtc)}");
            output.WriteLine($" Lunar month {PanchangNames.LunarMonth(p.LunarMonth.AmantaMonth)} adhika={p.LunarMonth.IsAdhika} VS {p.VikramSamvat.Year} Saka {p.SakaDate.Year}-{p.SakaDate.Month}-{p.SakaDate.Day}");
        }
        foreach (var (r, u) in _svc.GetSankrantis(2026)) output.WriteLine($"Sankranti {PanchangNames.Rashi(r)} {loc.ToLocal(u):yyyy-MM-dd HH:mm:ss}");
        foreach (var e in _svc.GetLunarEclipses(2026)) output.WriteLine($"Lunar eclipse {e.Kind} {loc.ToLocal(e.PeakUtc):yyyy-MM-dd HH:mm}");
        foreach (var e in _svc.GetSolarEclipses(2026, loc)) output.WriteLine($"Solar eclipse {e.Kind} {loc.ToLocal(e.PeakUtc):yyyy-MM-dd HH:mm} visible={e.VisibleAtLocation}");
    }
}
