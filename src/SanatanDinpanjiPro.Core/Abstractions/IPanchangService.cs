using SanatanDinpanjiPro.Core.Models;

namespace SanatanDinpanjiPro.Core.Abstractions;

/// <summary>পঞ্জিকা গণনার মূল Facade। সব পদ্ধতি Thread-safe।</summary>
public interface IPanchangService
{
    /// <summary>এই Engine যে বছরসীমায় যাচাইকৃত (ব্যবহারকারীকে দেখানো হয়)।</summary>
    (int MinYear, int MaxYear) SupportedGregorianYears { get; }

    string EngineDescriptionBn { get; }

    DailyPanchang GetDailyPanchang(DateOnly date, GeoLocation location, CalculationMethod method = CalculationMethod.DrikLahiri);

    BengaliDate GetBengaliDate(DateOnly date, GeoLocation location);

    /// <summary>বাংলা তারিখ থেকে ইংরেজি তারিখ।</summary>
    DateOnly FromBengaliDate(int year, int month, int day, GeoLocation location);

    /// <summary>নির্দিষ্ট বছরের সব সংক্রান্তি (সূর্যের নিরয়ন রাশি-প্রবেশ)।</summary>
    IReadOnlyList<(int Rashi, DateTime Utc)> GetSankrantis(int gregorianYear);

    IReadOnlyList<(DateTime Utc, bool IsFullMoon)> GetNewAndFullMoons(DateTime fromUtc, DateTime toUtc);

    IReadOnlyList<SolarEclipseInfo> GetSolarEclipses(int gregorianYear, GeoLocation location);

    IReadOnlyList<LunarEclipseInfo> GetLunarEclipses(int gregorianYear);
}
