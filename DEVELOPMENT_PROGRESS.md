# Development Progress — সনাতন দিনপঞ্জি Pro

শেষ হালনাগাদ: 2026-12-18

| Phase | অবস্থা |
|---|---|
| 1. Project Initialization ও Architecture | ✅ সম্পন্ন — Build ও Test সফল |
| 2. Branding, Theme ও Shared UI | ✅ সম্পন্ন — Build ও Test সফল, ৫ থিম × ২ ভাষা Screenshot-এ যাচাই |
| 3. Calendar Engine Prototype ও Accuracy Test | 🟡 আংশিক — দৃক Engine ও স্তর-১ Accuracy সম্পন্ন; প্রকাশিত পঞ্জিকার সঙ্গে তুলনা ও সূর্যসিদ্ধান্ত বাকি |
| 4. Splash Screen ও Initial Setup | ✅ সম্পন্ন — Build ও ৭০টি Test সফল, প্রকৃত App-এ UI Automation দিয়ে পূর্ণ Setup-প্রবাহ যাচাই |
| 5–14 | ⏳ শুরু হয়নি |

---

## Phase 1 — Project Initialization ও Architecture (✅ 2026-12-16)

**করা হয়েছে**
- কম্পিউটারে .NET SDK ছিল না → .NET 10.0.405 SDK ব্যবহারকারী-ফোল্ডারে ইনস্টল (D-001)।
- `SanatanDinpanjiPro.sln` + ৫টি `src` Project + ৩টি `tests` Project, Project Reference ও Central Package Management (`Directory.Packages.props`)।
- `Directory.Build.props` — Version 1.0.0, Company "Creative Coading", Nullable।
- `app.manifest` — PerMonitorV2 DPI, asInvoker (Admin লাগে না)।
- `build.ps1` — Build + Test + (`-Release`) self-contained win-x64 Publish।
- ডকুমেন্টেশন: `Documentation/ARCHITECTURE.md`, `DATABASE_SCHEMA.md`, `CALENDAR_VALIDATION_PLAN.md`, `IMPLEMENTATION_PLAN.md`, `THIRD_PARTY_LICENSES.md`, `DECISIONS.md`।

**Build/Test:** `.\build.ps1` → Build succeeded, 0 error; CalendarTests 16/16 passed।

**বাকি / জানা সীমাবদ্ধতা**
- `SanatanDinpanjiPro.App` এখনো টেমপ্লেটের খালি MainWindow — Phase 2/4/5-এ প্রকৃত UI তৈরি হবে।
- UnitTests ও IntegrationTests Project-এ এখনো কোনো Test নেই (Phase 8-এ)।

## Phase 2 — Branding, Theme ও Shared UI Components (✅ 2026-12-17)

**করা হয়েছে**
- **Assets** (`tools/AssetPipeline`, D-013): App Logo (৬ আকার + `app.ico`), Creative Coading Logo (+ `.ico`), মন্দির, ওঁ-চিহ্ন, মণ্ডল, কলস, প্রদীপ, ১৪টি উৎসব-আইকন, রাধাকৃষ্ণ ও দেবদেবীর ছবি — Reference থেকে crop।
- **Font:** Noto Sans Bengali ৬ Weight, App-এ Embedded (D-014)।
- **থিম** (D-012): Golden (ডিফল্ট), গেরুয়া, ক্রিম, মেরুন, ডার্ক — রানটাইমে বদলায়; লেখার আকার ৮৫–১৪০%।
- **Shared Style** (`Themes/Controls.xaml`): Primary/Saffron/Gold/Secondary/Link/Round বোতাম (hover animation), Quick Action টাইল, Sidebar মেনু (গেরুয়া-সোনালি Active Highlight), Ornate/Plain/Info কার্ড, TextBox (Placeholder), PasswordBox, ComboBox, CheckBox, Toggle Switch, RadioButton, Slider, ProgressBar, ScrollBar, ToolTip, DataGrid, ListBox, Segment Tab।
- **Localization:** `bn.json` / `en.json` (Embedded), `{loc:Tr Key}` Markup Extension — ভাষা বদলালে পুরো UI তৎক্ষণাৎ বদলায়।
- **Shell Window:** নিজস্ব Title Bar (WindowChrome), ১৪টি মেনুসহ মেরুন Sidebar, মন্দির-ওঁ-শিরোনাম-রাধাকৃষ্ণ Header ও লাইভ ঘড়ি, মসৃণ পাতা-পরিবর্তন Animation, Status Bar-এ **প্রকৃত** আজকের তারিখ/বাংলা তারিখ/তিথি (দৃক Engine থেকে, কলকাতা) ও ভাষা নির্বাচন। PerMonitorV2 DPI।
- **Gallery** ("সেটিংস" মেনুতে অস্থায়ী, D-015): সব থিম ও উপাদান পরীক্ষা করা যায়।
- **UnitTests (নতুন, ৫টি):** bn/en Key মিল, ব্যবহৃত প্রতিটি Localization Key-এর অস্তিত্ব, ৫ Palette-এর Key হুবহু এক, XAML-এ উল্লিখিত প্রতিটি Resource সংজ্ঞায়িত, ১৪ মেনুর আইকন।
- `tools/Capture-AppScreenshot.ps1` — `--theme=`, `--lang=`, `--page=` ও Scroll দিয়ে স্বয়ংক্রিয় Screenshot।

