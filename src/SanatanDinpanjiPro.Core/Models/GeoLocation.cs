namespace SanatanDinpanjiPro.Core.Models;

/// <summary>
/// পঞ্জিকা গণনার জন্য ভৌগোলিক অবস্থান। TimeZoneId IANA (যেমন "Asia/Kolkata") অথবা Windows ID হতে পারে।
/// </summary>
public sealed record GeoLocation
{
    public GeoLocation(string nameBn, string nameEn, double latitude, double longitude, double elevationMeters, string timeZoneId)
    {
        if (double.IsNaN(latitude) || latitude < -90 || latitude > 90)
            throw new ArgumentOutOfRangeException(nameof(latitude), "Latitude must be between -90 and 90.");
        if (double.IsNaN(longitude) || longitude < -180 || longitude > 180)
            throw new ArgumentOutOfRangeException(nameof(longitude), "Longitude must be between -180 and 180.");
        if (elevationMeters < -500 || elevationMeters > 9000)
            throw new ArgumentOutOfRangeException(nameof(elevationMeters));
        ArgumentException.ThrowIfNullOrWhiteSpace(timeZoneId);

        NameBn = nameBn;
        NameEn = nameEn;
        Latitude = latitude;
        Longitude = longitude;
        ElevationMeters = elevationMeters;
        TimeZoneId = timeZoneId;
        TimeZone = ResolveTimeZone(timeZoneId);
    }

    public string NameBn { get; }
    public string NameEn { get; }
    public double Latitude { get; }
    public double Longitude { get; }
    public double ElevationMeters { get; }
    public string TimeZoneId { get; }
    public TimeZoneInfo TimeZone { get; }

    /// <summary>ডিফল্ট অবস্থান: কলকাতা (পশ্চিমবঙ্গের পঞ্জিকার প্রচলিত রেফারেন্স)।</summary>
    public static GeoLocation Kolkata { get; } = new("কলকাতা", "Kolkata", 22.5726, 88.3639, 9, "Asia/Kolkata");

    public static TimeZoneInfo ResolveTimeZone(string id)
    {
        if (TimeZoneInfo.TryFindSystemTimeZoneById(id, out var tz)) return tz;
        if (TimeZoneInfo.TryConvertIanaIdToWindowsId(id, out var winId) && TimeZoneInfo.TryFindSystemTimeZoneById(winId, out tz)) return tz;
        if (TimeZoneInfo.TryConvertWindowsIdToIanaId(id, out var ianaId) && TimeZoneInfo.TryFindSystemTimeZoneById(ianaId, out tz)) return tz;
        throw new TimeZoneNotFoundException($"Unknown time zone '{id}'.");
    }

    public DateTimeOffset ToLocal(DateTime utc) =>
        TimeZoneInfo.ConvertTime(new DateTimeOffset(DateTime.SpecifyKind(utc, DateTimeKind.Utc)), TimeZone);

    /// <summary>স্থানীয় তারিখের মধ্যরাত্রি (00:00) UTC-তে।</summary>
    public DateTime LocalMidnightUtc(DateOnly date)
    {
        var local = date.ToDateTime(TimeOnly.MinValue, DateTimeKind.Unspecified);
        return TimeZoneInfo.ConvertTimeToUtc(local, TimeZone);
    }

    public DateOnly LocalDateOf(DateTime utc) => DateOnly.FromDateTime(ToLocal(utc).DateTime);
}
