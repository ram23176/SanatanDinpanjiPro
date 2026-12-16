namespace SanatanDinpanjiPro.Core.Models;

/// <summary>পঞ্জিকা গণনাপদ্ধতি।</summary>
public enum CalculationMethod
{
    /// <summary>দৃকসিদ্ধান্ত — আধুনিক জ্যোতির্বিজ্ঞান + লাহিড়ী অয়নাংশ (ডিফল্ট)।</summary>
    DrikLahiri = 0,

    /// <summary>ঐতিহ্যবাহী সূর্যসিদ্ধান্ত — পরীক্ষামূলক, যাচাই সম্পূর্ণ না হওয়া পর্যন্ত।</summary>
    SuryaSiddhantaExperimental = 1,
}

/// <summary>তারিখ দেখানোর ক্যালেন্ডার পদ্ধতি।</summary>
public enum CalendarSystemKind
{
    WestBengalBengali = 0,
    Gregorian = 1,
    Saka = 2,
    VikramSamvat = 3,
    BangladeshRevised = 4,
}

public enum Paksha
{
    Shukla = 0,
    Krishna = 1,
}

public enum RiseSetKind
{
    Sunrise,
    Sunset,
    Moonrise,
    Moonset,
}
