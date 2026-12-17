namespace SanatanDinpanjiPro.Core.Models;

/// <summary>অফলাইন অবস্থান-তালিকার একটি দেশ।</summary>
public sealed record GazCountry(string Code, string NameEn, string NameBn)
{
    public string Display(bool bengali) => bengali && NameBn.Length > 0 && NameBn != NameEn ? $"{NameBn} ({NameEn})" : NameEn;
}

/// <summary>রাজ্য/বিভাগ (admin1) অথবা জেলা (admin2)। Key যেমন "IN.28" বা "IN.28.342"।</summary>
public sealed record GazRegion(string Key, string NameEn, string NameBn)
{
    public string Display(bool bengali) => bengali && NameBn.Length > 0 ? NameBn : NameEn;
}

/// <summary>অফলাইন অবস্থান-তালিকার একটি জনপদ (GeoNames)।</summary>
public sealed record GazPlace(
    long GeoNameId,
    string NameEn,
    string NameBn,
    string CountryCode,
    string Admin1Key,
    string Admin2Key,
    double Latitude,
    double Longitude,
    double ElevationMeters,
    string TimeZoneId,
    long Population)
{
    public string Display(bool bengali) => bengali && NameBn.Length > 0 ? NameBn : NameEn;
}

/// <summary>
/// ব্যবহারকারীর নির্বাচিত (সংরক্ষিত) অবস্থান — তালিকা থেকে অথবা নিজে লেখা স্থানাঙ্ক।
/// নাম না থাকলে খালি স্ট্রিং; বাংলা নাম না থাকলে ইংরেজি দেখানো হয়।
/// </summary>
public sealed record PlaceInfo
{
    public long? GeoNameId { get; init; }
    public string CountryCode { get; init; } = "";
    public string CountryEn { get; init; } = "";
    public string CountryBn { get; init; } = "";
    public string StateEn { get; init; } = "";
    public string StateBn { get; init; } = "";
    public string DistrictEn { get; init; } = "";
    public string DistrictBn { get; init; } = "";
    public string NameEn { get; init; } = "";
    public string NameBn { get; init; } = "";
    public double Latitude { get; init; }
    public double Longitude { get; init; }
    public double ElevationMeters { get; init; }
    public string TimeZoneId { get; init; } = "Asia/Kolkata";

    /// <summary>নিজে লেখা স্থানাঙ্ক হলে true (তালিকা থেকে নয়)।</summary>
    public bool IsCustom => GeoNameId is null;

    public string Name(bool bengali) => bengali && NameBn.Length > 0 ? NameBn : NameEn.Length > 0 ? NameEn : NameBn;

    /// <summary>পঞ্জিকা গণনার জন্য। অবৈধ স্থানাঙ্ক বা Time Zone হলে Exception।</summary>
    public GeoLocation ToGeoLocation() =>
        new(NameBn.Length > 0 ? NameBn : NameEn, NameEn.Length > 0 ? NameEn : NameBn, Latitude, Longitude, ElevationMeters, TimeZoneId);

    /// <summary>
    /// ডিফল্ট: কলকাতা (GeoNames 1275004), পশ্চিমবঙ্গের পঞ্জিকার প্রচলিত রেফারেন্স।
    /// স্থানাঙ্ক <see cref="GeoLocation.Kolkata"/>-এর সঙ্গে একই রাখা হয়েছে, যাতে আগের যাচাইকৃত ফলাফল বদলায় না।
    /// </summary>
    public static PlaceInfo Kolkata { get; } = new()
    {
        GeoNameId = 1275004,
        CountryCode = "IN", CountryEn = "India", CountryBn = "ভারত",
        StateEn = "West Bengal", StateBn = "পশ্চিমবঙ্গ",
        DistrictEn = "Kolkata", DistrictBn = "কলকাতা",
        NameEn = "Kolkata", NameBn = "কলকাতা",
        Latitude = GeoLocation.Kolkata.Latitude,
        Longitude = GeoLocation.Kolkata.Longitude,
        ElevationMeters = GeoLocation.Kolkata.ElevationMeters,
        TimeZoneId = "Asia/Kolkata",
    };
}
