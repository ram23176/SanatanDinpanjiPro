# প্রযুক্তিগত সিদ্ধান্ত (Technical Decisions)

প্রতিটি সিদ্ধান্তের তারিখ, কারণ এবং অবস্থা এখানে লেখা থাকবে।

---

## D-001 — .NET SDK ইনস্টলেশন (2026-12-16)

- **অবস্থা:** গৃহীত (ব্যবহারকারীর অনুমোদনে)
- কম্পিউটারে কোনো .NET SDK, Visual Studio বা Inno Setup ছিল না।
- .NET 10 SDK Microsoft-এর অফিসিয়াল `dotnet-install.ps1` দিয়ে `%USERPROFILE%\.dotnet`-এ ইনস্টল করা হয়েছে। Admin অধিকার লাগে না, সিস্টেম PATH পরিবর্তন করা হয়নি।
- Build Script (`build.ps1`) প্রথমে `%USERPROFILE%\.dotnet\dotnet.exe` খোঁজে, না পেলে PATH-এর `dotnet` ব্যবহার করে।

## D-002 — UI Framework: WPF + MVVM (2026-12-16)

- CLAUDE.md অনুযায়ী WPF, XAML, MVVM।
- MVVM Helper: **CommunityToolkit.Mvvm** (MIT License, Microsoft/.NET Foundation)।
- DI ও Hosting: **Microsoft.Extensions.Hosting / DependencyInjection** (MIT)।
- System Tray: WPF-এ নেটিভ Tray নেই, তাই **System.Windows.Forms.NotifyIcon** (Windows Desktop SDK-এর অংশ, অতিরিক্ত লাইব্রেরি লাগে না) ব্যবহার করা হবে।

## D-003 — Astronomical Calculation Engine (2026-12-16)

- **Swiss Ephemeris বাতিল:** এর লাইসেন্স AGPL অথবা পেইড Professional License। AGPL ব্যবহার করলে পুরো সফটওয়্যারের Source Code AGPL-এ প্রকাশ করতে হবে; Professional License পেইড — তাই অনুমতি ছাড়া ব্যবহার করা হবে না।
- **নির্বাচিত: Astronomy Engine (CosineKitty, Don Cross)** — MIT License, C# সংস্করণ NuGet-এ উপলব্ধ।
  - সূর্য ও চন্দ্রের Geocentric অবস্থান (VSOP87 ও NASA-র চন্দ্র মডেলের সংক্ষিপ্ত রূপ), নির্ভুলতা প্রায় ±১ arcminute।
  - সূর্যোদয়/সূর্যাস্ত/চন্দ্রোদয়/চন্দ্রাস্ত, চন্দ্রকলা, সূর্য ও চন্দ্রগ্রহণ অনুসন্ধান — সবই আছে।
  - ±১ arcminute ত্রুটিতে তিথি সমাপ্তির সময়ে সর্বোচ্চ প্রায় ২ মিনিটের মতো ভুল হতে পারে (চন্দ্র-সূর্যের আপেক্ষিক গতি ≈ ১২°/দিন)। এটি পরীক্ষার মাধ্যমে যাচাই করা হবে (Documentation/CALENDAR_VALIDATION_PLAN.md)।
- NuGet প্যাকেজের নাম, সংস্করণ ও লাইসেন্স Phase 3-এ ইনস্টলের সময় পুনরায় যাচাই করে এখানে আপডেট করা হবে।

## D-004 — অয়নাংশ (Ayanamsa) (2026-12-16)

- দৃকসিদ্ধান্ত পদ্ধতিতে **লাহিড়ী (চিত্রপক্ষ) অয়নাংশ** — ভারত সরকারের Calendar Reform Committee (1955) গৃহীত এবং রাষ্ট্রীয় পঞ্চাঙ্গ ও বিশুদ্ধ সিদ্ধান্ত পঞ্জিকায় ব্যবহৃত মানের কাছাকাছি।
- সূত্র: প্রকাশিত Lahiri ayanamsa মান (Indian Astronomical Ephemeris) থেকে রেফারেন্স মান নিয়ে Test-এ যাচাই করা হবে।

## D-005 — পশ্চিমবঙ্গের বাংলা সৌর মাসের নিয়ম (2026-12-16)

