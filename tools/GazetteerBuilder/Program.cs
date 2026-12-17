// GeoNames ডাম্প থেকে অফলাইন অবস্থান-তালিকা (gazetteer.json.gz) তৈরি।
//
// ব্যবহার:
//   dotnet run --project tools/GazetteerBuilder -- <raw-dir> <output.json.gz>
//
// <raw-dir>-এ থাকতে হবে (https://download.geonames.org/export/dump/ থেকে):
//   cities1000/cities1000.txt, cities5000/cities5000.txt, admin1CodesASCII.txt, admin2Codes.txt,
//   countryInfo.txt, alt-IN/IN.txt, alt-BD/BD.txt  (alternatenames/IN.zip, BD.zip)
//
// নির্বাচনের নিয়ম:
//   বাংলাদেশ এবং ভারতের পশ্চিমবঙ্গ, ত্রিপুরা, অসম — ১০০০+ জনসংখ্যার জনপদ
//   ভারতের বাকি অংশ, নেপাল, ভুটান, শ্রীলঙ্কা — ৫০০০+
//   অন্যান্য দেশ — ১,০০,০০০+ এবং প্রতিটি দেশের রাজধানী
// বাংলা নাম: GeoNames alternate names (isolanguage = "bn") — অনুমান করে লেখা নয়।

using System.Globalization;
using System.IO.Compression;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;

if (args.Length != 2)
{
    Console.Error.WriteLine("usage: GazetteerBuilder <raw-dir> <output.json.gz>");
    return 1;
}
var raw = args[0];
var output = args[1];
var inv = CultureInfo.InvariantCulture;

IEnumerable<string[]> Tsv(string relPath) =>
    File.ReadLines(Path.Combine(raw, relPath), Encoding.UTF8)
        .Where(l => l.Length > 0 && l[0] != '#')
        .Select(l => l.Split('\t'));

// ---------- বাংলা নাম (geonameid → নাম) ----------
var bnNames = new Dictionary<long, (string Name, int Score)>();
foreach (var file in new[] { "alt-IN/IN.txt", "alt-BD/BD.txt" })
{
    foreach (var f in Tsv(file))
    {
        // alternateNameId, geonameid, isolanguage, name, isPreferred, isShort, isColloquial, isHistoric, from, to
        if (f.Length < 4 || f[2] != "bn") continue;
        if (f.Length > 6 && f[6] == "1") continue; // কথ্য
        if (f.Length > 7 && f[7] == "1") continue; // ঐতিহাসিক
        var name = f[3].Trim().Normalize(NormalizationForm.FormC);
        if (name.Length == 0 || !name.Any(ch => ch is >= 'ঀ' and <= '৿')) continue;
        var score = (f.Length > 4 && f[4] == "1" ? 2 : 0) + (f.Length > 5 && f[5] == "1" ? 1 : 0);
        var id = long.Parse(f[1], inv);
        if (!bnNames.TryGetValue(id, out var cur) || score > cur.Score) bnNames[id] = (name, score);
    }
}
// GeoNames-এর বাংলা নামে "জেলা"/"বিভাগ" প্রত্যয় ও বিচ্ছিন্ন উদ্ধৃতিচিহ্ন থাকে — তালিকায় সামঞ্জস্যের জন্য বাদ
static string Clean(string s)
{
    s = s.Trim().Trim('’', '\'', '"', '‘', '“', '”').Trim();
    foreach (var suffix in new[] { " পার্বত্য জেলা", " জেলা", " বিভাগ" })
        if (s.EndsWith(suffix, StringComparison.Ordinal)) s = s[..^suffix.Length];
    return s.Normalize(NormalizationForm.FormC);
}
string? Bn(long id) => bnNames.TryGetValue(id, out var v) ? Clean(v.Name) : null;

