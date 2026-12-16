using CosineKitty;

namespace SanatanDinpanjiPro.Calendar.Astronomy;

/// <summary>উদয়-অস্ত গণনা: উপরের প্রান্ত, ৩৪′ প্রতিসরণ (USNO ও প্রচলিত দৃক পঞ্জিকার মান)।</summary>
public static class RiseSet
{
    public static DateTime? Find(bool sun, bool rise, double latitude, double longitude, double elevationMeters, DateTime fromUtc, double limitDays = 1.0)
    {
        var observer = new Observer(latitude, longitude, elevationMeters);
        var t = CosineKitty.Astronomy.SearchRiseSet(
            sun ? Body.Sun : Body.Moon, observer, rise ? Direction.Rise : Direction.Set,
            SkyPositions.ToAstroTime(fromUtc), limitDays);
        return t is null ? null : SkyPositions.ToUtc(t);
    }
}
