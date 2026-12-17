# Project Architecture — সনাতন দিনপঞ্জি Pro

## ১. Solution Layout

```
SanatanDinpanjiPro.sln
src/
  SanatanDinpanjiPro.Core            net10.0          Domain Model, Interface, Localization abstraction (UI-নিরপেক্ষ)
  SanatanDinpanjiPro.Calendar        net10.0          Astronomy + Panchang + Calendar systems + Festival/Vrat rule engine
  SanatanDinpanjiPro.Infrastructure  net10.0          EF Core SQLite, Repository, Backup, Crypto, Logging, Settings, অফলাইন Gazetteer, Windows ShellLink
  SanatanDinpanjiPro.Widgets         net10.0-windows  Desktop Widget Window ও Widget ViewModel (WPF)
  SanatanDinpanjiPro.App             net10.0-windows10.0.19041.0 (min 10.0.17763)  WPF Shell, Views, ViewModels, Theme, Tray, Alarm host — Windows Location API-র জন্য (D-018)
tests/
  UnitTests                          Core/Infrastructure Unit Test (xUnit)
  CalendarTests                      Astronomy ও Panchang Accuracy Test (রেফারেন্স ডেটাসহ)
  IntegrationTests                   SQLite Migration, Backup/Restore, Reminder Scheduler
```

### নির্ভরতার দিক (Dependency Direction)

```
App ──► Widgets ──► Core
 │                   ▲
 ├──► Infrastructure ┤
 └──► Calendar ──────┘
```

- `Core` কোনো প্রজেক্টের উপর নির্ভর করে না।
- `Calendar` শুধু `Core` ও Astronomy Engine-এর উপর নির্ভর করে — Database বা UI জানে না, তাই সম্পূর্ণ Unit-testable।
- `Infrastructure` `Core` Interface বাস্তবায়ন করে (Repository, Settings, Backup)।
- `App` সব জোড়া লাগায় (Composition Root, `Microsoft.Extensions.Hosting`)।

## ২. Calendar Engine-এর স্তর

```
IAstronomyProvider            (Astronomy Engine wrapper: সূর্য/চন্দ্রের ভোগাংশ, উদয়-অস্ত, গ্রহণ)
   │
IAyanamsaProvider             (লাহিড়ী; ভবিষ্যতে অন্য)
   │
PanchangCalculator            তিথি, নক্ষত্র, যোগ, করণ, পক্ষ, রাশি — শুরু ও শেষ সময় (Root finding)
SankrantiFinder               সূর্যের নিরয়ন রাশি-প্রবেশের মুহূর্ত
LunarMonthResolver            অমান্ত চান্দ্রমাস, অধিমাস, ক্ষয়মাস
   │
ICalendarSystem               প্রতিটি পদ্ধতি আলাদা Class:
   ├─ WestBengalBengaliCalendar   (দৃকসিদ্ধান্ত, ডিফল্ট)
   ├─ SuryaSiddhantaBengaliCalendar (পরীক্ষামূলক)
   ├─ BangladeshRevisedCalendar   (পৃথক, ঐচ্ছিক)
   ├─ SakaCalendar                (ভারতীয় জাতীয় শকাব্দ)
   ├─ VikramSamvatCalendar
   └─ GregorianCalendar
   │
FestivalRuleEngine / VratRuleEngine   ডেটা-চালিত নিয়ম (JSON/DB) → নির্দিষ্ট বছরের তারিখ
MuhurtaEngine                         যাচাই করা নিয়মে দিনের শুভ সময় ছাঁকা
   │
IPanchangService (Facade)  ── Cache (PanchangCache টেবিল + Memory LRU)
```

সব গণনা `DateTimeOffset` (UTC) + `GeoLocation(lat, lon, elevation, IANA/Windows TimeZone)` দিয়ে হয়। স্থানীয় দিন = সূর্যোদয় থেকে পরের সূর্যোদয় (হিন্দু দিবস) — UI-তে ইংরেজি তারিখ অনুযায়ী দেখানো হলেও উদয়-তিথি এই নিয়মে নির্ধারিত হয়।