// ---------- সম্পাদিত সংযোজন (bn-supplement.tsv) ----------
var supA1 = new Dictionary<string, string>();
var supA2 = new Dictionary<string, string>();
var supCity = new Dictionary<(string Scope, string Ascii), string>();
var supUsed = new HashSet<string>();
foreach (var line in File.ReadLines(Path.Combine(AppContext.BaseDirectory, "bn-supplement.tsv"), Encoding.UTF8))
{
    if (line.Length == 0 || line[0] == '#') continue;
    var p = line.Split('\t');
    switch (p[0])
    {
        case "A1": supA1[p[1]] = p[2].Normalize(NormalizationForm.FormC); break;
        case "A2": supA2[p[1]] = p[2].Normalize(NormalizationForm.FormC); break;
        case "C": supCity[(p[1], p[2])] = p[3].Normalize(NormalizationForm.FormC); break;
        default: throw new FormatException($"bn-supplement.tsv: অজানা সারি '{line}'");
    }
}

// ---------- দেশ ----------
// GeoNames-এ শুধু ভারত ও বাংলাদেশের bn নাম ডাউনলোড করা হয়; বাকি প্রচলিত বাংলা নাম এখানে (অজানা হলে ইংরেজি)।
var countryBn = new Dictionary<string, string>
{
    ["NP"] = "নেপাল", ["BT"] = "ভুটান", ["LK"] = "শ্রীলঙ্কা", ["MM"] = "মিয়ানমার", ["PK"] = "পাকিস্তান",
    ["US"] = "মার্কিন যুক্তরাষ্ট্র", ["GB"] = "যুক্তরাজ্য", ["CA"] = "কানাডা", ["AU"] = "অস্ট্রেলিয়া",
    ["NZ"] = "নিউজিল্যান্ড", ["SG"] = "সিঙ্গাপুর", ["MY"] = "মালয়েশিয়া", ["AE"] = "সংযুক্ত আরব আমিরাত",
    ["SA"] = "সৌদি আরব", ["QA"] = "কাতার", ["KW"] = "কুয়েত", ["OM"] = "ওমান", ["BH"] = "বাহরাইন",
    ["DE"] = "জার্মানি", ["FR"] = "ফ্রান্স", ["IT"] = "ইতালি", ["NL"] = "নেদারল্যান্ডস", ["JP"] = "জাপান",
    ["CN"] = "চীন", ["ID"] = "ইন্দোনেশিয়া", ["TH"] = "থাইল্যান্ড", ["MU"] = "মরিশাস", ["FJ"] = "ফিজি",
    ["ZA"] = "দক্ষিণ আফ্রিকা", ["RU"] = "রাশিয়া",
};
var countries = new Dictionary<string, (string En, string Bn, long Id)>();
foreach (var f in Tsv("countryInfo.txt"))
{
    // ISO, ISO3, ISO-Numeric, fips, Country, Capital, Area, Population, Continent, tld, CurrencyCode, CurrencyName, Phone, PostalFormat, PostalRegex, Languages, geonameid, ...
    var iso = f[0];
    var id = long.Parse(f[16], inv);
    var bn = Bn(id) ?? countryBn.GetValueOrDefault(iso) ?? f[4];
    countries[iso] = (f[4], bn, id);
}

// ---------- প্রশাসনিক স্তর ----------
var admin1 = new Dictionary<string, (string En, string? Bn)>();
foreach (var f in Tsv("admin1CodesASCII.txt"))
{
    var bn = supA1.TryGetValue(f[0], out var s) ? s : Bn(long.Parse(f[3], inv));
    if (s is not null) supUsed.Add("A1 " + f[0]);
    admin1[f[0]] = (f[2], bn); // f[2] = asciiname
}
var admin2 = new Dictionary<string, (string En, string? Bn)>();
foreach (var f in Tsv("admin2Codes.txt"))
{
    var bn = supA2.TryGetValue(f[0], out var s) ? s : Bn(long.Parse(f[3], inv));
    if (s is not null) supUsed.Add("A2 " + f[0]);
    admin2[f[0]] = (f[2], bn);
}

