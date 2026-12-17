namespace SanatanDinpanjiPro.Infrastructure.Data;

/// <summary>AppSettings — Key/Value পছন্দ ও SchemaVersion।</summary>
public sealed class AppSettingEntity
{
    public string Key { get; set; } = "";
    public string Value { get; set; } = "";
    public DateTime UpdatedAt { get; set; }
}

/// <summary>Locations — ব্যবহারকারীর সংরক্ষিত অবস্থান।</summary>
public sealed class LocationEntity
{
    public int Id { get; set; }

    /// <summary>GeoNames জনপদ থেকে হলে তার id; নিজে লেখা স্থানাঙ্ক হলে null।</summary>
    public long? GeoNameId { get; set; }

    public string CountryCode { get; set; } = "";
    public string CountryEn { get; set; } = "";
    public string CountryBn { get; set; } = "";
    public string StateEn { get; set; } = "";
    public string StateBn { get; set; } = "";
    public string DistrictEn { get; set; } = "";
    public string DistrictBn { get; set; } = "";
    public string NameEn { get; set; } = "";
    public string NameBn { get; set; } = "";
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public double ElevationM { get; set; }
    public string TimeZoneId { get; set; } = "";

    /// <summary>অ্যাপের সঙ্গে দেওয়া (ব্যবহারকারী মুছতে পারবে না)। বর্তমানে সব অবস্থান ব্যবহারকারীর।</summary>
    public bool IsBuiltIn { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