- বাংলা মাস শুরু হয় সূর্যের নিরয়ন রাশি পরিবর্তনের (সংক্রান্তি) উপর ভিত্তি করে।
- পশ্চিমবঙ্গে প্রচলিত নিয়ম: সংক্রান্তি স্থানীয় মধ্যরাত্রির আগে হলে পরের দিন মাসের ১ তারিখ; মধ্যরাত্রির পরে হলে তার পরের দিন ১ তারিখ।
- এই নিয়ম প্রকাশিত পঞ্জিকার সঙ্গে মিলিয়ে Test-এ যাচাই করা হবে; অমিল হলে কোন ক্ষেত্রে অমিল তা Accuracy Report-এ লেখা হবে, লুকানো হবে না।
- **বাংলাদেশের সংশোধিত বর্ষপঞ্জি** (১৪ এপ্রিল পহেলা বৈশাখ, ২০১৯ সংশোধন) সম্পূর্ণ আলাদা Calculator হিসেবে থাকবে, কখনো পশ্চিমবঙ্গের পঞ্জিকার বদলে ব্যবহৃত হবে না।

## D-006 — ঐতিহ্যবাহী (সূর্যসিদ্ধান্ত) পদ্ধতি (2026-12-16)

- গুপ্তপ্রেস/বেণীমাধব শীল ধরনের ঐতিহ্যবাহী পঞ্জিকা সূর্যসিদ্ধান্তের গাণিতিক নিয়মে তৈরি।
- নির্ভরযোগ্য ও যাচাইযোগ্য নিয়ম (Burgess-এর সূর্যসিদ্ধান্ত অনুবাদ, Public Domain) থেকে বাস্তবায়ন করা সম্ভব, তবে প্রকাশিত পঞ্জিকার সঙ্গে না মেলা পর্যন্ত এই পদ্ধতি UI-তে **"পরীক্ষামূলক"** হিসেবে চিহ্নিত থাকবে।
- Version 1.0.0-এ ডিফল্ট পদ্ধতি: দৃকসিদ্ধান্ত।

## D-007 — Database: SQLite + EF Core (2026-12-16)

- **Microsoft.EntityFrameworkCore.Sqlite** (MIT)। Migration দিয়ে Schema Versioning।
- Database ফাইল: `%LOCALAPPDATA%\SanatanDinpanjiPro\data\sanatan.db`।
- Schema: Documentation/DATABASE_SCHEMA.md।

## D-008 — নিরাপত্তা (2026-12-16)

- PIN: PBKDF2-SHA256 (Rfc2898DeriveBytes.Pbkdf2), ২১০,০০০ iteration, ১৬-byte random salt। Plain PIN কখনো সংরক্ষিত হবে না।
- ডায়েরির সুরক্ষিত এন্ট্রি: AES-256-GCM; Key = PIN থেকে PBKDF2 দিয়ে তৈরি Key দিয়ে মোড়ানো একটি Random Data Key।
- Encrypted Backup: ব্যবহারকারীর Password থেকে PBKDF2 → AES-256-GCM।
- সব Database Query EF Core Parameterized — Raw SQL String Concatenation নিষিদ্ধ।

## D-009 — UI ছবি (2026-12-16)

- **App Logo:** `UI-References/01_Logo.png` — ব্যবহারকারীর অনুমোদনে আসল App Logo ও .ico-এর উৎস। অনুপাত/রঙ বদলানো হবে না।
- **Creative Coading Logo:** `Assets/icon.png` — অপরিবর্তিত।
- **রাধাকৃষ্ণ:** `Assets/Krishna and Radha at Golden Sunrise.png` (দুটি কপি একই ফাইল)।
- **মন্দির, উৎসব ও দেবদেবীর ছবি:** ব্যবহারকারীর নির্দেশে UI-References ছবি থেকে crop করে নেওয়া হবে। এই ছবিগুলোর ব্যবহার-অনুমতির দায়িত্ব ব্যবহারকারীর; উচ্চমানের বৈধ ছবি পাওয়া গেলে `Assets/` ফোল্ডারে একই নামে রেখে প্রতিস্থাপন করা যাবে।
- অলংকরণ (মণ্ডল, পদ্ম, বর্ডার) যতটা সম্ভব XAML Vector-এ আঁকা হবে, যাতে DPI Scaling-এ ঝাপসা না হয়।

## D-010 — PDF (Phase 12-এ চূড়ান্ত হবে)

- বিকল্প ১: **QuestPDF** — Community License বিনামূল্যে (বার্ষিক আয় $1M-এর কম হলে)। HarfBuzz text shaping থাকায় বাংলা যুক্তাক্ষর সঠিক হওয়ার কথা।
- বিকল্প ২: WPF FlowDocument → XPS → "Microsoft Print to PDF"।
- Phase 12-এ বাংলা যুক্তাক্ষর রেন্ডারিং Test করে চূড়ান্ত সিদ্ধান্ত নেওয়া হবে, এবং লাইসেন্সের শর্ত ব্যবহারকারীকে জানানো হবে।

