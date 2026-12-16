using SanatanDinpanjiPro.Core.Models;

namespace SanatanDinpanjiPro.Calendar.Systems;

/// <summary>
/// বাংলাদেশের সংশোধিত বাংলা বর্ষপঞ্জি (বাংলা একাডেমি, ২০১৯ সংশোধন; ১৪২৬ বঙ্গাব্দ থেকে কার্যকর)।
/// ১৪ এপ্রিল = ১ বৈশাখ। বৈশাখ–আশ্বিন ৩১ দিন; কার্তিক–মাঘ ও চৈত্র ৩০ দিন; ফাল্গুন ২৯ দিন (ইংরেজি অধিবর্ষে ৩০)।
/// এটি একটি পৃথক, ঐচ্ছিক পদ্ধতি — পশ্চিমবঙ্গের হিন্দু পঞ্জিকা হিসেবে কখনো ব্যবহার করা হয় না।
/// ১৪২৬ বঙ্গাব্দের (এপ্রিল ২০১৯) আগের তারিখে এই নিয়ম ঐতিহাসিকভাবে প্রযোজ্য ছিল না।
/// </summary>
public static class BangladeshRevisedCalendar
{
    public const int FirstApplicableBangabda = 1426;

    public static int MonthLength(int month, int bangabda)
    {
        if (month is < 1 or > 12) throw new ArgumentOutOfRangeException(nameof(month));
        return month switch
        {
            <= 6 => 31,
            11 => DateTime.IsLeapYear(bangabda + 594) ? 30 : 29,
            _ => 30,
        };
    }

    public static BengaliDate FromGregorian(DateOnly date)
    {
        var newYear = new DateOnly(date.Year, 4, 14);
        var year = date >= newYear ? date.Year - 593 : date.Year - 594;
        var start = new DateOnly(year + 593, 4, 14);
        var offset = date.DayNumber - start.DayNumber;
        for (var m = 1; m <= 12; m++)
        {
            var len = MonthLength(m, year);
            if (offset < len) return new BengaliDate(year, m, offset + 1, len);
            offset -= len;
        }
        throw new InvalidOperationException("Bangladesh calendar overflow.");
    }

    public static DateOnly ToGregorian(int bangabda, int month, int day)
    {
        var len = MonthLength(month, bangabda);
        if (day < 1 || day > len) throw new ArgumentOutOfRangeException(nameof(day), $"এই মাসে {len} দিন আছে।");
        var d = new DateOnly(bangabda + 593, 4, 14);
        for (var m = 1; m < month; m++) d = d.AddDays(MonthLength(m, bangabda));
        return d.AddDays(day - 1);
    }
}
