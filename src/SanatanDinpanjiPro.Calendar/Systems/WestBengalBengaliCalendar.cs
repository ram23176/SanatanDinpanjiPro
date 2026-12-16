using SanatanDinpanjiPro.Calendar.Astronomy;
using SanatanDinpanjiPro.Core.Models;

namespace SanatanDinpanjiPro.Calendar.Systems;

/// <summary>
/// পশ্চিমবঙ্গের হিন্দু বাংলা সৌর পঞ্জিকা (দৃকসিদ্ধান্ত, লাহিড়ী অয়নাংশ)।
/// মাস শুরু: সূর্যের নিরয়ন রাশি-প্রবেশ (সংক্রান্তি) স্থানীয় মধ্যরাত্রির আগে হলে পরের দিন ১ তারিখ;
/// মধ্যরাত্রির পরে হলে তার পরের দিন ১ তারিখ। অর্থাৎ ১ তারিখ = সংক্রান্তির স্থানীয় তারিখ + ১ দিন।
/// এটি বাংলাদেশের সংশোধিত বর্ষপঞ্জি নয় (সেটি <see cref="BangladeshRevisedCalendar"/>)।
/// </summary>
public static class WestBengalBengaliCalendar
{
    // প্রতিটি রাশিতে সূর্য-প্রবেশের আনুমানিক ইংরেজি তারিখ (শুধু অনুসন্ধানের প্রাথমিক অনুমান)
    private static readonly (int Month, int Day)[] ApproxSankranti =
    [
        (4, 14), (5, 15), (6, 15), (7, 16), (8, 17), (9, 17),
        (10, 17), (11, 16), (12, 16), (1, 14), (2, 13), (3, 14),
    ];

    /// <summary>rashiIndex0 (০ = মেষ) রাশিতে প্রবেশের মুহূর্ত, guessUtc-এর নিকটতম।</summary>
    public static DateTime FindSankranti(int rashiIndex0, DateTime guessUtc) =>
        AngularQuantity.SunRashi.FindCrossing(rashiIndex0 * 30.0, guessUtc);

    /// <summary>বাংলা বছর (বঙ্গাব্দ) ও মাসের (1 = বৈশাখ) জন্য সংক্রান্তির মুহূর্ত।</summary>
    public static DateTime SankrantiForMonth(int bangabda, int month)
    {
        var (gm, gd) = ApproxSankranti[month - 1];
        var gy = month <= 9 ? bangabda + 593 : bangabda + 594;
        var guess = new DateTime(gy, gm, gd, 0, 0, 0, DateTimeKind.Utc);
        return FindSankranti(month - 1, guess);
    }

    public static BengaliDate GetDate(DateOnly date, GeoLocation location)
    {
        var midnightUtc = location.LocalMidnightUtc(date);
        var lambda = SkyPositions.SunSidereal(SkyPositions.ToAstroTime(midnightUtc));
        var r = (int)Math.Floor(lambda / 30.0) % 12;

        var sankranti = FindSankranti(r, midnightUtc.AddDays(-(lambda - r * 30.0) / 0.9856));
        var monthStart = location.LocalDateOf(sankranti).AddDays(1);

        // সীমান্ত-ক্ষেত্র: সংক্রান্তি ঠিক মধ্যরাত্রির মুহূর্তে হলে সংখ্যাগত কারণে monthStart > date হতে পারে
        if (monthStart > date)
        {
            r = (r + 11) % 12;
            sankranti = FindSankranti(r, sankranti.AddDays(-30.4));
            monthStart = location.LocalDateOf(sankranti).AddDays(1);
        }

        var nextSankranti = FindSankranti((r + 1) % 12, sankranti.AddDays(30.4));
        var nextStart = location.LocalDateOf(nextSankranti).AddDays(1);

        var month = r + 1;
        var day = date.DayNumber - monthStart.DayNumber + 1;
        var length = nextStart.DayNumber - monthStart.DayNumber;
        var year = month <= 9 ? monthStart.Year - 593 : monthStart.Year - 594;
        return new BengaliDate(year, month, day, length);
    }

    public static DateOnly ToGregorian(int bangabda, int month, int day, GeoLocation location)
    {
        if (month is < 1 or > 12) throw new ArgumentOutOfRangeException(nameof(month));
        if (day is < 1 or > 32) throw new ArgumentOutOfRangeException(nameof(day));
        var sk = SankrantiForMonth(bangabda, month);
        var start = location.LocalDateOf(sk).AddDays(1);
        var nextSk = FindSankranti(month % 12, sk.AddDays(30.4));
        var length = location.LocalDateOf(nextSk).AddDays(1).DayNumber - start.DayNumber;
        if (day > length)
            throw new ArgumentOutOfRangeException(nameof(day), $"এই মাসে {length} দিন আছে।");
        return start.AddDays(day - 1);
    }

    /// <summary>একটি ইংরেজি বছরে ঘটা সব সংক্রান্তি (রাশি 1–12, মুহূর্ত UTC)।</summary>
    public static IReadOnlyList<(int Rashi, DateTime Utc)> SankrantisInYear(int gregorianYear)
    {
        var list = new List<(int, DateTime)>(13);
        var from = new DateTime(gregorianYear, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var to = from.AddYears(1);
        var lambda = SkyPositions.SunSidereal(SkyPositions.ToAstroTime(from));
        var r = ((int)Math.Floor(lambda / 30.0) + 1) % 12;
        var guess = from.AddDays((AngleMath.Norm360(r * 30.0 - lambda)) / 0.9856);
        for (var i = 0; i < 13; i++)
        {
            var t = FindSankranti(r, guess);
            if (t >= to) break;
            if (t >= from) list.Add((r + 1, t));
            r = (r + 1) % 12;
            guess = t.AddDays(30.4);
        }
        return list;
    }
}