## D-011 — যোগাযোগের তথ্য (2026-12-16)

- Reference ছবিতে থাকা Website/Email/Phone (`www.creativecoading.com`, `support@...`, `+91-XXXX`) ব্যবহারকারী নিশ্চিত না করা পর্যন্ত ব্যবহার করা হবে না। About পাতায় "শীঘ্রই যুক্ত হবে" দেখানো হবে।

## D-012 — থিম ব্যবস্থা (2026-12-17)

- ৫টি Palette (`Themes/Palette.{Golden,Saffron,Cream,Maroon,Dark}.xaml`) — সবগুলোর Key হুবহু এক; `ThemeService` রানটাইমে পুরোনো Palette সরিয়ে নতুনটি `MergedDictionaries[0]`-এ বসায়। সব Style `DynamicResource` ব্যবহার করে, তাই রিস্টার্ট লাগে না।
- WPF-এ পরে যুক্ত Merged Dictionary জয়ী হয় — তাই শুধু সামনে Insert করলে থিম বদলায় না; পুরোনো Palette অবশ্যই Remove করতে হয় (এই ভুল Phase 2 পরীক্ষায় ধরা পড়ে ঠিক করা হয়েছে)।
- লেখার আকার: `FontSize.*` Resource ০.৮৫×–১.৪× গুণে রানটাইমে বদলায় (Settings → Appearance → Font Size/UI Scaling-এর ভিত্তি)।
- Custom Control Class-এর বদলে Attached Property (`Ui.Icon`, `Ui.Subtitle`, `Ui.Placeholder` …) + Style — কম কোড, সব থিমে একই আচরণ।
- Sidebar অলংকরণ: Golden ও Dark থিমে Reference থেকে নেওয়া মণ্ডল ছবি; বাকি থিমে ছবির লাল পটভূমি মানায় না বলে XAML Vector পদ্ম।
- থিম ও ভাষার পছন্দ এখনো সংরক্ষিত হয় না — Phase 8 (Database) ও Phase 11 (Settings)-এ যুক্ত হবে।

## D-013 — Asset Pipeline (2026-12-17)

- `tools/AssetPipeline` (Console, WPF Imaging) Reference ছবি থেকে নির্দিষ্ট স্থানাঙ্কে crop করে `Assets/`-এ লেখে এবং PNG-ভিত্তিক `.ico` (16–256) বানায়। ব্যবহারকারীর মূল ফাইল কখনো বদলায় না; পুনরায় চালালে একই ফল।
- App Logo-র চার কোণের সাদা পটভূমি flood-fill দিয়ে স্বচ্ছ করা হয়েছে — লোগোর ভেতরের রঙ ও অনুপাত অপরিবর্তিত।
- Creative Coading লোগো শুধু আকার পরিবর্তন (resize) — কোনো রঙ/অনুপাত পরিবর্তন নয়।

## D-014 — আইকন ও Font (2026-12-17)

- Noto Sans Bengali (৬টি Weight, SIL OFL 1.1) App-এর ভেতরে Resource হিসেবে — ব্যবহারকারীর কম্পিউটারে Font ইনস্টল করা না থাকলেও বাংলা যুক্তাক্ষর সঠিক দেখাবে। ল্যাটিন অক্ষরের জন্য Segoe UI fallback।
- আইকন: কিছু Geometry Google Material Icons (Apache-2.0) থেকে; পদ্ম, কলস, প্রদীপ, Sparkles নিজস্ব আঁকা। সব Vector — যেকোনো DPI-তে ঝকঝকে।

## D-015 — Settings মেনুতে অস্থায়ী থিম Gallery (2026-12-17)

- Phase 11-এর আগে পর্যন্ত "সেটিংস" মেনু "থিম ও UI উপাদান" পাতা দেখায় — সেখানে থিম ও লেখার আকার বাস্তবে বদলানো যায় এবং প্রতিটি বোতাম/টাইল কার্যকর। অন্য মেনু "এই অংশ তৈরি হচ্ছে" ও পরিকল্পিত Phase দেখায় — কোনো Dummy বোতাম নেই।
- Gallery-র নমুনা কার্ডে কোনো তারিখ/তিথি/সময় দেখানো হয় না, যাতে নমুনাকে পঞ্জিকার তথ্য বলে ভুল না হয়।

## D-016 — SQLite Phase 4-এ আগেভাগে চালু (2026-12-18)

