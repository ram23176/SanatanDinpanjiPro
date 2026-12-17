using System.Text.Json;
using System.Text.RegularExpressions;

namespace UnitTests;

/// <summary>
/// Phase 2: থিম ও Localization-এর উৎস ফাইলগুলো পরস্পরের সঙ্গে সামঞ্জস্যপূর্ণ কি না তা যাচাই করে।
/// WPF লোড না করেই, সরাসরি রিপোজিটরির XAML/JSON/C# ফাইল পড়ে — তাই যেকোনো মেশিনে দ্রুত চলে।
/// </summary>
public partial class UiResourceConsistencyTests
{
    private static readonly string AppDir = Path.Combine(FindRepoRoot(), "src", "SanatanDinpanjiPro.App");

    private static string FindRepoRoot()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
            if (File.Exists(Path.Combine(dir.FullName, "SanatanDinpanjiPro.sln"))) return dir.FullName;
        throw new InvalidOperationException("SanatanDinpanjiPro.sln পাওয়া যায়নি।");
    }

    private static Dictionary<string, string> LoadStrings(string lang)
    {
        var json = File.ReadAllText(Path.Combine(AppDir, "Localization", $"{lang}.json"));
        return JsonSerializer.Deserialize<Dictionary<string, string>>(json)
               ?? throw new InvalidOperationException($"{lang}.json খালি।");
    }

    private static IEnumerable<string> SourceFiles(string pattern) =>
        Directory.EnumerateFiles(AppDir, pattern, SearchOption.AllDirectories)
                 .Where(f => !f.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}")
                          && !f.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}"));

    [GeneratedRegex(@"\{loc:Tr\s+(?:Key=)?([A-Za-z0-9_.]+)\s*\}")]
    private static partial Regex TrMarkup();

    // ViewModel-এ Localization Key হিসেবে ব্যবহৃত স্ট্রিং লিটারেল, যেমন "Nav.Dashboard", "Theme.Golden"
    [GeneratedRegex("\"((?:Nav|Theme|Page|Status|Gallery|Window|Common|Brand|App|Setup|Splash|Startup)\\.[A-Za-z0-9_.]+)\"")]
    private static partial Regex KeyLiteral();

    [GeneratedRegex("x:Key=\"([^\"]+)\"")]
    private static partial Regex XKey();

    [GeneratedRegex(@"\{(?:DynamicResource|StaticResource)\s+([A-Za-z0-9_.]+)\s*\}")]
    private static partial Regex ResourceRef();

    [Fact]
    public void BengaliAndEnglish_HaveSameKeys_AndNoEmptyValues()
    {
        var bn = LoadStrings("bn");
        var en = LoadStrings("en");

        Assert.Empty(bn.Keys.Except(en.Keys));   // bn-এ আছে, en-এ নেই
        Assert.Empty(en.Keys.Except(bn.Keys));   // en-এ আছে, bn-এ নেই
        Assert.Empty(bn.Where(kv => string.IsNullOrWhiteSpace(kv.Value)).Select(kv => kv.Key));
        Assert.Empty(en.Where(kv => string.IsNullOrWhiteSpace(kv.Value)).Select(kv => kv.Key));
    }

    [Fact]
    public void EveryLocalizationKeyUsedInSource_Exists()
    {
        var bn = LoadStrings("bn");
        var used = SourceFiles("*.xaml").SelectMany(f => TrMarkup().Matches(File.ReadAllText(f)).Select(m => (f, key: m.Groups[1].Value)))
            .Concat(SourceFiles("*.cs").SelectMany(f => KeyLiteral().Matches(File.ReadAllText(f)).Select(m => (f, key: m.Groups[1].Value))))
            .ToList();

        Assert.NotEmpty(used);
        var missing = used.Where(u => !bn.ContainsKey(u.key)).Select(u => $"{Path.GetFileName(u.f)}: {u.key}").Distinct().ToList();
        Assert.True(missing.Count == 0, "অনুপস্থিত Localization Key:\n" + string.Join("\n", missing));
    }

    [Fact]
    public void DynamicallyBuiltKeys_Exist()
    {
        // SplashViewModel: L[$"Splash.Stage.{stage}"], FirstRunViewModel: L[$"Setup.Step{Step}.Title"]
        var bn = LoadStrings("bn");
        var pipeline = File.ReadAllText(Path.Combine(AppDir, "Bootstrapping", "StartupPipeline.cs"));
        var enumBody = Regex.Match(pipeline, @"enum StartupStage\s*\{([^}]*)\}").Groups[1].Value;
        var stages = Regex.Matches(enumBody, @"[A-Za-z]+").Select(m => m.Value).ToList();
        Assert.NotEmpty(stages);

        var expected = stages.Select(s => $"Splash.Stage.{s}")
                             .Concat(Enumerable.Range(1, 3).Select(n => $"Setup.Step{n}.Title"));
        var missing = expected.Where(k => !bn.ContainsKey(k)).ToList();
        Assert.True(missing.Count == 0, "অনুপস্থিত: " + string.Join(", ", missing));
    }

    [Fact]
    public void AllPalettes_DefineIdenticalKeys()
    {
        var palettes = Directory.GetFiles(Path.Combine(AppDir, "Themes"), "Palette.*.xaml");
        Assert.Equal(5, palettes.Length); // Golden, Saffron, Cream, Maroon, Dark

        var keySets = palettes.ToDictionary(p => Path.GetFileName(p)!,
            p => XKey().Matches(File.ReadAllText(p)).Select(m => m.Groups[1].Value).ToHashSet());
        var reference = keySets["Palette.Golden.xaml"];
        Assert.NotEmpty(reference);

        foreach (var (name, keys) in keySets)
        {
            Assert.True(keys.SetEquals(reference),
                $"{name}: অতিরিক্ত [{string.Join(", ", keys.Except(reference))}] অনুপস্থিত [{string.Join(", ", reference.Except(keys))}]");
        }
    }

    [Fact]
    public void EveryResourceReferencedInXaml_IsDefined()
    {
        var xamlFiles = SourceFiles("*.xaml").ToList();
        var defined = xamlFiles.SelectMany(f => XKey().Matches(File.ReadAllText(f)).Select(m => m.Groups[1].Value)).ToHashSet();
        var missing = xamlFiles
            .SelectMany(f => ResourceRef().Matches(File.ReadAllText(f)).Select(m => (f, key: m.Groups[1].Value)))
            .Where(r => !defined.Contains(r.key))
            .Select(r => $"{Path.GetFileName(r.f)}: {r.key}").Distinct().ToList();

        Assert.True(missing.Count == 0, "সংজ্ঞাহীন Resource:\n" + string.Join("\n", missing));
    }

    [Fact]
    public void NavigationIcons_AreDefinedInIconDictionary()
    {
        var icons = XKey().Matches(File.ReadAllText(Path.Combine(AppDir, "Themes", "Icons.xaml")))
                          .Select(m => m.Groups[1].Value).ToHashSet();
        var shell = File.ReadAllText(Path.Combine(AppDir, "ViewModels", "ShellViewModel.cs"));
        var used = Regex.Matches(shell, "\"(Icon\\.[A-Za-z]+)\"").Select(m => m.Groups[1].Value).Distinct().ToList();

        Assert.Equal(14, Regex.Matches(shell, "new\\(\"[a-z]+\", \"Nav\\.").Count); // ১৪টি মেনু
        var missing = used.Where(i => !icons.Contains(i)).ToList();
        Assert.True(missing.Count == 0, "Icons.xaml-এ নেই: " + string.Join(", ", missing));
    }
}