## ৩. App (WPF) কাঠামো

```
SanatanDinpanjiPro.App/
  App.xaml(.cs)            Host build, single-instance, splash → setup → shell
  Bootstrapping/           StartupPipeline (প্রকৃত ধাপের Progress রিপোর্ট করে)
  Themes/                  Colors.*.xaml (Golden/Saffron/Cream/Maroon/Dark), Controls.xaml, Typography.xaml
  Controls/                OrnamentBorder, LotusMandala, CardPanel, SidebarButton, CalendarDayCell ...
  Views/                   প্রতিটি মডিউলের UserControl
  ViewModels/
  Services/                NavigationService, DialogService, TrayService, ThemeService, LocalizationService
  Localization/            bn.json, en.json
  Assets/                  লোগো, ছবি, ফন্ট (Build-এ Resource হিসেবে)
```

Navigation: Shell-এ `ContentControl` + DataTemplate (ViewModel → View) + Fade/Slide Transition।

### Startup ক্রম (Phase 4-এ বাস্তবায়িত)

```
App.OnStartup ─► Host (DI) ─► SplashWindow (--tray হলে নয়)
   StartupPipeline: Database (Migration + quick_check) → Settings → Calendar Engine (আজকের প্রকৃত পঞ্জিকা) → [প্রথমবার] Gazetteer
   নষ্ট DB → সম্মতি নিয়ে সরিয়ে রেখে নতুন (D-021)
   ─► FirstRunCompletedAt নেই? → FirstRunWindow (৩ ধাপ; বাতিল = App বন্ধ, কিছু সংরক্ষিত হয় না)
   ─► ShellWindow (AppState: পছন্দ + সক্রিয় অবস্থান; পরিবর্তন সঙ্গে সঙ্গে SQLite-এ)
```

Command-line: `--data-dir=<পথ>` (আলাদা ডেটা ফোল্ডার), `--tray`, `--setup` (Setup আবার দেখানো), `--theme=`, `--lang=`, `--page=` (শেষ তিনটি শুধু সেই Session-এর জন্য, সংরক্ষিত হয় না)।

## ৪. Background Process

- একটি মাত্র Process (Single-instance Mutex)।
- Main Window বন্ধ করলে Window Hide হয়, Process Tray-তে থাকে → Alarm Scheduler ও Widget চলতে থাকে।
- `AlarmScheduler`: পরবর্তী Occurrence-এর জন্য একটি Timer; `SystemEvents.PowerModeChanged` (Resume) ও `SystemEvents.TimeChanged`-এ পুনরায় হিসাব।
- Startup-এ শেষ চালুর সময় থেকে এখন পর্যন্ত মিস হওয়া Occurrence → `ReminderHistory`-তে "Missed" হিসেবে, ব্যবহারকারীকে দেখানো।
- Start with Windows: `HKCU\Software\Microsoft\Windows\CurrentVersion\Run` (`--tray` আর্গুমেন্টসহ), শুধু ব্যবহারকারী চালু করলে।

## ৫. Localization

- `Localization/bn.json`, `en.json` — Key/Value। `LocalizationService` + `{loc:Tr Key}` MarkupExtension, ভাষা পরিবর্তনে Live Update।
- সংখ্যা: বাংলা মোডে বাংলা অঙ্ক (০-৯) Converter দিয়ে।

## ৬. Data Folder

```
%LOCALAPPDATA%\SanatanDinpanjiPro\
  data\sanatan.db
  logs\app-YYYYMMDD.log
  backups\ (ডিফল্ট Auto Backup অবস্থান)
  wallpapers\custom\
```
Installer Program Files-এ শুধু Binary রাখে; ব্যবহারকারীর ডেটা Uninstall-এ মুছবে কিনা Uninstaller জিজ্ঞেস করবে।
