using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SanatanDinpanjiPro.App.Services;
using SanatanDinpanjiPro.Core.Abstractions;
using SanatanDinpanjiPro.Core.Localization;
using SanatanDinpanjiPro.Core.Models;

namespace SanatanDinpanjiPro.App.ViewModels;

/// <summary>ComboBox/ListBox-এর আইটেম: আসল মান + বর্তমান ভাষায় লেখা।</summary>
public sealed record Choice<T>(T Value, string Text)
{
    public override string ToString() => Text;
}

/// <summary>Setup-এর থিম কার্ড (Reference-এ তিনটি: গোল্ডেন, ডার্ক, লাইট)।</summary>
public sealed record SetupThemeOption(AppTheme Theme, string NameKey, string NoteKey, string Sidebar, string Header, string Body, string Accent);

/// <summary>
/// First Run Setup (৩ ধাপ, Reference 06_First_Run_Setup)।
///   ১. ভাষা, পঞ্জিকা, দ্রুত অবস্থান, সময়ের ধরন, শুরু করার অপশন, থিম
///   ২. অবস্থানের বিস্তারিত: দেশ → রাজ্য → জেলা → শহর, খোঁজ, নিজে স্থানাঙ্ক, Time Zone; প্রকৃত পূর্বরূপ
///   ৩. ডিফল্ট ক্যালেন্ডার, উইজেট, বিজ্ঞপ্তি, গণনাপদ্ধতির তথ্য ও সারাংশ
/// "শুরু করুন" চাপলে তবেই সব সংরক্ষিত হয় ও Windows-এ পরিবর্তন (Startup, শর্টকাট) হয়।
/// </summary>
public sealed partial class FirstRunViewModel : ObservableObject
{
    public const int StepCount = 3;
    private static LocalizationService L => LocalizationService.Instance;
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    private readonly IGazetteer _gaz;
    private readonly IPanchangService _panchang;
    private readonly ThemeService _theme;
    private readonly AppState _state;
    private readonly StartupRegistration _startup;
    private readonly DesktopShortcut _shortcut;
    private readonly DeviceLocator _locator;
    private bool _syncing;
    private int _previewVersion;

    public FirstRunViewModel(IGazetteer gazetteer, IPanchangService panchang, ThemeService theme, AppState state,
        StartupRegistration startup, DesktopShortcut shortcut, DeviceLocator locator)
    {
        _gaz = gazetteer;
        _panchang = panchang;
        _theme = theme;
        _state = state;
        _startup = startup;
        _shortcut = shortcut;
        _locator = locator;

        var p = state.Preferences;
        _is24Hour = p.TimeFormat == TimeFormat.Hour24;
        _startWithWindows = p.StartWithWindows;
        _keepRunningInTray = p.KeepRunningInTray;
        // ডিফল্টে বন্ধ: Installer-এ ব্যবহারকারী শর্টকাট না চাইলে এখানে নিজে থেকে তৈরি করা তাঁর সিদ্ধান্তের বিরোধী হবে
        _createDesktopShortcut = false;
        _defaultCalendar = p.DefaultCalendar is CalendarSystemKind.WestBengalBengali or CalendarSystemKind.BangladeshRevised or CalendarSystemKind.Gregorian
            ? p.DefaultCalendar : CalendarSystemKind.WestBengalBengali;
        _desktopWidgetEnabled = p.DesktopWidgetEnabled;
        _alarmNotificationsEnabled = p.AlarmNotificationsEnabled;
        _selectedTheme = ThemeOptions.FirstOrDefault(t => t.Theme.ToString() == p.Theme) ?? ThemeOptions[0];

        TimeZones = new ObservableCollection<Choice<string>>(BuildTimeZones());
        RebuildCountries();
        SelectPlaceInfo(state.Place);

        L.LanguageChanged += OnLanguageChanged;
        RefreshTexts();
    }

    /// <summary>Setup শেষ (true) অথবা বাতিল (false) — Window বন্ধ করার অনুরোধ।</summary>
    public event EventHandler<bool>? CloseRequested;

