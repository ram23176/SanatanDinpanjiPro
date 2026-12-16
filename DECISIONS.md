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
