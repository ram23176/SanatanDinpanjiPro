using SanatanDinpanjiPro.Core.Models;
using SanatanDinpanjiPro.Infrastructure.Geo;

namespace IntegrationTests;

/// <summary>
/// অফলাইন অবস্থান-তালিকা (GeoNames)। প্রত্যাশিত স্থানাঙ্ক স্বাধীন উৎস (Survey of India / সরকারি মান,
/// প্রায় ০.০৫° সহনশীলতা) থেকে — তালিকার ডেটা নিজের সঙ্গে মিলিয়ে নয়।
/// </summary>
public sealed class GazetteerTests
{
    private static readonly Lazy<GeoNamesGazetteer> Shared = new(() =>
    {
        var g = new GeoNamesGazetteer();
        g.LoadAsync().GetAwaiter().GetResult();
        return g;
    });

    private static GeoNamesGazetteer G => Shared.Value;

    [Fact]
    public void Loads_WithAttributionAndCoverage()
    {
        Assert.True(G.IsLoaded);
        Assert.Contains("GeoNames", G.SourceAttribution);
        Assert.Contains("CC BY 4.0", G.SourceAttribution);
        Assert.Equal("IN", G.Countries[0].Code);
        Assert.Equal("BD", G.Countries[1].Code);
        Assert.Equal("ভারত", G.Countries[0].NameBn);
        Assert.Equal("বাংলাদেশ", G.Countries[1].NameBn);
        Assert.True(G.Places("IN").Count > 5000);
        Assert.True(G.Places("BD").Count > 200);
        Assert.Contains("Asia/Kolkata", G.TimeZoneIds);
        Assert.Contains("Asia/Dhaka", G.TimeZoneIds);
    }

    [Theory]
    // নাম, বাংলা, রাজ্য/বিভাগ, প্রত্যাশিত অক্ষাংশ, দ্রাঘিমাংশ, Time Zone
    [InlineData("Kolkata", "কলকাতা", "IN.28", 22.57, 88.36, "Asia/Kolkata")]
    [InlineData("Navadwip", "নবদ্বীপ", "IN.28", 23.41, 88.37, "Asia/Kolkata")]
    [InlineData("Siliguri", "শিলিগুড়ি", "IN.28", 26.71, 88.43, "Asia/Kolkata")]
    [InlineData("Puri", "পুরী", "IN.21", 19.81, 85.83, "Asia/Kolkata")]
    [InlineData("Varanasi", "বারাণসী", "IN.36", 25.32, 83.01, "Asia/Kolkata")]
    [InlineData("Agartala", "আগরতলা", "IN.26", 23.84, 91.28, "Asia/Kolkata")]
    [InlineData("Dhaka", "ঢাকা", "BD.81", 23.71, 90.41, "Asia/Dhaka")]
    [InlineData("Sylhet", "সিলেট", "BD.86", 24.90, 91.87, "Asia/Dhaka")]
    public void KnownPlaces_HaveCorrectCoordinatesAndNames(string en, string bn, string admin1, double lat, double lon, string tz)
    {
        var p = G.Places(admin1[..2], admin1).FirstOrDefault(x => x.NameEn == en);
        Assert.NotNull(p);
        Assert.Equal(bn, p.NameBn);
        Assert.Equal(tz, p.TimeZoneId);
        Assert.InRange(p.Latitude, lat - 0.05, lat + 0.05);
        Assert.InRange(p.Longitude, lon - 0.05, lon + 0.05);
        Assert.InRange(p.ElevationMeters, -50, 3000);
    }

    [Fact]
    public void Cascade_WestBengal_StatesDistrictsPlaces()
    {
        var wb = G.States("IN").Single(s => s.Key == "IN.28");
        Assert.Equal("পশ্চিমবঙ্গ", wb.NameBn);
        var districts = G.Districts("IN.28");
        Assert.True(districts.Count >= 20, $"WB districts: {districts.Count}");
        Assert.Contains(districts, d => d.NameBn == "নদিয়া");
        Assert.Contains(districts, d => d.NameBn == "উত্তর ২৪ পরগনা");
        Assert.All(districts, d => Assert.DoesNotContain("জেলা", d.NameBn));

        var nadia = districts.Single(d => d.NameBn == "নদিয়া");
        var places = G.Places("IN", "IN.28", nadia.Key);
        Assert.Contains(places, p => p.NameEn == "Navadwip");
        Assert.True(places.Zip(places.Skip(1)).All(t => t.First.Population >= t.Second.Population)); // বড় শহর আগে
    }

    [Fact]
    public void BangladeshDivisions_AllHaveBengaliNames()
    {
        var divisions = G.States("BD");
        Assert.Equal(8, divisions.Count);
        Assert.All(divisions, d => Assert.False(string.IsNullOrEmpty(d.NameBn), d.NameEn));
    }

    [Theory]
    [InlineData("নবদ্বীপ", "Navadwip")]
    [InlineData("navad", "Navadwip")]
    [InlineData("NAVADWĪP", "Navadwip")]
    [InlineData("কলকা", "Kolkata")]
    [InlineData("dhaka", "Dhaka")]
    public void Search_FindsByBengaliOrEnglish(string query, string expectedEn)
    {
        var r = G.Search(query);
        Assert.NotEmpty(r);
        Assert.Equal(expectedEn, r[0].NameEn);
    }

    [Fact]
    public void Search_EmptyOrUnknown_ReturnsNothing()
    {
        Assert.Empty(G.Search("   "));
        Assert.Empty(G.Search("zzzxqqq"));
    }

    [Fact]
    public void Nearest_FindsTownWithinFewKm()
    {
        // নবদ্বীপ ঘাটের কাছের একটি বিন্দু
        var n = G.Nearest(23.405, 88.365);
        Assert.NotNull(n);
        Assert.Equal("Navadwip", n.Value.Place.NameEn);
        Assert.True(n.Value.DistanceKm < 3);
    }

    [Fact]
    public void ToPlaceInfo_FillsHierarchyAndIsUsableForPanchang()
    {
        var p = G.Places("IN", "IN.28").First(x => x.NameEn == "Navadwip");
        var info = G.ToPlaceInfo(p);
        Assert.Equal("ভারত", info.CountryBn);
        Assert.Equal("পশ্চিমবঙ্গ", info.StateBn);
        Assert.Equal("নদিয়া", info.DistrictBn);
        Assert.Equal("নবদ্বীপ", info.NameBn);
        Assert.False(info.IsCustom);
        var geo = info.ToGeoLocation();
        Assert.Equal(TimeSpan.FromHours(5.5), geo.TimeZone.BaseUtcOffset);
    }

    [Fact]
    public void KolkataDefault_MatchesGazetteerEntry()
    {
        var k = G.Place(PlaceInfo.Kolkata.GeoNameId!.Value);
        Assert.NotNull(k);
        Assert.Equal("Kolkata", k.NameEn);
        Assert.True(GeoNamesGazetteer.HaversineKm(k.Latitude, k.Longitude, PlaceInfo.Kolkata.Latitude, PlaceInfo.Kolkata.Longitude) < 2);
    }
}
