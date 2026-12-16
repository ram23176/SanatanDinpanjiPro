using SanatanDinpanjiPro.Calendar.Astronomy;
using SanatanDinpanjiPro.Core.Models;

namespace SanatanDinpanjiPro.Calendar.Systems;

/// <summary>
/// অমান্ত চান্দ্রমাস নির্ণয় (দৃক, লাহিড়ী)।
/// নিয়ম: যে অমাবস্যায় মাস শুরু, সেই মুহূর্তে সূর্য যে নিরয়ন রাশিতে থাকে তার পরের রাশির নামে মাস
/// (সূর্য মীনে → চৈত্র, মেষে → বৈশাখ …)। দুই অমাবস্যার মধ্যে কোনো সংক্রান্তি না হলে অধিমাস (মল মাস);
/// দুটি সংক্রান্তি হলে পরবর্তী মাসটি ক্ষয়মাস।
/// </summary>
public static class LunarCalendar
{
    private const double SynodicRate = 12.19; // ডিগ্রি/দিন (গড়)

    /// <summary>utc মুহূর্তের আগের (বা ঠিক ঐ) অমাবস্যার শেষ মুহূর্ত।</summary>
    public static DateTime PreviousNewMoon(DateTime utc)
    {
        var e = SkyPositions.Elongation(SkyPositions.ToAstroTime(utc));
        return AngularQuantity.Tithi.FindCrossing(0.0, utc.AddDays(-e / SynodicRate));
    }

    public static DateTime NextNewMoon(DateTime utc)
    {
        var e = SkyPositions.Elongation(SkyPositions.ToAstroTime(utc));
        var t = AngularQuantity.Tithi.FindCrossing(0.0, utc.AddDays((360.0 - e) / SynodicRate));
        return t <= utc ? AngularQuantity.Tithi.FindCrossing(0.0, t.AddDays(29.53)) : t;
    }

    private static int SunRashi0(DateTime utc) =>
        (int)Math.Floor(SkyPositions.SunSidereal(SkyPositions.ToAstroTime(utc)) / 30.0) % 12;

    /// <summary>অমান্ত মাস (1 = চৈত্র … 12 = ফাল্গুন)।</summary>
    public static LunarMonthInfo Resolve(DateTime utc)
    {
        var start = PreviousNewMoon(utc);
        if (start > utc) start = AngularQuantity.Tithi.FindCrossing(0.0, start.AddDays(-29.53));
        var end = NextNewMoon(start.AddHours(1));

        var r1 = SunRashi0(start);
        var r2 = SunRashi0(end);
        var sankrantis = (r2 - r1 + 12) % 12;

        var amanta = (r1 + 1) % 12 + 1;
        var isAdhika = sankrantis == 0;
        var hasKshaya = sankrantis >= 2;

        var tithiIndex = AngularQuantity.Tithi.IndexAt(utc);
        var purnimanta = tithiIndex > 15 ? amanta % 12 + 1 : amanta;
        return new LunarMonthInfo(amanta, isAdhika, hasKshaya, purnimanta, start, end);
    }

    /// <summary>
    /// বিক্রম সংবৎ (চৈত্রাদি, পূর্ণিমান্ত — উত্তর ভারতীয় রীতি)। চৈত্র শুক্ল প্রতিপদে বর্ষারম্ভ।
    /// বিক্রম সংবৎ = চান্দ্র শকাব্দ + ১৩৫।
    /// </summary>
    public static VikramSamvatDate VikramSamvat(DateTime utc, LunarMonthInfo month)
    {
        var startLocal = month.StartNewMoonUtc;
        int baseYear;
        if (month.AmantaMonth <= 9)
            baseYear = startLocal.Year;                         // চৈত্র (মার্চ/এপ্রিল) … অগ্রহায়ণ
        else
            baseYear = startLocal.Month >= 10 ? startLocal.Year : startLocal.Year - 1; // পৌষ, মাঘ, ফাল্গুন
        var tithi = AngularQuantity.Tithi.IndexAt(utc);
        var paksha = tithi <= 15 ? Paksha.Shukla : Paksha.Krishna;
        var inPaksha = tithi <= 15 ? tithi : tithi - 15;

        // পূর্ণিমান্ত ফাল্গুনের কৃষ্ণপক্ষ (= অমান্ত ফাল্গুন কৃষ্ণ) চৈত্র নামে, কিন্তু নববর্ষ শুরু হয়নি
        return new VikramSamvatDate(baseYear + 57, month.PurnimantaMonth, month.IsAdhika, paksha, inPaksha);
    }

    /// <summary>[fromUtc, toUtc] সময়ের সব অমাবস্যা ও পূর্ণিমা।</summary>
    public static IReadOnlyList<(DateTime Utc, bool IsFullMoon)> NewAndFullMoons(DateTime fromUtc, DateTime toUtc)
    {
        var list = new List<(DateTime, bool)>();
        var e = SkyPositions.Elongation(SkyPositions.ToAstroTime(fromUtc));
        var target = e < 180 ? 180.0 : 360.0;
        var guess = fromUtc.AddDays((target - e) / SynodicRate);
        for (var i = 0; i < 400; i++)
        {
            var t = AngularQuantity.Tithi.FindCrossing(target % 360.0, guess);
            if (t > toUtc) break;
            if (t >= fromUtc) list.Add((t, target == 180.0));
            target = target == 180.0 ? 360.0 : 180.0;
            guess = t.AddDays(14.765);
        }
        return list;
    }
}