- পরিকল্পনায় Database ছিল Phase 8-এ, কিন্তু First Run Setup-এর পছন্দ (ভাষা, থিম, অবস্থান…) সংরক্ষণ না করলে Setup প্রতিবার দেখাত। তাই Phase 4-এ শুধু `AppSettings` ও `Locations` টেবিল দিয়ে EF Core + Migration চালু করা হয়েছে; বাকি টেবিল নিজ নিজ Phase-এ নতুন Migration হিসেবে যুক্ত হবে।
- `AppSettings` = Key/Value (প্রতি সেটিং এক সারি) — নতুন সেটিং যোগ করতে Schema বদলাতে হয় না; অবৈধ/অচেনা সংরক্ষিত মান পড়লে ডিফল্টে ফেরে, লেখার আগে যাচাই হয়, লেখা Transaction-এ।
- `Locations`-এ অক্ষাংশ/দ্রাঘিমা/উচ্চতা/Time Zone-এর জন্য Database-স্তরে CHECK Constraint।
- `--data-dir=<পথ>` Argument দিয়ে আলাদা ডেটা ফোল্ডার — পরীক্ষার সময় ব্যবহারকারীর আসল ডেটা স্পর্শ হয় না।

## D-017 — অবস্থানের তালিকা: GeoNames + বাংলা নামের সম্পূরক (2026-12-18)

- **GeoNames** (CC BY 4.0, Attribution আবশ্যক — Setup-এর অবস্থান ধাপে ও `THIRD_PARTY_LICENSES.md`-এ দেওয়া; About পাতায় Phase 12-এ) অফলাইনে App-এর ভেতরে (`gazetteer.json.gz`, ≈৩৯০ KB): বাংলাদেশ ও পশ্চিমবঙ্গ/ত্রিপুরা/আসাম ১০০০+ জনসংখ্যার সব জনপদ, বাকি ভারত/নেপাল/ভুটান/শ্রীলঙ্কা ৫০০০+, অন্য দেশের ১ লক্ষ+ শহর ও রাজধানী — মোট ≈১২,৩৫০ স্থান, ২৪৪ দেশ, প্রতিটির IANA Time Zone ও উচ্চতা।
- GeoNames-এর বাংলা নাম অসম্পূর্ণ ও অসামঞ্জস্যপূর্ণ ("নদিয়া জেলা", ভুল বানান) → `tools/GazetteerBuilder/bn-supplement.tsv`-এ হাতে যাচাই করা ১৯৮টি বাংলা নাম (পশ্চিমবঙ্গ ও বাংলাদেশের সব জেলা/বিভাগ, ৫০ হাজার+ শহর, প্রধান তীর্থস্থান); সম্পূরক GeoNames-এর ওপর জয়ী। যেখানে বাংলা নাম নেই সেখানে ইংরেজি নাম দেখানো হয় — অনুমান করে লিপ্যন্তর করা হয় না।
- `tools/GazetteerBuilder` পুনরায় চালালে একই ফাইল তৈরি হয়; মূল GeoNames ফাইল Repository-তে রাখা হয়নি।
- তালিকায় না থাকলে ব্যবহারকারী নিজে স্থানাঙ্ক, উচ্চতা ও Time Zone লিখতে পারেন (বাংলা বা ইংরেজি অঙ্ক, দশমিক চিহ্ন `.` বা `,`)।

## D-018 — Windows Location API ও Target Framework (2026-12-18)

- "আমার অবস্থান" বোতাম `Windows.Devices.Geolocation` ব্যবহার করে — এজন্য App-এর TFM `net10.0-windows10.0.19041.0` (SupportedOSPlatformVersion 10.0.17763 → Windows 10 1809+)। অতিরিক্ত NuGet লাগে না।
- শুধু ব্যবহারকারী বোতাম চাপলে চলে; Windows-এর Location Permission না থাকলে Settings খোলার বোতাম দেখায়। App নিজে কোনো Server-এ স্থানাঙ্ক পাঠায় না — প্রাপ্ত স্থানাঙ্ক থেকে নিকটতম স্থান অফলাইন তালিকায় খোঁজা হয়। (Windows নিজে Wi-Fi-ভিত্তিক অবস্থান নির্ণয়ে Microsoft-এর পরিষেবা ব্যবহার করতে পারে — সেটি Windows-এর Privacy সেটিংসের অধীন।)

## D-019 — Splash: প্রকৃত Progress (2026-12-18)

