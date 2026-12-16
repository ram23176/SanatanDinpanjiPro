# Development Progress — সনাতন দিনপঞ্জি Pro

শেষ হালনাগাদ: 2026-12-17

| Phase | অবস্থা |
|---|---|
| 1. Project Initialization ও Architecture | ✅ সম্পন্ন — Build ও Test সফল |
| 2. Branding, Theme ও Shared UI | ✅ সম্পন্ন — Build ও Test সফল, ৫ থিম × ২ ভাষা Screenshot-এ যাচাই |
| 3. Calendar Engine Prototype ও Accuracy Test | 🟡 আংশিক — দৃক Engine ও স্তর-১ Accuracy সম্পন্ন; প্রকাশিত পঞ্জিকার সঙ্গে তুলনা ও সূর্যসিদ্ধান্ত বাকি |
| 4–14 | ⏳ শুরু হয়নি |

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
- থিম ও ভাষার পছন্দ রিস্টার্টে মনে থাকে না (Phase 8/11)।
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
