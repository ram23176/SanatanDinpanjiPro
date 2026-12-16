using System.Collections.Concurrent;
using CosineKitty;
using SanatanDinpanjiPro.Calendar.Astronomy;
using SanatanDinpanjiPro.Calendar.Systems;
using SanatanDinpanjiPro.Core.Abstractions;
using SanatanDinpanjiPro.Core.Models;
using LunarEclipseInfo = SanatanDinpanjiPro.Core.Models.LunarEclipseInfo;

namespace SanatanDinpanjiPro.Calendar;

/// <summary>
/// দৃকসিদ্ধান্ত পঞ্জিকা Engine। দিনের সীমা = স্থানীয় সূর্যোদয় থেকে পরের সূর্যোদয়।
/// সূর্যোদয়: সূর্যের উপরের প্রান্ত দিগন্তে, ৩৪′ বায়ুমণ্ডলীয় প্রতিসরণ ধরে (Astronomy Engine-এর মান)।
/// </summary>
public sealed class PanchangService : IPanchangService
{
    public const string EngineVersion = "drik-lahiri-1.0.0";

    private readonly ConcurrentDictionary<(DateOnly, double, double, string, CalculationMethod), DailyPanchang> _cache = new();
    private const int MaxCacheEntries = 2000;

    public (int MinYear, int MaxYear) SupportedGregorianYears => (1900, 2100);

    public string EngineDescriptionBn =>
        "দৃকসিদ্ধান্ত পদ্ধতি — Astronomy Engine (MIT লাইসেন্স, Don Cross) দিয়ে সূর্য-চন্দ্রের অবস্থান, " +
        "লাহিড়ী (চিত্রপক্ষ) অয়নাংশ, IAU 2006 অয়নচলন। সমর্থিত সীমা: ১৯০০–২১০০ খ্রিস্টাব্দ।";

    public DailyPanchang GetDailyPanchang(DateOnly date, GeoLocation location, CalculationMethod method = CalculationMethod.DrikLahiri)
    {
        if (method != CalculationMethod.DrikLahiri)
            throw new NotSupportedException("সূর্যসিদ্ধান্ত পদ্ধতি এখনো বাস্তবায়িত ও যাচাই করা হয়নি।");
        EnsureSupported(date.Year);

        var key = (date, location.Latitude, location.Longitude, location.TimeZoneId, method);
        if (_cache.TryGetValue(key, out var cached)) return cached;

        var result = Compute(date, location, method);
        if (_cache.Count > MaxCacheEntries) _cache.Clear();
        _cache[key] = result;
        return result;
    }

    private static DailyPanchang Compute(DateOnly date, GeoLocation location, CalculationMethod method)
    {
        var observer = new Observer(location.Latitude, location.Longitude, location.ElevationMeters);
        var midnight = location.LocalMidnightUtc(date);
        var nextMidnight = location.LocalMidnightUtc(date.AddDays(1));

        var sunrise = RiseSet(Body.Sun, observer, Direction.Rise, midnight, 1.0);
        var sunset = RiseSet(Body.Sun, observer, Direction.Set, sunrise ?? midnight, 1.0);
        var nextSunrise = RiseSet(Body.Sun, observer, Direction.Rise, (sunrise ?? midnight).AddHours(1), 1.5);

        var moonrise = RiseSet(Body.Moon, observer, Direction.Rise, midnight, 1.0);
        var moonset = RiseSet(Body.Moon, observer, Direction.Set, midnight, 1.0);
        if (moonrise >= nextMidnight) moonrise = null;
        if (moonset >= nextMidnight) moonset = null;

        // মেরু-অঞ্চলে সূর্যোদয় না হলে স্থানীয় ০৬:০০ ধরা হয়
        var dayStart = sunrise ?? midnight.AddHours(6);
        var dayEnd = nextSunrise ?? dayStart.AddDays(1);

        var month = LunarCalendar.Resolve(dayStart);

        return new DailyPanchang
        {
            Date = date,
            Location = location,
            Method = method,
            SunriseUtc = sunrise,
            SunsetUtc = sunset,
            NextSunriseUtc = nextSunrise,
            MoonriseUtc = moonrise,
            MoonsetUtc = moonset,
            Tithis = AngularQuantity.Tithi.ElementsBetween(dayStart, dayEnd),
            Nakshatras = AngularQuantity.Nakshatra.ElementsBetween(dayStart, dayEnd),
            Yogas = AngularQuantity.Yoga.ElementsBetween(dayStart, dayEnd),
            Karanas = AngularQuantity.Karana.ElementsBetween(dayStart, dayEnd),
            MoonRashis = AngularQuantity.MoonRashi.ElementsBetween(dayStart, dayEnd),
            SunRashi = AngularQuantity.SunRashi.IndexAt(dayStart),
            BengaliDate = WestBengalBengaliCalendar.GetDate(date, location),
            SakaDate = SakaCalendar.FromGregorian(date),
            LunarMonth = month,
            VikramSamvat = LunarCalendar.VikramSamvat(dayStart, month),
            AyanamsaDegrees = SkyPositions.Ayanamsa(SkyPositions.ToAstroTime(dayStart)),
        };
    }