**পরীক্ষায় ধরা পড়া ও ঠিক করা ভুল**
- থিম বদলাত না (পুরোনো Palette Merged Dictionary-তে থেকে যাচ্ছিল) → ঠিক করা হয়েছে।
- কার্ড-শিরোনাম মেরুন পটে অদৃশ্য, ১৪ নম্বর মেনু নিচের মণ্ডলে ঢাকা, "Pro" ব্যাজ কাটা (ইংরেজিতেও) → ঠিক করা হয়েছে।
- Gallery-র কিছু লেখা ইংরেজি মোডেও বাংলা ছিল; নমুনা কার্ডে কাল্পনিক তারিখ/সূর্যোদয় ছিল → Localize করা ও সরানো হয়েছে।

**Build/Test:** `.\build.ps1` → Build succeeded, 0 warning, 0 error; CalendarTests 16/16, UnitTests 5/5 passed।

**বাকি / জানা সীমাবদ্ধতা**
- ~~থিম ও ভাষার পছন্দ রিস্টার্টে মনে থাকে না~~ → Phase 4-এ সমাধান (SQLite-এ সংরক্ষিত)।
- Reference থেকে crop করা ছবির রেজোলিউশন সীমিত; উচ্চমানের বৈধ ছবি দিলে একই নামে প্রতিস্থাপন করা যাবে।
- Dashboard, Calendar ইত্যাদি পাতা এখনো "তৈরি হচ্ছে" অবস্থায় (Phase 5–12)।

## Phase 3 (আংশিক) — Calendar Engine (🟡 2026-12-16)

**করা হয়েছে**
- `SkyPositions` — সূর্য/চন্দ্রের apparent ভোগাংশ, nutation, লাহিড়ী অয়নাংশ (IAU 2006 অয়নচলন)।
- `AngularQuantity` — তিথি, করণ, নক্ষত্র, যোগ, চন্দ্ররাশি, সূর্যরাশির শুরু-শেষ সময় (Newton পদ্ধতি, ≈০.১ সেকেন্ড)।
- `WestBengalBengaliCalendar` — সংক্রান্তি ও মধ্যরাত্রি নিয়মে বাংলা তারিখ (দৃক), উভয়দিকে রূপান্তর।
- `BangladeshRevisedCalendar` (২০১৯ সংশোধন, পৃথক), `SakaCalendar` (জাতীয় শকাব্দ), `LunarCalendar` (অমান্ত মাস, অধিমাস/ক্ষয়মাস, বিক্রম সংবৎ, অমাবস্যা/পূর্ণিমা)।
- `PanchangService` — দৈনিক পঞ্জিকা, সূর্যোদয়/সূর্যাস্ত/চন্দ্রোদয়/চন্দ্রাস্ত, সংক্রান্তি তালিকা, সূর্য ও চন্দ্রগ্রহণ, সমর্থিত সীমা ১৯০০–২১০০।
- NASA JPL Horizons ও USNO থেকে রেফারেন্স ডেটা সংগ্রহের Script ও Fixture।
- Accuracy ফলাফল: `Documentation/CALENDAR_ACCURACY_REPORT.md`।

**এখনো বাকি (সম্পূর্ণ দাবি করা হচ্ছে না)**
- প্রকাশিত পঞ্জিকার (বিশুদ্ধ সিদ্ধান্ত / রাষ্ট্রীয় পঞ্চাঙ্গ) সঙ্গে তিথি-নক্ষত্রের সময় ও বাংলা তারিখের তুলনা — রেফারেন্স ডেটা দরকার।
- সূর্যসিদ্ধান্ত (প্রচলিত পশ্চিমবঙ্গ পঞ্জিকা) পদ্ধতি — বাস্তবায়িত হয়নি; বর্তমানে চাইলে `NotSupportedException`।
- চন্দ্রগ্রহণের স্থানীয় দৃশ্যমানতা।