// ---------- শহর ----------
var southAsiaDense = new HashSet<string> { "IN.28", "IN.26", "IN.03" }; // পশ্চিমবঙ্গ, ত্রিপুরা, অসম
var southAsia = new HashSet<string> { "IN", "BD", "NP", "BT", "LK" };
var excludedCodes = new HashSet<string> { "PPLX", "PPLH", "PPLQ", "PPLW", "PPLCH" };

bool Wanted(string[] f, bool from1000)
{
    var cc = f[8];
    var a1 = $"{cc}.{f[10]}";
    var pop = long.TryParse(f[14], inv, out var p) ? p : 0;
    var dense = cc == "BD" || southAsiaDense.Contains(a1);
    if (from1000) return dense;
    if (dense) return false; // cities1000 থেকে নেওয়া হয়েছে
    if (southAsia.Contains(cc)) return true;
    return pop >= 100_000 || f[7] == "PPLC";
}

var cities = new Dictionary<long, string[]>();
foreach (var (file, is1000) in new[] { ("cities1000/cities1000.txt", true), ("cities5000/cities5000.txt", false) })
    foreach (var f in Tsv(file))
        if (!excludedCodes.Contains(f[7]) && Wanted(f, is1000))
            cities.TryAdd(long.Parse(f[0], inv), f);

// ---------- লেখা ----------
var timeZones = new List<string>();
int Tz(string id)
{
    var i = timeZones.IndexOf(id);
    if (i >= 0) return i;
    timeZones.Add(id);
    return timeZones.Count - 1;
}

var usedA1 = new HashSet<string>();
var usedA2 = new HashSet<string>();
var cityRows = new List<object[]>();
int bnCityCount = 0;
foreach (var (id, f) in cities.OrderBy(c => c.Value[8]).ThenBy(c => c.Value[10]).ThenBy(c => c.Value[1], StringComparer.Ordinal))
{
    var cc = f[8];
    if (!countries.ContainsKey(cc) || f[17].Length == 0) continue;
    var a1 = $"{cc}.{f[10]}";
    var a2 = f[11].Length > 0 ? $"{a1}.{f[11]}" : "";
    if (admin1.ContainsKey(a1)) usedA1.Add(a1); else a1 = "";
    if (a2.Length > 0 && admin2.ContainsKey(a2)) usedA2.Add(a2); else a2 = "";

    var lat = Math.Round(double.Parse(f[4], inv), 4);
    var lon = Math.Round(double.Parse(f[5], inv), 4);
    // উচ্চতা: GeoNames 'elevation' (মাপা) থাকলে সেটি, নইলে SRTM 'dem'; অজানা (-9999) হলে 0
    var elev = int.TryParse(f[15], inv, out var e) ? e : int.TryParse(f[16], inv, out var d) ? d : 0;
    if (elev < -500 || elev > 9000) elev = 0;
    var pop = long.TryParse(f[14], inv, out var p) ? p : 0;
    var ascii = f[2].Length > 0 ? f[2] : f[1];
    string? bn = null;
    foreach (var scope in new[] { $"{cc}.{f[10]}", cc })
        if (supCity.TryGetValue((scope, ascii), out var s)) { bn = s; supUsed.Add($"C {scope} {ascii}"); break; }
    bn ??= Bn(id);
    if (bn is not null) bnCityCount++;
    cityRows.Add([id, ascii, bn ?? "", cc, a1, a2, lat, lon, elev, Tz(f[17]), pop]);
}