- `StartupPipeline` চারটি বাস্তব ধাপ চালায় — Database (Migration/যাচাই), Settings, Calendar Engine (আজকের প্রকৃত পঞ্জিকা গণনা), এবং প্রথমবার হলে অবস্থানের তালিকা লোড। প্রতিটি ধাপ শেষ হলে তবেই Progress বাড়ে (ওজন অনুযায়ী, কখনো পিছোয় না)।
- কোনো কৃত্রিম বিলম্ব নেই; শুধু ১০০% হওয়ার পর ০.৭ সেকেন্ড "প্রস্তুত" ও আজকের পঞ্জিকা-কার্ড দেখানো হয়, যাতে Splash চোখের পলকে মিলিয়ে না যায়। `--tray` দিয়ে চালু হলে Splash দেখায় না।
- সংরক্ষিত অবস্থান অব্যবহারযোগ্য হলে কলকাতা, সংরক্ষিত পদ্ধতি অসমর্থিত হলে দৃকসিদ্ধান্ত — Startup কখনো ভাঙে না।

## D-020 — Setup-এ সূর্যসিদ্ধান্ত বিকল্প নিষ্ক্রিয় অবস্থায় (2026-12-18)

- Reference Setup-এ "পশ্চিমবঙ্গের প্রচলিত বাংলা পঞ্জিকা" বিকল্প আছে, কিন্তু সূর্যসিদ্ধান্ত Engine এখনো তৈরি ও যাচাই হয়নি (D-006)। তাই বিকল্পটি দেখানো হয় কিন্তু নির্বাচনযোগ্য নয়, পাশে "শীঘ্রই আসছে — গণনার নিয়ম প্রকাশিত পঞ্জিকার সঙ্গে যাচাই চলছে"। দৃকসিদ্ধান্তই একমাত্র সক্রিয় পদ্ধতি।
- একইভাবে System Tray, অ্যালার্ম বিজ্ঞপ্তি ও Desktop Widget-এর পছন্দ এখন সংরক্ষিত হয়, তবে "শীঘ্রই আসছে" চিহ্নিত — সংশ্লিষ্ট Phase (৯, ১০)-এ কার্যকর হবে।

## D-021 — নষ্ট Database (2026-12-18)

- Startup-এ বিদ্যমান Database-এ `PRAGMA quick_check`; SQLite CORRUPT/NOTADB ত্রুটি `DatabaseCorruptException`-এ রূপান্তরিত হয়।
- ব্যবহারকারীর **সম্মতি নিয়ে** নষ্ট ফাইলটি (‑wal/‑shm সহ) `sanatan.db.corrupt-<সময়>` নামে সরিয়ে রাখা হয় — মোছা হয় না — তারপর নতুন Database তৈরি হয়। সম্মতি না দিলে App বন্ধ হয়, ফাইল অক্ষত থাকে। (Backup থেকে Restore Phase 11-এ।)

## D-022 — উচ্চতা ও সূর্যোদয় (2026-12-18)

- উচ্চতা Astronomy Engine-এর Observer-এ দেওয়া হয়, যা শুধু বায়ুমণ্ডলীয় প্রতিসরণ সামান্য বদলায়; দিগন্ত-অবনমন (horizon dip) ধরা হয় না, কারণ প্রকাশিত পঞ্জিকা ও আবহাওয়া দপ্তর সমুদ্রপৃষ্ঠের জ্যামিতিক দিগন্ত ধরে। দার্জিলিং (২১২৭ মি)-এও পার্থক্য ১ মিনিটের কম।

## D-023 — Desktop Shortcut: Unicode Shell API (2026-12-18)

- প্রথমে `WScript.Shell` দিয়ে শর্টকাট বানানো হয়েছিল; বাস্তব পরীক্ষায় দেখা গেল এটি ANSI পথে সেভ করে, ফলে "সনাতন দিনপঞ্জি Pro.lnk" নাম "????? ???????? Pro.lnk" হয়ে ব্যর্থ হয়। এখন Windows Shell-এর `IShellLinkW` + `IPersistFile` (Unicode) সরাসরি COM Interop-এ — `Infrastructure/Windows/ShellLink.cs`, বাংলা নামের Integration Test সহ।
- Setup-এ "ডেস্কটপে শর্টকাট" ডিফল্টে **বন্ধ**: Installer-এই এই বিকল্প থাকবে, ব্যবহারকারী সেখানে না চাইলে App নিজে থেকে তৈরি করবে না। "Windows চালু হলে চালু" ডিফল্টে বন্ধ; চালু করলে শুধু `HKCU\…\Run` (Admin লাগে না), বন্ধ করলে মুছে ফেলা হয়।