## Phase 4 — Splash Screen ও Initial Setup (✅ 2026-12-18)

**করা হয়েছে**
- **SQLite (আগেভাগে, D-016):** EF Core `AppDbContext`, Migration `InitialCreate` (`AppSettings`, `Locations` + CHECK Constraint ও Index), `DatabaseInitializer` (Migration, `quick_check`, Schema Version), `SqliteSettingsStore` (যাচাইসহ পছন্দ ও সক্রিয় অবস্থান সংরক্ষণ)। ডেটা: `%LOCALAPPDATA%\SanatanDinpanjiPro\data\sanatan.db`; `--data-dir=` দিয়ে আলাদা ফোল্ডার।
- **নষ্ট Database (D-021):** শনাক্ত হলে ব্যবহারকারীর সম্মতিতে ফাইল সরিয়ে রেখে (মুছে নয়) নতুন Database।
- **অফলাইন অবস্থানের তালিকা (D-017):** GeoNames (CC BY 4.0) থেকে ≈১২,৩৫০ স্থান, ২৪৪ দেশ, Time Zone ও উচ্চতা; হাতে যাচাই করা ১৯৮টি বাংলা নাম; দেশ → রাজ্য/বিভাগ → জেলা → শহর ধাপে বাছাই, বাংলা/ইংরেজিতে অনুসন্ধান, নিকটতম স্থান নির্ণয়। `tools/GazetteerBuilder` দিয়ে পুনর্নির্মাণযোগ্য।
- **Splash Screen** (Reference 05): App ও Creative Coading লোগো, রাধাকৃষ্ণ, মন্দির, সংস্করণ; **প্রকৃত** ধাপভিত্তিক Progress (Database → Settings → পঞ্জিকা Engine → অবস্থানের তালিকা), Database ও Engine-এর অবস্থা, শেষে আজকের প্রকৃত বাংলা তারিখ-তিথির কার্ড (D-019)। কোনো কৃত্রিম Loading নেই।
- **First Run Setup** (Reference 06), ৩ ধাপ:
  1. ভাষা (সঙ্গে সঙ্গে বদলায়), পঞ্জিকা পদ্ধতি (দৃকসিদ্ধান্ত; সূর্যসিদ্ধান্ত "শীঘ্রই আসছে" — D-020), দেশ ও শহর, সময়ের ধরন (১২/২৪ ঘণ্টা), Windows-এর সঙ্গে চালু / Tray / ডেস্কটপ শর্টকাট, থিম (গোল্ডেন/ডার্ক/লাইট — সঙ্গে সঙ্গে দেখা যায়)।
  2. অবস্থানের বিস্তারিত: অনুসন্ধান, ধাপে ধাপে বাছাই, "আমার অবস্থান" (Windows Location API, D-018), তালিকায় না থাকলে নিজে স্থানাঙ্ক/উচ্চতা/Time Zone (বাংলা অঙ্কও চলে), এবং সেই স্থানের **এখনই গণনা করা** সূর্যোদয়, সূর্যাস্ত, বাংলা তারিখ ও উদয়-তিথি।
  3. ডিফল্ট ক্যালেন্ডার (পশ্চিমবঙ্গের হিন্দু বাংলা পঞ্জিকা — ডিফল্ট; বাংলাদেশের সংশোধিত বর্ষপঞ্জি আলাদা বিকল্প; Gregorian), বিজ্ঞপ্তি ও Widget-এর পছন্দ, গণনাপদ্ধতি ও তথ্যের উৎস, সারাংশ।
  - বাতিল করলে নিশ্চিতকরণ চাওয়া হয় এবং কিছু সংরক্ষিত হয় না; পরের বার আবার Setup দেখায়।
