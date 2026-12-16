using CosineKitty;

namespace SanatanDinpanjiPro.Calendar.Astronomy;

/// <summary>
/// সূর্য ও চন্দ্রের ভোগাংশ (ecliptic longitude) — Astronomy Engine (MIT) ভিত্তিক।
/// সায়ন (tropical) মান true equinox of date অনুযায়ী (nutation সহ, apparent)।
/// নিরয়ন (sidereal) = সায়ন − সত্য লাহিড়ী অয়নাংশ (মধ্য অয়নাংশ + Δψ)।
/// </summary>
public static class SkyPositions
{
    public static AstroTime ToAstroTime(DateTime utc) =>
        new(DateTime.SpecifyKind(utc, DateTimeKind.Utc));

    public static DateTime ToUtc(AstroTime t) => DateTime.SpecifyKind(t.ToUtcDateTime(), DateTimeKind.Utc);

    /// <summary>সূর্যের apparent সায়ন ভোগাংশ (ডিগ্রি)।</summary>
    public static double SunTropical(AstroTime t) => CosineKitty.Astronomy.SunPosition(t).elon;

    /// <summary>চন্দ্রের সায়ন ভোগাংশ (ডিগ্রি), true ecliptic of date।</summary>
    public static double MoonTropical(AstroTime t) => CosineKitty.Astronomy.EclipticGeoMoon(t).lon;

    /// <summary>Nutation in longitude Δψ (ডিগ্রি)।</summary>
    public static double NutationLongitude(AstroTime t)
    {
        // Astronomy Engine AstroTime-এ IAU2000B nutation অলসভাবে (lazily) গণনা করে; SiderealTime() তা পূরণ করে।
        var psi = t.Psi;
        if (double.IsNaN(psi))
        {
            CosineKitty.Astronomy.SiderealTime(t);
            psi = t.Psi;
        }
        if (double.IsNaN(psi)) psi = MeeusNutationArcsec(t.tt / 36525.0);
        return psi / 3600.0;
    }

    /// <summary>Meeus, Astronomical Algorithms অধ্যায় ২২-এর সংক্ষিপ্ত Δψ (নির্ভুলতা ≈ ০.৫″) — শুধু Fallback।</summary>
    internal static double MeeusNutationArcsec(double t)
    {
        const double d2r = Math.PI / 180.0;
        var omega = (125.04452 - 1934.136261 * t) * d2r;
        var l = (280.4665 + 36000.7698 * t) * d2r;
        var lp = (218.3165 + 481267.8813 * t) * d2r;
        return -17.20 * Math.Sin(omega) - 1.32 * Math.Sin(2 * l) - 0.23 * Math.Sin(2 * lp) + 0.21 * Math.Sin(2 * omega);
    }

    public static double Ayanamsa(AstroTime t) => LahiriAyanamsa.TrueDegrees(t.tt, NutationLongitude(t));

    public static double SunSidereal(AstroTime t) => AngleMath.Norm360(SunTropical(t) - Ayanamsa(t));

    public static double MoonSidereal(AstroTime t) => AngleMath.Norm360(MoonTropical(t) - Ayanamsa(t));

    /// <summary>চন্দ্র − সূর্য (০–৩৬০)। তিথি ও করণের ভিত্তি। অয়নাংশ-নিরপেক্ষ।</summary>
    public static double Elongation(AstroTime t) => AngleMath.Norm360(MoonTropical(t) - SunTropical(t));

    /// <summary>নিরয়ন সূর্য + নিরয়ন চন্দ্র (০–৩৬০)। যোগের ভিত্তি।</summary>
    public static double YogaAngle(AstroTime t)
    {
        var ayan = Ayanamsa(t);
        return AngleMath.Norm360(SunTropical(t) + MoonTropical(t) - 2 * ayan);
    }
}

public static class AngleMath
{
    public static double Norm360(double a)
    {
        a %= 360.0;
        return a < 0 ? a + 360.0 : a;
    }

    /// <summary>(-180, 180]</summary>
    public static double Norm180(double a)
    {
        a = Norm360(a);
        return a > 180.0 ? a - 360.0 : a;
    }
}

/// <summary>
/// লাহিড়ী (চিত্রপক্ষ) অয়নাংশ।
/// সংজ্ঞা: ১৯৫৬ মার্চ ২১, 0h TT (JD 2435553.5) তারিখে সত্য অয়নাংশ ২৩°১৫′০০.৬৫৮″ (Indian Astronomical Ephemeris)।
/// ঐ মুহূর্তের nutation (≈ +১৬.৭৭″) বাদ দিয়ে মধ্য অয়নাংশ = ২৩.২৪৫৫২৪৭৪৩° (Swiss Ephemeris-এর SE_SIDM_LAHIRI-র সমতুল্য সংজ্ঞা)।
/// পরবর্তী পরিবর্তন: IAU 2006 (Capitaine et al. 2003) general precession in longitude p_A।
/// </summary>
public static class LahiriAyanamsa
{
    private const double MeanAtEpochDeg = 23.250182778 - 0.004658035;
    private const double EpochDaysFromJ2000 = 2435553.5 - 2451545.0;

    /// <param name="ttDaysSinceJ2000">Terrestrial Time, J2000 থেকে দিন।</param>
    public static double MeanDegrees(double ttDaysSinceJ2000)
    {
        var t = ttDaysSinceJ2000 / 36525.0;
        var t0 = EpochDaysFromJ2000 / 36525.0;
        return MeanAtEpochDeg + (GeneralPrecessionArcsec(t) - GeneralPrecessionArcsec(t0)) / 3600.0;
    }

    public static double TrueDegrees(double ttDaysSinceJ2000, double nutationLongitudeDeg) =>
        MeanDegrees(ttDaysSinceJ2000) + nutationLongitudeDeg;

    /// <summary>IAU 2006 p_A (arcsec), T = Julian centuries TT since J2000.</summary>
    public static double GeneralPrecessionArcsec(double t) =>
        t * (5028.796195 + t * (1.1054348 + t * (0.00007964 + t * (-0.000023857 + t * -0.0000000383))));
}
