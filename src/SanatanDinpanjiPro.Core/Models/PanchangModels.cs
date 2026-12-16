namespace SanatanDinpanjiPro.Core.Models;

/// <summary>
/// সময়সীমাসহ একটি পঞ্চাঙ্গ উপাদান (তিথি, নক্ষত্র, যোগ, করণ, রাশি)।
/// Index: তিথি 1–30, নক্ষত্র 1–27, যোগ 1–27, করণ-স্লট 1–60, রাশি 1–12।
/// StartUtc/EndUtc — উপাদানটি প্রকৃত শুরু ও শেষের মুহূর্ত (দিনের সীমার বাইরে হতে পারে)।
/// </summary>
public sealed record TimedElement(int Index, DateTime StartUtc, DateTime EndUtc);

public sealed record BengaliDate(int Year, int Month, int Day, int MonthLengthDays)
{
    /// <summary>Month: 1 = বৈশাখ … 12 = চৈত্র।</summary>
    public bool IsSankrantiDay => Day == MonthLengthDays;
}

public sealed record SakaDate(int Year, int Month, int Day);

/// <summary>চান্দ্রমাসের তথ্য। Month: 1 = চৈত্র … 12 = ফাল্গুন (অমান্ত নামকরণ)।</summary>
public sealed record LunarMonthInfo(
    int AmantaMonth,
    bool IsAdhika,
    bool HasKshaya,
    int PurnimantaMonth,
    DateTime StartNewMoonUtc,
    DateTime EndNewMoonUtc);

/// <summary>বিক্রম সংবৎ (উত্তর ভারতীয় পূর্ণিমান্ত, চৈত্র শুক্ল প্রতিপদে বর্ষারম্ভ)।</summary>
public sealed record VikramSamvatDate(int Year, int PurnimantaMonth, bool IsAdhika, Paksha Paksha, int TithiInPaksha);

public sealed record SolarEclipseInfo(DateTime PeakUtc, string Kind, bool VisibleAtLocation, double? ObscurationAtLocation);

public sealed record LunarEclipseInfo(DateTime PeakUtc, string Kind, double SemiDurationPartialMinutes, double SemiDurationTotalMinutes);

/// <summary>একটি স্থানীয় দিনের সম্পূর্ণ পঞ্জিকা।</summary>
public sealed record DailyPanchang
{
    public required DateOnly Date { get; init; }
    public required GeoLocation Location { get; init; }
    public required CalculationMethod Method { get; init; }

    public DateTime? SunriseUtc { get; init; }
    public DateTime? SunsetUtc { get; init; }
    public DateTime? NextSunriseUtc { get; init; }
    public DateTime? MoonriseUtc { get; init; }
    public DateTime? MoonsetUtc { get; init; }

    /// <summary>সূর্যোদয় থেকে পরের সূর্যোদয় পর্যন্ত যেসব তিথি চলে (প্রথমটি উদয়-তিথি)।</summary>
    public required IReadOnlyList<TimedElement> Tithis { get; init; }
    public required IReadOnlyList<TimedElement> Nakshatras { get; init; }
    public required IReadOnlyList<TimedElement> Yogas { get; init; }
    public required IReadOnlyList<TimedElement> Karanas { get; init; }
    public required IReadOnlyList<TimedElement> MoonRashis { get; init; }
    public required int SunRashi { get; init; }

    public required BengaliDate BengaliDate { get; init; }
    public required SakaDate SakaDate { get; init; }
    public required LunarMonthInfo LunarMonth { get; init; }
    public required VikramSamvatDate VikramSamvat { get; init; }

    /// <summary>সিদ্ধান্তে ব্যবহৃত অয়নাংশ (ডিগ্রি), সূর্যোদয়ের মুহূর্তে।</summary>
    public required double AyanamsaDegrees { get; init; }

    public TimedElement UdayaTithi => Tithis[0];
    public Paksha Paksha => UdayaTithi.Index <= 15 ? Paksha.Shukla : Paksha.Krishna;
}