- **Shell:** সংরক্ষিত ভাষা, থিম, সময়ের ধরন ও অবস্থান অনুযায়ী চালু হয়; ঘড়ি নির্বাচিত স্থানের Time Zone-এ; Status Bar-এ অবস্থানের নাম। Settings-এর থিম/লেখার আকার/ভাষা পরিবর্তন সংরক্ষিত হয়।
- **Windows সংযোগ (D-023):** Start with Windows (`HKCU\…\Run`, `--tray`), ডেস্কটপ শর্টকাট (Unicode `IShellLinkW`)।
- **নতুন Test:** IntegrationTests ৩১টি (Database তৈরি/পুনরায় চালানো/নষ্ট ফাইল ও Quarantine, পছন্দের ডিফল্ট ও যাচাই, অবস্থান সংরক্ষণ, CHECK Constraint, Gazetteer-এর ৮টি পরিচিত স্থানের স্থানাঙ্ক, পশ্চিমবঙ্গ ও বাংলাদেশের বাংলা নাম, অনুসন্ধান, নিকটতম স্থান, বাংলা নামের শর্টকাট); UnitTests ২৩টি (Dynamic Localization Key, বাংলা/ইংরেজি অঙ্কে সংখ্যা পড়া, ডিফল্ট পছন্দ CLAUDE.md অনুযায়ী)।

**প্রকৃত App-এ যাচাই (UI Automation + Screenshot)**
- নতুন ডেটা ফোল্ডারে: Splash → Setup ১-২-৩ → "শুরু করুন" → Shell; দ্বিতীয়বার চালুতে Setup বাদ, সরাসরি Shell (Startup ≈১ সেকেন্ড)।
- English + ডার্ক থিম + "নবদ্বীপ" অনুসন্ধান করে নির্বাচন → রিস্টার্টের পরেও English, ডার্ক, নবদ্বীপ বজায়।
- নিজে স্থানাঙ্ক: অক্ষাংশ "৯৫" → ত্রুটি দেখায় ও এগোতে দেয় না; "২২,৯৮৭" → গ্রহণ করে নতুন করে গণনা।
- মাঝপথে App বন্ধ হলে পরের বার আবার Setup দেখায়।
- ডার্ক থিম বেছে "বাতিল" → বাংলা নিশ্চিতকরণ বার্তা → "Yes" → App বন্ধ (exit 0); পরের চালুতে আবার Setup, থিম গোল্ডেনই (কিছু সংরক্ষিত হয়নি)।

**পরীক্ষায় ধরা পড়া ও ঠিক করা ভুল**
- ডেস্কটপ শর্টকাট তৈরি হচ্ছিল না — `WScript.Shell` বাংলা ফাইলনাম "????" করে ফেলে → Unicode Shell API-তে নতুন করে লেখা ও Test যোগ (D-023)। শর্টকাট এখন ডিফল্টে বন্ধ।
- "আমার অবস্থান" বোতাম ক্রিম পটে প্রায় অদৃশ্য ছিল → হালকা পটভূমির জন্য আলাদা গোল বোতাম Style।
- Splash/Setup-এর কলস, প্রদীপ, পঞ্জিকা ছবির চৌকো কিনারা → নরমভাবে মিলিয়ে দেওয়া (Feather Mask)।
- কয়েকটি বহু-লাইন RadioButton/CheckBox-এর Screen Reader নাম খালি ছিল; Splash-এর নাম ইংরেজিতে "Splash" → ঠিক করা হয়েছে।
- বাংলা মোডে আগে থেকে বসানো উচ্চতা "11" ইংরেজি অঙ্কে দেখাচ্ছিল → বাংলা অঙ্ক।
- নষ্ট Database ফাইল সাধারণ SqliteException দিত → আলাদা `DatabaseCorruptException` ও নিরাপদ Quarantine।

**Build/Test:** `.\build.ps1` → Build succeeded, 0 warning, 0 error; UnitTests 23/23, CalendarTests 16/16, IntegrationTests 31/31 passed।

**বাকি / জানা সীমাবদ্ধতা (সম্পূর্ণ দাবি করা হচ্ছে না)**
- System Tray, অ্যালার্ম বিজ্ঞপ্তি ও Desktop Widget-এর পছন্দ শুধু সংরক্ষিত হয় — কার্যকারিতা Phase 9–10-এ; UI-তে "শীঘ্রই আসছে" লেখা।
- `--tray` এখন শুধু ছোট করা Window-এ চালু করে; প্রকৃত Tray Icon Phase 9-এ।
- সূর্যসিদ্ধান্ত পদ্ধতি এখনো নেই (Phase 3-এর বাকি কাজ)।
- "আমার অবস্থান" বাস্তব Windows Location অনুমতিসহ এই কম্পিউটারে ক্লিক করে পরীক্ষা করা হয়নি (UI Automation-এ অনুমতি-Dialog এড়াতে); কোড পথ অনুমতি না থাকলে Settings খোলার বিকল্প দেয়।
- Single-instance (একই সময়ে দুটি App) Phase 9-এ Tray-এর সঙ্গে।
