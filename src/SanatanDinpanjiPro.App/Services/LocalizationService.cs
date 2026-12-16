using System.ComponentModel;
using System.IO;
using System.Reflection;
using System.Text.Json;
using System.Windows.Data;
using System.Windows.Markup;

namespace SanatanDinpanjiPro.App.Services;

/// <summary>
/// JSON-ভিত্তিক Localization (Localization/bn.json, en.json — Embedded Resource)।
/// ভাষা বদলালে "Item[]" PropertyChanged-এর মাধ্যমে সব Binding তাৎক্ষণিক হালনাগাদ হয়।
/// </summary>
public sealed class LocalizationService : INotifyPropertyChanged
{
    public static LocalizationService Instance { get; } = new();

    private Dictionary<string, string> _strings = new();
    private Dictionary<string, string> _fallback = new();

    private LocalizationService()
    {
        _fallback = LoadStrings("bn");
        SetLanguage("bn");
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    public event EventHandler? LanguageChanged;

    /// <summary>"bn" অথবা "en"।</summary>
    public string Language { get; private set; } = "bn";

    public bool IsBengali => Language == "bn";

    public string this[string key] =>
        _strings.TryGetValue(key, out var v) ? v : _fallback.TryGetValue(key, out var f) ? f : $"[{key}]";

    public void SetLanguage(string language)
    {
        if (language is not ("bn" or "en")) throw new ArgumentOutOfRangeException(nameof(language));
        _strings = language == "bn" ? _fallback : LoadStrings(language);
        Language = language;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Item[]"));
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Language)));
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsBengali)));
        LanguageChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>সব Key-এর তালিকা (Test-এ bn/en সম্পূর্ণতা যাচাইয়ের জন্য)।</summary>
    public static Dictionary<string, string> LoadStrings(string language)
    {
        var asm = Assembly.GetExecutingAssembly();
        var name = asm.GetManifestResourceNames().Single(n => n.EndsWith($"Localization.{language}.json", StringComparison.Ordinal));
        using var s = asm.GetManifestResourceStream(name)!;
        using var r = new StreamReader(s);
        return JsonSerializer.Deserialize<Dictionary<string, string>>(r.ReadToEnd())
               ?? throw new InvalidDataException($"Empty localization file {language}.");
    }

}

/// <summary>XAML: Text="{loc:Tr Nav.Dashboard}"</summary>
[MarkupExtensionReturnType(typeof(object))]
public sealed class TrExtension : MarkupExtension
{
    public TrExtension() { }
    public TrExtension(string key) => Key = key;

    [ConstructorArgument("key")]
    public string Key { get; set; } = string.Empty;

    public override object ProvideValue(IServiceProvider serviceProvider) =>
        new Binding($"[{Key}]") { Source = LocalizationService.Instance, Mode = BindingMode.OneWay }.ProvideValue(serviceProvider);
}