    private static DateTime? RiseSet(Body body, Observer observer, Direction dir, DateTime fromUtc, double limitDays) =>
        Astronomy.RiseSet.Find(body == Body.Sun, dir == Direction.Rise, observer.latitude, observer.longitude, observer.height, fromUtc, limitDays);

    public BengaliDate GetBengaliDate(DateOnly date, GeoLocation location)
    {
        EnsureSupported(date.Year);
        return WestBengalBengaliCalendar.GetDate(date, location);
    }

    public DateOnly FromBengaliDate(int year, int month, int day, GeoLocation location)
    {
        EnsureSupported(year + 593);
        return WestBengalBengaliCalendar.ToGregorian(year, month, day, location);
    }

    public IReadOnlyList<(int Rashi, DateTime Utc)> GetSankrantis(int gregorianYear)
    {
        EnsureSupported(gregorianYear);
        return WestBengalBengaliCalendar.SankrantisInYear(gregorianYear);
    }

    public IReadOnlyList<(DateTime Utc, bool IsFullMoon)> GetNewAndFullMoons(DateTime fromUtc, DateTime toUtc) =>
        LunarCalendar.NewAndFullMoons(fromUtc, toUtc);

    public IReadOnlyList<SolarEclipseInfo> GetSolarEclipses(int gregorianYear, GeoLocation location)
    {
        EnsureSupported(gregorianYear);
        var observer = new Observer(location.Latitude, location.Longitude, location.ElevationMeters);
        var from = new DateTime(gregorianYear, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var to = from.AddYears(1);
        var list = new List<SolarEclipseInfo>();
        var e = CosineKitty.Astronomy.SearchLocalSolarEclipse(SkyPositions.ToAstroTime(from), observer);
        while (true)
        {
            var peak = SkyPositions.ToUtc(e.peak.time);
            if (peak >= to) break;
            list.Add(new SolarEclipseInfo(peak, e.kind.ToString(), e.peak.altitude > 0, e.obscuration));
            e = CosineKitty.Astronomy.NextLocalSolarEclipse(e.peak.time, observer);
        }
        return list;
    }

    public IReadOnlyList<LunarEclipseInfo> GetLunarEclipses(int gregorianYear)
    {
        EnsureSupported(gregorianYear);
        var from = new DateTime(gregorianYear, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var to = from.AddYears(1);
        var list = new List<LunarEclipseInfo>();
        var e = CosineKitty.Astronomy.SearchLunarEclipse(SkyPositions.ToAstroTime(from));
        while (true)
        {
            var peak = SkyPositions.ToUtc(e.peak);
            if (peak >= to) break;
            list.Add(new LunarEclipseInfo(peak, e.kind.ToString(), e.sd_partial, e.sd_total));
            e = CosineKitty.Astronomy.NextLunarEclipse(e.peak);
        }
        return list;
    }

    private void EnsureSupported(int year)
    {
        var (min, max) = SupportedGregorianYears;
        if (year < min || year > max)
            throw new ArgumentOutOfRangeException(nameof(year), $"সমর্থিত সীমা {min}–{max} খ্রিস্টাব্দ।");
    }
}
