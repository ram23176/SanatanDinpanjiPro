using System.Globalization;
using System.IO.Compression;
using System.Text;
using System.Text.Json;
using SanatanDinpanjiPro.Core.Abstractions;
using SanatanDinpanjiPro.Core.Models;

namespace SanatanDinpanjiPro.Infrastructure.Geo;

/// <summary>
/// অ্যাপের ভেতরে থাকা অফলাইন অবস্থান-তালিকা (gazetteer.json.gz, tools/GazetteerBuilder দিয়ে GeoNames থেকে তৈরি)।
/// কোনো নেটওয়ার্ক ব্যবহার করে না। LoadAsync একবারই পড়ে; বাকি সব পদ্ধতি Thread-safe ও শুধু-পড়া।
/// </summary>
public sealed class GeoNamesGazetteer : IGazetteer
{
    private const string ResourceName = "SanatanDinpanjiPro.Infrastructure.Geo.gazetteer.json.gz";
    private readonly SemaphoreSlim _loadLock = new(1, 1);
    private volatile Data? _data;

    private sealed record Data(
        string Source,
        IReadOnlyList<string> TimeZones,
        IReadOnlyList<GazCountry> Countries,
        Dictionary<string, GazCountry> CountryByCode,
        Dictionary<string, GazRegion> RegionByKey,
        Dictionary<string, List<GazRegion>> StatesByCountry,
        Dictionary<string, List<GazRegion>> DistrictsByState,
        List<GazPlace> Places,
        Dictionary<long, GazPlace> PlaceById,
        string[] SearchKeys);

    public bool IsLoaded => _data is not null;

    public string SourceAttribution => D.Source;

    public IReadOnlyList<GazCountry> Countries => D.Countries;

    public IReadOnlyList<string> TimeZoneIds => D.TimeZones;

    private Data D => _data ?? throw new InvalidOperationException("Gazetteer not loaded. Call LoadAsync first.");

    public async Task LoadAsync(CancellationToken cancellationToken = default)
    {
        if (_data is not null) return;
        await _loadLock.WaitAsync(cancellationToken);
        try
        {
            if (_data is not null) return;
            _data = await Task.Run(() => Parse(cancellationToken), cancellationToken);
        }
        finally
        {
            _loadLock.Release();
        }
    }

    private static Data Parse(CancellationToken ct)
    {
        using var stream = typeof(GeoNamesGazetteer).Assembly.GetManifestResourceStream(ResourceName)
                           ?? throw new InvalidOperationException($"Embedded resource '{ResourceName}' missing.");
        using var gz = new GZipStream(stream, CompressionMode.Decompress);
        using var doc = JsonDocument.Parse(gz);
        var root = doc.RootElement;
        if (root.GetProperty("format").GetString() != "sdp-gazetteer" || root.GetProperty("version").GetInt32() != 1)
            throw new InvalidDataException("Unsupported gazetteer format.");

        var tz = root.GetProperty("timeZones").EnumerateArray().Select(e => e.GetString()!).ToList();
        var countries = root.GetProperty("countries").EnumerateArray()
            .Select(e => new GazCountry(e[0].GetString()!, e[1].GetString()!, e[2].GetString()!)).ToList();

        var regions = new Dictionary<string, GazRegion>(StringComparer.Ordinal);
        var states = new Dictionary<string, List<GazRegion>>(StringComparer.Ordinal);
        var districts = new Dictionary<string, List<GazRegion>>(StringComparer.Ordinal);
        foreach (var e in root.GetProperty("admin1").EnumerateArray())
        {
            var r = new GazRegion(e[0].GetString()!, e[1].GetString()!, e[2].GetString()!);
            regions[r.Key] = r;
            Bucket(states, r.Key[..r.Key.IndexOf('.')]).Add(r);
        }
        foreach (var e in root.GetProperty("admin2").EnumerateArray())
        {
            var r = new GazRegion(e[0].GetString()!, e[1].GetString()!, e[2].GetString()!);
            regions[r.Key] = r;
            Bucket(districts, r.Key[..r.Key.LastIndexOf('.')]).Add(r);
        }

        ct.ThrowIfCancellationRequested();
        var places = new List<GazPlace>(16_000);
        foreach (var e in root.GetProperty("cities").EnumerateArray())
        {
            places.Add(new GazPlace(
                e[0].GetInt64(), e[1].GetString()!, e[2].GetString()!, e[3].GetString()!, e[4].GetString()!, e[5].GetString()!,
                e[6].GetDouble(), e[7].GetDouble(), e[8].GetInt32(), tz[e[9].GetInt32()], e[10].GetInt64()));
        }
        places.Sort((a, b) => b.Population.CompareTo(a.Population)); // বড় শহর আগে

        // সাজানো: বাংলা নাম থাকলে বাংলা বর্ণানুক্রমে নয়, ইংরেজি নামে — দুই ভাষায় একই ক্রম থাকে
        foreach (var list in states.Values.Concat(districts.Values)) list.Sort((a, b) => string.CompareOrdinal(a.NameEn, b.NameEn));

        return new Data(
            root.GetProperty("source").GetString()!,
            tz,
            countries,
            countries.ToDictionary(c => c.Code, StringComparer.Ordinal),
            regions,
            states,
            districts,
            places,
            places.ToDictionary(p => p.GeoNameId),
            places.Select(p => SearchKey(p.NameEn) + "|" + SearchKey(p.NameBn)).ToArray());

        static List<GazRegion> Bucket(Dictionary<string, List<GazRegion>> d, string key) =>
            d.TryGetValue(key, out var l) ? l : d[key] = [];
    }

