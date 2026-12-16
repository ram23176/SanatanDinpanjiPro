using SanatanDinpanjiPro.Core.Models;

namespace SanatanDinpanjiPro.Calendar.Systems;

/// <summary>
/// ভারতীয় জাতীয় শকাব্দ (Indian National Calendar, Calendar Reform Committee 1957)।
/// ১ চৈত্র = ২২ মার্চ (ইংরেজি অধিবর্ষে ২১ মার্চ)। চৈত্র ৩০ দিন (অধিবর্ষে ৩১), বৈশাখ–ভাদ্র ৩১, আশ্বিন–ফাল্গুন ৩০।
/// শকাব্দ = ইংরেজি বছর − ৭৮ (১ চৈত্রের পর)।
/// </summary>
public static class SakaCalendar
{
    public static int MonthLength(int month, int sakaYear)
    {
        if (month is < 1 or > 12) throw new ArgumentOutOfRangeException(nameof(month));
        return month switch
        {
            1 => DateTime.IsLeapYear(sakaYear + 78) ? 31 : 30,
            <= 6 => 31,
            _ => 30,
        };
    }

    private static DateOnly NewYear(int gregorianYear) =>
        new(gregorianYear, 3, DateTime.IsLeapYear(gregorianYear) ? 21 : 22);

    public static SakaDate FromGregorian(DateOnly date)
    {
        var ny = NewYear(date.Year);
        var year = date >= ny ? date.Year - 78 : date.Year - 79;
        var offset = date.DayNumber - NewYear(year + 78).DayNumber;
        for (var m = 1; m <= 12; m++)
        {
            var len = MonthLength(m, year);
            if (offset < len) return new SakaDate(year, m, offset + 1);
            offset -= len;
        }
        throw new InvalidOperationException("Saka calendar overflow.");
    }

    public static DateOnly ToGregorian(int sakaYear, int month, int day)
    {
        var len = MonthLength(month, sakaYear);
        if (day < 1 || day > len) throw new ArgumentOutOfRangeException(nameof(day), $"এই মাসে {len} দিন আছে।");
        var d = NewYear(sakaYear + 78);
        for (var m = 1; m < month; m++) d = d.AddDays(MonthLength(m, sakaYear));
        return d.AddDays(day - 1);
    }
}
