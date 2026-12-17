using System.Globalization;
using SanatanDinpanjiPro.Core.Localization;
using SanatanDinpanjiPro.Core.Models;

namespace SanatanDinpanjiPro.App.Services;

/// <summary>তারিখ ও সময় দেখানোর সাধারণ নিয়ম — ভাষা (বাংলা অঙ্ক) ও ১২/২৪ ঘণ্টা অনুযায়ী।</summary>
public static class DisplayFormat
{
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public static string Time(DateTime local, TimeFormat format, bool bengali, bool seconds = false)
    {
        var pattern = (format == TimeFormat.Hour24 ? "HH:mm" : "hh:mm") + (seconds ? ":ss" : "");
        var s = local.ToString(pattern, Inv);
        if (format == TimeFormat.Hour12)
            s += " " + (bengali ? (local.Hour < 12 ? "পূর্বাহ্ণ" : "অপরাহ্ণ") : local.ToString("tt", Inv));
        return bengali ? BengaliNumerals.ToBengali(s) : s;
    }

    /// <summary>UTC মুহূর্ত → অবস্থানের স্থানীয় সময়; না থাকলে "—"।</summary>
    public static string Time(DateTime? utc, GeoLocation location, TimeFormat format, bool bengali) =>
        utc is { } u ? Time(location.ToLocal(u).DateTime, format, bengali) : "—";

    public static string GregorianDate(DateOnly d, bool bengali, bool withWeekday = true)
    {
        var vara = withWeekday ? PanchangNames.Vara(d.DayOfWeek, bengali) + ", " : "";
        return bengali
            ? $"{vara}{BengaliNumerals.ToBengali(d.Day)} {PanchangNames.GregorianMonth(d.Month)} {BengaliNumerals.ToBengali(d.Year)}"
            : $"{vara}{d.Day} {PanchangNames.GregorianMonth(d.Month, false)} {d.Year}";
    }

    public static string BengaliDate(BengaliDate b, bool bengali) => bengali
        ? $"{BengaliNumerals.ToBengali(b.Day)} {PanchangNames.BengaliMonth(b.Month)} {BengaliNumerals.ToBengali(b.Year)}"
        : $"{b.Day} {PanchangNames.BengaliMonth(b.Month, false)} {b.Year}";

    public static string Number(double value, string format, bool bengali)
    {
        var s = value.ToString(format, Inv);
        return bengali ? BengaliNumerals.ToBengali(s) : s;
    }
}