var usedCountries = cityRows.Select(r => (string)r[3]).ToHashSet();
var countryOrder = new[] { "IN", "BD", "NP", "BT", "LK" };
var doc = new Dictionary<string, object>
{
    ["format"] = "sdp-gazetteer",
    ["version"] = 1,
    ["source"] = "GeoNames (https://www.geonames.org), CC BY 4.0 — cities1000/cities5000, admin1/admin2 codes, alternate names (bn)",
    ["generated"] = DateTime.UtcNow.ToString("yyyy-MM-dd", inv),
    ["timeZones"] = timeZones,
    ["countries"] = usedCountries
        .OrderBy(c => Array.IndexOf(countryOrder, c) is var i && i >= 0 ? i : 99)
        .ThenBy(c => countries[c].En, StringComparer.Ordinal)
        .Select(c => new object[] { c, countries[c].En, countries[c].Bn }).ToList(),
    ["admin1"] = usedA1.Order(StringComparer.Ordinal).Select(k => new object[] { k, admin1[k].En, admin1[k].Bn ?? "" }).ToList(),
    ["admin2"] = usedA2.Order(StringComparer.Ordinal).Select(k => new object[] { k, admin2[k].En, admin2[k].Bn ?? "" }).ToList(),
    // [geonameid, nameEn, nameBn, country, admin1Key, admin2Key, lat, lon, elevationM, tzIndex, population]
    ["cities"] = cityRows,
};

Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(output))!);
var json = JsonSerializer.SerializeToUtf8Bytes(doc, new JsonSerializerOptions { Encoder = JavaScriptEncoder.Create(UnicodeRanges.All) });
using (var fs = File.Create(output))
using (var gz = new GZipStream(fs, CompressionLevel.SmallestSize))
    gz.Write(json);

// ---------- পরিসংখ্যান ----------
Console.OutputEncoding = Encoding.UTF8;
Console.WriteLine($"cities: {cityRows.Count} (bn names: {bnCityCount}), countries: {usedCountries.Count}, admin1: {usedA1.Count}, admin2: {usedA2.Count}, tz: {timeZones.Count}");
Console.WriteLine($"json: {json.Length / 1024} KB, gz: {new FileInfo(output).Length / 1024} KB");
foreach (var cc in countryOrder)
    Console.WriteLine($"  {cc} {countries[cc].Bn}: {cityRows.Count(r => (string)r[3] == cc)} cities, bn {cityRows.Count(r => (string)r[3] == cc && ((string)r[2]).Length > 0)}");
var unusedSup = supA1.Keys.Select(k => "A1 " + k).Concat(supA2.Keys.Select(k => "A2 " + k))
    .Concat(supCity.Keys.Select(k => $"C {k.Scope} {k.Ascii}")).Where(k => !supUsed.Contains(k)).ToList();
Console.WriteLine($"supplement: {supUsed.Count} used, {unusedSup.Count} unmatched{(unusedSup.Count > 0 ? ": " + string.Join(" | ", unusedSup) : "")}");
Console.WriteLine("admin1 (IN/BD):");
foreach (var k in usedA1.Where(k => k.StartsWith("IN.") || k.StartsWith("BD.")).Order())
    Console.WriteLine($"  {k} {admin1[k].En} | {admin1[k].Bn}");
Console.WriteLine("admin2 West Bengal:");
foreach (var k in usedA2.Where(k => k.StartsWith("IN.28.")).Order())
    Console.WriteLine($"  {k} {admin2[k].En} | {admin2[k].Bn}");
Console.WriteLine("admin2 BD (first 12):");
foreach (var k in usedA2.Where(k => k.StartsWith("BD.")).Order().Take(12))
    Console.WriteLine($"  {k} {admin2[k].En} | {admin2[k].Bn}");
foreach (var probe in new[] { "Kolkata", "Dhaka", "Navadwip", "Puri", "Siliguri", "Darjiling", "Agartala", "Sylhet", "Haora", "Varanasi" })
{
    var r = cityRows.FirstOrDefault(c => (string)c[1] == probe);
    Console.WriteLine(r is null ? $"  {probe}: (none)" : $"  {probe} | {r[2]} | {r[4]} {r[5]} | {r[6]},{r[7]} elev {r[8]} | {timeZones[(int)r[9]]}");
}
return 0;