    public GazCountry? Country(string code) => D.CountryByCode.GetValueOrDefault(code);

    public GazRegion? Region(string key) => string.IsNullOrEmpty(key) ? null : D.RegionByKey.GetValueOrDefault(key);

    public IReadOnlyList<GazRegion> States(string countryCode) =>
        D.StatesByCountry.TryGetValue(countryCode, out var l) ? l : [];

    public IReadOnlyList<GazRegion> Districts(string admin1Key) =>
        D.DistrictsByState.TryGetValue(admin1Key, out var l) ? l : [];

    public IReadOnlyList<GazPlace> Places(string countryCode, string? admin1Key = null, string? admin2Key = null) =>
        D.Places.Where(p => p.CountryCode == countryCode
                            && (string.IsNullOrEmpty(admin1Key) || p.Admin1Key == admin1Key)
                            && (string.IsNullOrEmpty(admin2Key) || p.Admin2Key == admin2Key)).ToList();

    public GazPlace? Place(long geoNameId) => D.PlaceById.GetValueOrDefault(geoNameId);

    public IReadOnlyList<GazPlace> Search(string text, string? countryCode = null, int max = 40)
    {
        var q = SearchKey(text);
        if (q.Length == 0) return [];
        var d = D;
        var starts = new List<GazPlace>();
        var contains = new List<GazPlace>();
        for (int i = 0; i < d.Places.Count; i++)
        {
            var p = d.Places[i];
            if (countryCode is not null && p.CountryCode != countryCode) continue;
            var key = d.SearchKeys[i];
            var idx = key.IndexOf(q, StringComparison.Ordinal);
            if (idx < 0) continue;
            // নামের শুরুতে (ইংরেজি বা বাংলা অংশের) মিল আগে
            var atStart = idx == 0 || key[idx - 1] is '|' or ' ' or '-';
            (atStart ? starts : contains).Add(p);
            if (starts.Count >= max) break;
        }
        return starts.Concat(contains).Take(max).ToList(); // উভয় তালিকা আগে থেকেই জনসংখ্যা অনুযায়ী সাজানো
    }

    public (GazPlace Place, double DistanceKm)? Nearest(double latitude, double longitude)
    {
        GazPlace? best = null;
        var bestKm = double.MaxValue;
        foreach (var p in D.Places)
        {
            var km = HaversineKm(latitude, longitude, p.Latitude, p.Longitude);
            if (km < bestKm) { bestKm = km; best = p; }
        }
        return best is null ? null : (best, bestKm);
    }

    public PlaceInfo ToPlaceInfo(GazPlace place)
    {
        var country = Country(place.CountryCode);
        var state = Region(place.Admin1Key);
        var district = Region(place.Admin2Key);
        return new PlaceInfo
        {
            GeoNameId = place.GeoNameId,
            CountryCode = place.CountryCode,
            CountryEn = country?.NameEn ?? place.CountryCode,
            CountryBn = country?.NameBn ?? "",
            StateEn = state?.NameEn ?? "",
            StateBn = state?.NameBn ?? "",
            DistrictEn = district?.NameEn ?? "",
            DistrictBn = district?.NameBn ?? "",
            NameEn = place.NameEn,
            NameBn = place.NameBn,
            Latitude = place.Latitude,
            Longitude = place.Longitude,
            ElevationMeters = place.ElevationMeters,
            TimeZoneId = place.TimeZoneId,
        };
    }

    public static double HaversineKm(double lat1, double lon1, double lat2, double lon2)
    {
        const double R = 6371.0088;
        var dLat = (lat2 - lat1) * Math.PI / 180;
        var dLon = (lon2 - lon1) * Math.PI / 180;
        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(lat1 * Math.PI / 180) * Math.Cos(lat2 * Math.PI / 180) * Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
        return 2 * R * Math.Asin(Math.Min(1, Math.Sqrt(a)));
    }

    /// <summary>খোঁজের জন্য স্বাভাবিকীকরণ: ছোট হাতের অক্ষর, ল্যাটিন diacritic বাদ, বাংলা NFC।</summary>
    public static string SearchKey(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return "";
        var decomposed = text.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(decomposed.Length);
        foreach (var ch in decomposed)
        {
            // শুধু ল্যাটিন অক্ষরের উপরের চিহ্ন (ā, ī) বাদ; বাংলার নুক্তা/হসন্ত ইত্যাদি রাখা হয়
            if (CharUnicodeInfo.GetUnicodeCategory(ch) == UnicodeCategory.NonSpacingMark && ch < 'ऀ') continue;
            sb.Append(ch);
        }
        return sb.ToString().Normalize(NormalizationForm.FormC);
    }
}