    /// <summary>বার্তা দেখানোর অনুরোধ (শিরোনাম, লেখা)।</summary>
    public event EventHandler<(string Title, string Message)>? MessageRequested;

    // ===================== ধাপ =====================

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanGoBack), nameof(IsLastStep), nameof(StepDots))]
    [NotifyCanExecuteChangedFor(nameof(BackCommand))]
    private int _step = 1;

    public bool CanGoBack => Step > 1;
    public bool IsLastStep => Step == StepCount;

    /// <summary>নিচের ধাপ-বিন্দু: বর্তমান ধাপ true।</summary>
    public IReadOnlyList<bool> StepDots => Enumerable.Range(1, StepCount).Select(i => i == Step).ToList();

    [ObservableProperty] private string _stepText = "";
    [ObservableProperty] private string _errorText = "";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(NextCommand), nameof(FinishCommand), nameof(BackCommand), nameof(LocateCommand))]
    private bool _isBusy;

    partial void OnStepChanged(int value)
    {
        ErrorText = "";
        RefreshTexts();
        if (value == StepCount) RefreshSummary();
    }

    [RelayCommand(CanExecute = nameof(CanNext))]
    private void Next()
    {
        if (!ValidateLocation()) return;
        if (Step < StepCount) Step++;
    }

    private bool CanNext() => !IsBusy;

    [RelayCommand(CanExecute = nameof(CanBack))]
    private void Back()
    {
        if (Step > 1) Step--;
    }

    private bool CanBack() => Step > 1 && !IsBusy;

    [RelayCommand]
    private void Cancel() => CloseRequested?.Invoke(this, false);

    // ===================== ধাপ ১ =====================

    public bool IsBengali
    {
        get => L.IsBengali;
        set
        {
            if (value == L.IsBengali) return;
            L.SetLanguage(value ? UserPreferences.LanguageBengali : UserPreferences.LanguageEnglish);
            OnPropertyChanged();
            OnPropertyChanged(nameof(IsEnglish));
        }
    }

    public bool IsEnglish
    {
        get => !IsBengali;
        set => IsBengali = !value;
    }

    [ObservableProperty] private bool _is24Hour;
    [ObservableProperty] private bool _startWithWindows;
    [ObservableProperty] private bool _keepRunningInTray;
    [ObservableProperty] private bool _createDesktopShortcut;

    public IReadOnlyList<SetupThemeOption> ThemeOptions { get; } =
    [
        new(AppTheme.Golden, "Setup.Theme.Golden", "Setup.Theme.Golden.Note", "#8E0B0B", "#F7D48A", "#FFF5DC", "#E58A1F"),
        new(AppTheme.Dark, "Setup.Theme.Dark", "Setup.Theme.Dark.Note", "#1A0505", "#5A0A0A", "#2A1D17", "#D4AF37"),
        new(AppTheme.Cream, "Setup.Theme.Light", "Setup.Theme.Light.Note", "#F3DFB4", "#FBEFD5", "#FFFDF8", "#B07A2A"),
    ];

    [ObservableProperty] private SetupThemeOption _selectedTheme;

    partial void OnSelectedThemeChanged(SetupThemeOption value) => _theme.ApplyTheme(value.Theme);

    // ===================== অবস্থান =====================

    public ObservableCollection<Choice<GazCountry>> Countries { get; } = [];
    public ObservableCollection<Choice<GazRegion>> States { get; } = [];
    public ObservableCollection<Choice<GazRegion>> Districts { get; } = [];
    public ObservableCollection<Choice<GazPlace>> Places { get; } = [];

    /// <summary>ধাপ ১-এর দ্রুত তালিকা: নির্বাচিত দেশের সব জনপদ (রাজ্য/জেলা নির্বিশেষে)।</summary>
    public ObservableCollection<Choice<GazPlace>> QuickPlaces { get; } = [];
    public ObservableCollection<Choice<GazPlace>> SearchResults { get; } = [];

    [ObservableProperty] private Choice<GazPlace>? _selectedQuickPlace;

    partial void OnSelectedQuickPlaceChanged(Choice<GazPlace>? value)
    {
        if (_syncing || value is null) return;
        SelectGazPlace(value.Value);
    }

    private void FillQuickPlaces(string? countryCode)
    {
        QuickPlaces.Clear();
        if (countryCode is null) return;
        foreach (var p in _gaz.Places(countryCode)) QuickPlaces.Add(new Choice<GazPlace>(p, PlaceText(p, withCountry: false)));
    }
    public ObservableCollection<Choice<string>> TimeZones { get; }

    [ObservableProperty] private Choice<GazCountry>? _selectedCountry;
    [ObservableProperty] private Choice<GazRegion>? _selectedState;
    [ObservableProperty] private Choice<GazRegion>? _selectedDistrict;
    [ObservableProperty] private Choice<GazPlace>? _selectedPlace;
    [ObservableProperty] private Choice<GazPlace>? _selectedSearchResult;
    [ObservableProperty] private string _searchText = "";
    [ObservableProperty] private bool _hasStates;
    [ObservableProperty] private bool _hasDistricts;

    [ObservableProperty] private bool _isManual;
    [ObservableProperty] private string _manualName = "";
    [ObservableProperty] private string _latitudeText = "";
    [ObservableProperty] private string _longitudeText = "";
    [ObservableProperty] private string _elevationText = "";
    [ObservableProperty] private Choice<string>? _selectedTimeZone;

    [ObservableProperty] private string _locateMessage = "";
    [ObservableProperty] private bool _showLocationSettingsLink;

    /// <summary>বর্তমানে নির্বাচিত বা লেখা অবস্থান; অবৈধ হলে null।</summary>
    public PlaceInfo? CurrentPlace { get; private set; }

    // প্রকৃত পূর্বরূপ (পঞ্জিকা ইঞ্জিন থেকে)
    [ObservableProperty] private string _previewTitle = "";
    [ObservableProperty] private string _previewCoordinates = "";
    [ObservableProperty] private string _previewSunrise = "";
    [ObservableProperty] private string _previewSunset = "";
    [ObservableProperty] private string _previewBengaliDate = "";
    [ObservableProperty] private string _previewTithi = "";
    [ObservableProperty] private string _locationError = "";

    partial void OnSelectedCountryChanged(Choice<GazCountry>? value)
    {
        if (_syncing) return;
        _syncing = true;
        try
        {
            FillStates(value?.Value.Code);
            SelectedState = null;
            FillDistricts(null);
            SelectedDistrict = null;
            FillPlaces();
            FillQuickPlaces(value?.Value.Code);
            SelectedPlace = Places.FirstOrDefault(); // দেশের সবচেয়ে বড় শহর
            SyncQuick();
        }
        finally { _syncing = false; }
        UpdateCurrentPlace();
    }

    private void SyncQuick() =>
        SelectedQuickPlace = SelectedPlace is { } sp ? QuickPlaces.FirstOrDefault(q => q.Value.GeoNameId == sp.Value.GeoNameId) : null;

    partial void OnSelectedStateChanged(Choice<GazRegion>? value)
    {
        if (_syncing) return;
        _syncing = true;
        try
        {
            FillDistricts(value?.Value.Key);
            SelectedDistrict = null;
            FillPlaces();
            SelectedPlace = Places.FirstOrDefault();
            SyncQuick();
        }
        finally { _syncing = false; }
        UpdateCurrentPlace();
    }

    partial void OnSelectedDistrictChanged(Choice<GazRegion>? value)
    {
        if (_syncing) return;
        _syncing = true;
        try
        {
            FillPlaces();
            SelectedPlace = Places.FirstOrDefault();
            SyncQuick();
        }
        finally { _syncing = false; }
        UpdateCurrentPlace();
    }

    partial void OnSelectedPlaceChanged(Choice<GazPlace>? value)
    {
        if (_syncing || value is null) return;
        var p = value.Value;
        if (p.Admin1Key == (SelectedState?.Value.Key ?? p.Admin1Key) && p.Admin2Key == (SelectedDistrict?.Value.Key ?? p.Admin2Key)
            && SelectedState is not null && SelectedDistrict is not null)
        {
            // তালিকা ইতিমধ্যে মিলে আছে — শুধু নির্বাচন
            _syncing = true;
            try { SyncQuick(); } finally { _syncing = false; }
            UpdateCurrentPlace();
        }
        else
        {
            SelectGazPlace(p); // রাজ্য/জেলাও মিলিয়ে দেওয়া
        }
    }

    partial void OnSearchTextChanged(string value)
    {
        SearchResults.Clear();
        if (value.Trim().Length < 2) return;
        foreach (var p in _gaz.Search(value, max: 30)) SearchResults.Add(new Choice<GazPlace>(p, PlaceText(p, withCountry: true)));
    }

    partial void OnSelectedSearchResultChanged(Choice<GazPlace>? value)
    {
        if (value is null) return;
        SelectGazPlace(value.Value);
    }

    partial void OnIsManualChanged(bool value)
    {
        if (value && CurrentPlace is { } p)
        {
            ManualName = p.Name(L.IsBengali);
            LatitudeText = InputNumber(p.Latitude, "0.####");
            LongitudeText = InputNumber(p.Longitude, "0.####");
            ElevationText = InputNumber(p.ElevationMeters, "0");
            SelectedTimeZone = TimeZones.FirstOrDefault(t => t.Value == p.TimeZoneId) ?? SelectedTimeZone;
        }
        UpdateCurrentPlace();
    }

    partial void OnManualNameChanged(string value) => UpdateCurrentPlace();
    partial void OnLatitudeTextChanged(string value) => UpdateCurrentPlace();
    partial void OnLongitudeTextChanged(string value) => UpdateCurrentPlace();
    partial void OnElevationTextChanged(string value) => UpdateCurrentPlace();
    partial void OnSelectedTimeZoneChanged(Choice<string>? value) => UpdateCurrentPlace();

    private void SelectGazPlace(GazPlace p)
    {
        _syncing = true;
        try
        {
            if (SelectedCountry?.Value.Code != p.CountryCode || QuickPlaces.Count == 0) FillQuickPlaces(p.CountryCode);
            SelectedCountry = Countries.FirstOrDefault(c => c.Value.Code == p.CountryCode);
            FillStates(p.CountryCode);
            SelectedState = States.FirstOrDefault(s => s.Value.Key == p.Admin1Key);
            FillDistricts(SelectedState?.Value.Key);
            SelectedDistrict = Districts.FirstOrDefault(d => d.Value.Key == p.Admin2Key);
            FillPlaces();
            SelectedPlace = Places.FirstOrDefault(x => x.Value.GeoNameId == p.GeoNameId);
            SyncQuick();
            IsManual = false;
        }
        finally { _syncing = false; }
        UpdateCurrentPlace();
    }

    /// <summary>সংরক্ষিত অবস্থান (তালিকার বা নিজে লেখা) দিয়ে নির্বাচন শুরু।</summary>
    private void SelectPlaceInfo(PlaceInfo place)
    {
        if (place.GeoNameId is { } id && _gaz.Place(id) is { } gp)
        {
            SelectGazPlace(gp);
            return;
        }
        _syncing = true;
        try
        {
            SelectedCountry = Countries.FirstOrDefault(c => c.Value.Code == place.CountryCode) ?? Countries.FirstOrDefault();
            FillStates(SelectedCountry?.Value.Code);
            FillDistricts(null);
            FillPlaces();
            FillQuickPlaces(SelectedCountry?.Value.Code);
        }
        finally { _syncing = false; }
        ManualName = place.Name(L.IsBengali);
        LatitudeText = InputNumber(place.Latitude, "0.####");
        LongitudeText = InputNumber(place.Longitude, "0.####");
        ElevationText = InputNumber(place.ElevationMeters, "0");
        SelectedTimeZone = TimeZones.FirstOrDefault(t => t.Value == place.TimeZoneId);
        IsManual = true;
    }

    private void RebuildCountries()
    {
        Countries.Clear();
        foreach (var c in _gaz.Countries) Countries.Add(new Choice<GazCountry>(c, c.Display(L.IsBengali)));
    }

    private void FillStates(string? countryCode)
    {
        States.Clear();
        if (countryCode is not null)
            foreach (var s in _gaz.States(countryCode)) States.Add(new Choice<GazRegion>(s, s.Display(L.IsBengali)));
        HasStates = States.Count > 0;
    }

    private void FillDistricts(string? admin1Key)
    {
        Districts.Clear();
        if (admin1Key is not null)
            foreach (var d in _gaz.Districts(admin1Key)) Districts.Add(new Choice<GazRegion>(d, d.Display(L.IsBengali)));
        HasDistricts = Districts.Count > 0;
    }

    private void FillPlaces()
    {
        Places.Clear();
        if (SelectedCountry is null) return;
        foreach (var p in _gaz.Places(SelectedCountry.Value.Code, SelectedState?.Value.Key, SelectedDistrict?.Value.Key))
            Places.Add(new Choice<GazPlace>(p, PlaceText(p, withCountry: false)));
    }

    /// <summary>যেমন "নবদ্বীপ, নদিয়া, পশ্চিমবঙ্গ"।</summary>
    private string PlaceText(GazPlace p, bool withCountry)
    {
        var bn = L.IsBengali;
        var parts = new List<string> { p.Display(bn) };
        if (_gaz.Region(p.Admin2Key) is { } d && d.Display(bn) != parts[0]) parts.Add(d.Display(bn));
        if (_gaz.Region(p.Admin1Key) is { } s) parts.Add(s.Display(bn));
        if (withCountry && _gaz.Country(p.CountryCode) is { } c) parts.Add(bn && c.NameBn.Length > 0 ? c.NameBn : c.NameEn);
        return string.Join(", ", parts);
    }

    private IEnumerable<Choice<string>> BuildTimeZones()
    {
        var now = DateTime.UtcNow;
        var list = new List<(TimeSpan Offset, string Id)>();
        foreach (var id in _gaz.TimeZoneIds)
        {
            try { list.Add((GeoLocation.ResolveTimeZone(id).GetUtcOffset(now), id)); }
            catch (TimeZoneNotFoundException) { } // এই কম্পিউটারের Time Zone ডেটাবেসে নেই
            catch (InvalidTimeZoneException) { }
        }
        return list.OrderBy(t => t.Offset).ThenBy(t => t.Id, StringComparer.Ordinal)
            .Select(t => new Choice<string>(t.Id, $"(UTC{(t.Offset < TimeSpan.Zero ? "-" : "+")}{t.Offset:hh\\:mm}) {t.Id}"));
    }

    /// <summary>নির্বাচন বা লেখা থেকে CurrentPlace তৈরি, যাচাই ও পূর্বরূপ হালনাগাদ।</summary>
    private void UpdateCurrentPlace()
    {
        if (_syncing) return;
        LocationError = "";
        PlaceInfo? place = null;
        if (IsManual)
        {
            place = TryBuildManualPlace(out var error);
            LocationError = error;
        }
        else if (SelectedPlace is { } sp)
        {
            place = _gaz.ToPlaceInfo(sp.Value);
        }
        else
        {
            LocationError = L["Setup.Error.NoPlace"];
        }

        CurrentPlace = place;
        _ = RefreshPreviewAsync(place);
    }

    private PlaceInfo? TryBuildManualPlace(out string error)
    {
        error = "";
        if (!TryParseNumber(LatitudeText, out var lat) || lat is < -90 or > 90) { error = L["Setup.Error.Latitude"]; return null; }
        if (!TryParseNumber(LongitudeText, out var lon) || lon is < -180 or > 180) { error = L["Setup.Error.Longitude"]; return null; }
        var elev = 0.0;
        if (ElevationText.Trim().Length > 0 && (!TryParseNumber(ElevationText, out elev) || elev is < -500 or > 9000)) { error = L["Setup.Error.Elevation"]; return null; }
        if (SelectedTimeZone is null) { error = L["Setup.Error.TimeZone"]; return null; }
        var name = ManualName.Trim();
        if (name.Length is 0 or > 100) { error = L["Setup.Error.Name"]; return null; }

        var country = SelectedCountry?.Value;
        var hasBengaliLetters = name.Any(ch => ch is >= 'ঀ' and <= '৿');
        return new PlaceInfo
        {
            GeoNameId = null,
            CountryCode = country?.Code ?? "",
            CountryEn = country?.NameEn ?? "",
            CountryBn = country?.NameBn ?? "",
            StateEn = SelectedState?.Value.NameEn ?? "",
            StateBn = SelectedState?.Value.NameBn ?? "",
            DistrictEn = SelectedDistrict?.Value.NameEn ?? "",
            DistrictBn = SelectedDistrict?.Value.NameBn ?? "",
            NameEn = hasBengaliLetters ? "" : name,
            NameBn = hasBengaliLetters ? name : "",
            Latitude = Math.Round(lat, 6),
            Longitude = Math.Round(lon, 6),
            ElevationMeters = Math.Round(elev),
            TimeZoneId = SelectedTimeZone.Value,
        };
    }

    /// <summary>বাংলা বা ইংরেজি অঙ্কে লেখা দশমিক সংখ্যা (যেমন "২২.৫৭" বা "22.57")।</summary>
    private static bool TryParseNumber(string text, out double value) => BengaliNumerals.TryParseDecimal(text, out value);

    /// <summary>ইনপুট-ঘরে আগে থেকে বসানো সংখ্যা — বর্তমান ভাষার অঙ্কে (পড়ার সময় দুটোই গ্রহণযোগ্য)।</summary>
    private string InputNumber(double value, string format)
    {
        var s = value.ToString(format, Inv);
        return L.IsBengali ? BengaliNumerals.ToBengali(s) : s;
    }

    private async Task RefreshPreviewAsync(PlaceInfo? place)
    {
        var version = ++_previewVersion;
        var bn = L.IsBengali;
        if (place is null)
        {
            PreviewTitle = PreviewCoordinates = PreviewSunrise = PreviewSunset = PreviewBengaliDate = PreviewTithi = "";
            return;
        }

        PreviewTitle = PlaceTitle(place, bn);
        PreviewCoordinates = CoordinatesText(place, bn);
        var fmt = Is24Hour ? TimeFormat.Hour24 : TimeFormat.Hour12;
        try
        {
            var geo = place.ToGeoLocation();
            var today = DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow, geo.TimeZone).DateTime);
            var p = await Task.Run(() => _panchang.GetDailyPanchang(today, geo));
            if (version != _previewVersion) return; // এর মধ্যে নির্বাচন বদলেছে
            PreviewSunrise = DisplayFormat.Time(p.SunriseUtc, geo, fmt, bn);
            PreviewSunset = DisplayFormat.Time(p.SunsetUtc, geo, fmt, bn);
            PreviewBengaliDate = DisplayFormat.BengaliDate(p.BengaliDate, bn);
            PreviewTithi = PanchangNames.TithiWithPaksha(p.UdayaTithi.Index, bn);
        }
        catch (Exception ex) when (ex is ArgumentException or TimeZoneNotFoundException or InvalidTimeZoneException)
        {
            if (version != _previewVersion) return;
            PreviewSunrise = PreviewSunset = PreviewBengaliDate = PreviewTithi = "—";
            LocationError = L["Setup.Error.Invalid"];
            CurrentPlace = null;
        }
    }

    private static string PlaceTitle(PlaceInfo p, bool bn)
    {
        string Pick(string en, string b) => bn && b.Length > 0 ? b : en;
        var parts = new[] { p.Name(bn), Pick(p.DistrictEn, p.DistrictBn), Pick(p.StateEn, p.StateBn), Pick(p.CountryEn, p.CountryBn) }
            .Where(s => s.Length > 0).Distinct();
        return string.Join(", ", parts);
    }

    private static string CoordinatesText(PlaceInfo p, bool bn)
    {
        var ns = p.Latitude >= 0 ? (bn ? "উ" : "N") : (bn ? "দ" : "S");
        var ew = p.Longitude >= 0 ? (bn ? "পূ" : "E") : (bn ? "প" : "W");
        var s = $"{Math.Abs(p.Latitude):0.0000}° {ns}, {Math.Abs(p.Longitude):0.0000}° {ew} · " +
                (bn ? $"উচ্চতা {p.ElevationMeters:0} মি" : $"elevation {p.ElevationMeters:0} m") + $" · {p.TimeZoneId}";
        return bn ? BengaliNumerals.ToBengali(s) : s;
    }

    private bool ValidateLocation()
    {
        if (CurrentPlace is not null) return true;
        ErrorText = LocationError.Length > 0 ? LocationError : L["Setup.Error.NoPlace"];
        if (Step == 1 && IsManual) Step = 2; // নিজে লেখা স্থানাঙ্ক ঠিক করার জায়গা ধাপ ২
        return false;
    }

    // ===================== আমার অবস্থান =====================

    [RelayCommand(CanExecute = nameof(CanNext))]
    private async Task LocateAsync()
    {
        IsBusy = true;
        ShowLocationSettingsLink = false;
        LocateMessage = L["Setup.Locate.Working"];
        try
        {
            var (status, lat, lon, _) = await _locator.LocateAsync();
            switch (status)
            {
                case LocateStatus.Ok when _gaz.Nearest(lat, lon) is { } n:
                    SelectGazPlace(n.Place);
                    var km = DisplayFormat.Number(n.DistanceKm, "0.0", L.IsBengali);
                    LocateMessage = string.Format(L["Setup.Locate.Found"], n.Place.Display(L.IsBengali), km);
                    break;
                case LocateStatus.Denied:
                    LocateMessage = L["Setup.Locate.Denied"];
                    ShowLocationSettingsLink = true;
                    break;
                case LocateStatus.TimedOut:
                    LocateMessage = L["Setup.Locate.TimedOut"];
                    break;
                default:
                    LocateMessage = L["Setup.Locate.Failed"];
                    break;
            }
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private void OpenLocationSettings()
    {
        try { DeviceLocator.OpenLocationSettings(); }
        catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException)
        {
            FileLog.Error("Open location settings", ex);
        }
    }

    // ===================== ধাপ ৩ =====================

    [ObservableProperty] private CalendarSystemKind _defaultCalendar;
    [ObservableProperty] private bool _desktopWidgetEnabled;
    [ObservableProperty] private bool _alarmNotificationsEnabled;
    [ObservableProperty] private string _methodInfo = "";
    [ObservableProperty] private string _sourceInfo = "";
    [ObservableProperty] private string _summaryLocation = "";
    [ObservableProperty] private string _summaryOptions = "";

    partial void OnIs24HourChanged(bool value) => _ = RefreshPreviewAsync(CurrentPlace);

    private void RefreshSummary()
    {
        var bn = L.IsBengali;
        SummaryLocation = CurrentPlace is { } p ? $"{PlaceTitle(p, bn)} — {CoordinatesText(p, bn)}" : "—";
        var opts = new List<string>
        {
            L[IsBengali ? "Setup.Lang.Bn" : "Setup.Lang.En"],
            L[SelectedTheme.NameKey],
            L[Is24Hour ? "Setup.Time.H24" : "Setup.Time.H12"],
        };
        if (StartWithWindows) opts.Add(L["Setup.Summary.Startup"]);
        if (CreateDesktopShortcut) opts.Add(L["Setup.Summary.Shortcut"]);
        SummaryOptions = string.Join(" · ", opts);
    }

    // ===================== সমাপ্তি =====================

    [RelayCommand(CanExecute = nameof(CanNext))]
    private async Task FinishAsync()
    {
        if (!ValidateLocation()) return;
        IsBusy = true;
        ErrorText = "";
        var warnings = new List<string>();
        try
        {
            await _state.SetLocationAsync(CurrentPlace!);

            // Registry-তে লেখা ব্যর্থ হলে পছন্দ হিসেবে "চালু" সংরক্ষণ করা হয় না — সংরক্ষিত মান সবসময় বাস্তব অবস্থার সঙ্গে মেলে
            var startWithWindows = StartWithWindows;
            try
            {
                if (StartWithWindows || _startup.IsEnabled()) _startup.Set(StartWithWindows);
            }
            catch (Exception ex) when (ex is UnauthorizedAccessException or System.Security.SecurityException or IOException)
            {
                FileLog.Error("Startup registration", ex);
                warnings.Add(L["Setup.Warn.Startup"]);
                startWithWindows = _startup.IsEnabled();
            }

            if (CreateDesktopShortcut && !_shortcut.Exists())
            {
                try { _shortcut.Create(); }
                catch (Exception ex) when (ex is System.Runtime.InteropServices.COMException or UnauthorizedAccessException or IOException or InvalidOperationException or InvalidCastException)
                {
                    FileLog.Error("Desktop shortcut", ex);
                    warnings.Add(L["Setup.Warn.Shortcut"]);
                }
            }

            await _state.UpdatePreferencesAsync(p => p with
            {
                Language = IsBengali ? UserPreferences.LanguageBengali : UserPreferences.LanguageEnglish,
                Theme = SelectedTheme.Theme.ToString(),
                TimeFormat = Is24Hour ? TimeFormat.Hour24 : TimeFormat.Hour12,
                CalculationMethod = CalculationMethod.DrikLahiri,
                DefaultCalendar = DefaultCalendar,
                StartWithWindows = startWithWindows,
                KeepRunningInTray = KeepRunningInTray,
                DesktopWidgetEnabled = DesktopWidgetEnabled,
                AlarmNotificationsEnabled = AlarmNotificationsEnabled,
                FirstRunCompletedAt = DateTimeOffset.Now,
            });
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            FileLog.Error("First run save", ex);
            ErrorText = L["Setup.Error.Save"] + " " + ex.Message;
            return;
        }
        finally
        {
            IsBusy = false;
        }

        if (warnings.Count > 0) MessageRequested?.Invoke(this, (L["Setup.Title"], string.Join(Environment.NewLine, warnings)));
        CloseRequested?.Invoke(this, true);
    }

    // ===================== ভাষা =====================

    private void OnLanguageChanged(object? sender, EventArgs e)
    {
        // তালিকার লেখা নতুন ভাষায়, নির্বাচন অপরিবর্তিত
        var country = SelectedCountry?.Value;
        var state = SelectedState?.Value;
        var district = SelectedDistrict?.Value;
        var place = SelectedPlace?.Value;
        _syncing = true;
        try
        {
            RebuildCountries();
            SelectedCountry = Countries.FirstOrDefault(c => c.Value == country);
            FillStates(country?.Code);
            SelectedState = States.FirstOrDefault(s => s.Value == state);
            FillDistricts(state?.Key);
            SelectedDistrict = Districts.FirstOrDefault(d => d.Value == district);
            FillPlaces();
            SelectedPlace = Places.FirstOrDefault(p => p.Value == place);
            FillQuickPlaces(country?.Code);
            SyncQuick();
            var q = SearchText;
            SearchText = "";
            SearchText = q;
        }
        finally { _syncing = false; }
        OnPropertyChanged(nameof(IsBengali));
        OnPropertyChanged(nameof(IsEnglish));
        RefreshTexts();
        UpdateCurrentPlace();
        if (Step == StepCount) RefreshSummary();
    }

    private void RefreshTexts()
    {
        var bn = L.IsBengali;
        string N(int n) => bn ? BengaliNumerals.ToBengali(n) : n.ToString(Inv);
        StepText = string.Format(L["Setup.StepOf"], N(Step), N(StepCount), L[$"Setup.Step{Step}.Title"]);
        var (min, max) = _panchang.SupportedGregorianYears;
        MethodInfo = string.Format(L["Setup.Method.Info"], N(min), N(max));
        SourceInfo = string.Format(L["Setup.Source.Info"], _gaz.SourceAttribution);
    }

    public void Detach() => L.LanguageChanged -= OnLanguageChanged;
}
