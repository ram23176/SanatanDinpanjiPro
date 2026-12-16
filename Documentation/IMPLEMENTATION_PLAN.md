# Implementation Plan — সনাতন দিনপঞ্জি Pro 1.0.0

## UI Reference বিশ্লেষণের সারাংশ

| Reference | মূল উপাদান |
|---|---|
| 01_Logo | App Logo — ক্যালেন্ডার, ওঁ, কলস, ত্রিশূল-ডমরু, মন্দির; সোনালি গোলাকার-বর্গ ফ্রেম → App Logo ও .ico (D-009) |
| 02/03/07 Dashboard | শিরোনাম Banner (মন্দির – ওঁ-পদ্ম – "সনাতন দিনপঞ্জি Pro" – রাধাকৃষ্ণ), ৪টি তথ্য-কার্ড (আজকের তারিখ, বাংলা তারিখ, তিথি, সূর্যোদয়/সূর্যাস্ত), মাসিক ক্যালেন্ডার (রবি/শনি লাল), "আজকের পঞ্জিকা" কার্ড, "আসন্ন পূজা-পার্বণ", "আজকের করণীয়" Checklist, ৮টি Quick Action টাইল, নিচে Status Bar (তারিখ, বাংলা, তিথি, অবস্থান, পঞ্জিকা পদ্ধতি, ভাষা) |
| Sidebar | মেরুন Gradient, উপরে-নিচে সোনালি মণ্ডল অলংকরণ, Active আইটেম গেরুয়া-সোনালি Pill |
| 04 Installation | ৭ ধাপের Wizard: স্বাগতম, লাইসেন্স, অবস্থান, অতিরিক্ত কাজ, Progress, সম্পন্ন, First Run; বাম দিকে মন্দির-কলস Artwork |
| 05 Splash | মেরুন ফ্রেম, ওঁ-পদ্ম, শিরোনাম, রাধাকৃষ্ণ, মন্দির, কলস-প্রদীপ, Creative Coading Logo উপরে ডানে, সোনালি Progress Bar + শতাংশ |
| 06 First Run | বাম Artwork প্যানেল, ডানে কার্ড: ভাষা, পঞ্জিকা (প্রচলিত / দৃকসিদ্ধান্ত), অবস্থান + GPS বোতাম, সময়ের ধরন, শুরু করার অপশন, Theme (গোল্ডেন/ডার্ক/লাইট) — ধাপ ১/৩ |
| 08 Monthly Calendar | View Tabs (মাসিক/সাপ্তাহিক/দৈনিক/বার্ষিক/ইভেন্ট তালিকা), মাস-বছর ComboBox, প্রতিটি ঘরে ইংরেজি তারিখ + বাংলা তারিখ + তিথি + আইকন, ডানে "নির্বাচিত দিনের বিস্তারিত" ও "এই মাসের পূজা-পার্বণ", রঙের ব্যাখ্যা, মুদ্রণ/PDF |
| 15 Widget | Transparent ডেস্কটপ Widget — বাংলা মাসিক ক্যালেন্ডার, আজকের তারিখ ও পঞ্চাঙ্গ, আজকের বিশেষ, শুভ মুহূর্ত, পরবর্তী গুরুত্বপূর্ণ দিন, Countdown, Quick Navigation |
| 20 About | App Logo + বর্ণনা, "সংস্করণ ও লাইসেন্স", "মূল বৈশিষ্ট্যসমূহ" Grid, Developer (Creative Coading লোগো), নিচে ৫টি বোতাম |

**লক্ষণীয়:** First Run Reference-এ "পশ্চিমবঙ্গের প্রচলিত বাংলা পঞ্জিকা" ও "দৃকসিদ্ধান্ত পঞ্জিকা" আলাদা বিকল্প। প্রচলিত পঞ্জিকা (গুপ্তপ্রেস, বেণীমাধব শীল) সূর্যসিদ্ধান্ত-ভিত্তিক। তাই ডিফল্ট "প্রচলিত" পদ্ধতির জন্য সূর্যসিদ্ধান্ত Engine প্রয়োজন — নিচে Phase 3b দেখুন।

## Phase-ভিত্তিক কাজ

| Phase | কাজ | যাচাইয়ের মানদণ্ড |
|---|---|---|
| 1 | Solution, ৫টি Project, ৩টি Test Project, Central Package, Manifest (PerMonitorV2), build.ps1, ডকুমেন্টেশন | Build ✅, Test ✅ |
| 2 | Theme ResourceDictionary (৫টি থিম), Noto Sans Bengali, App Logo → .ico/PNG, Reference থেকে ছবি crop, Shared Controls (OrnamentBorder, Card, SidebarButton, GoldButton) | সব থিমে Control রেন্ডার; DPI 100–200% |
| 3 | দৃক Engine (সম্পন্ন প্রোটোটাইপ) + Accuracy Test | স্তর ১ ✅ |
| 3b | সূর্যসিদ্ধান্ত Engine (Burgess অনুবাদ অনুযায়ী মধ্যগতি, মন্দ ও শীঘ্র সংস্কার), বাংলা প্রচলিত তারিখ; প্রকাশিত পঞ্জিকার সঙ্গে মিল না হওয়া পর্যন্ত "পরীক্ষামূলক" | প্রকাশিত পয়লা বৈশাখ/সংক্রান্তির তারিখ মেলা |
| 4 | Splash (প্রকৃত ধাপ: Settings → DB Migration → Engine Warm-up → Today's Panchang), First Run Wizard, Location Database (ভারত/বাংলাদেশের প্রধান শহর) | প্রথম চালুতে Wizard, পরে সরাসরি Dashboard |
| 5 | Shell + Sidebar + Navigation, Dashboard, Monthly/Weekly/Daily/Yearly Calendar | সব কার্ডে প্রকৃত Engine ডেটা |
| 6 | দৈনিক পঞ্জিকা পাতা, Festival Rule Engine (JSON নিয়ম + উৎস), ব্রত/একাদশী (স্মার্ত/বৈষ্ণব) | নিয়ম যাচাই না হলে "যাচাইয়ের অপেক্ষায়" লেবেল |
| 7 | শুভ মুহূর্ত (শুধু উৎসসহ যাচাইকৃত নিয়ম), Date Converter (৬ মোড + বয়স/ব্যবধান + History) | রূপান্তর Round-trip Test |
| 8 | EF Core DbContext, Migration, Repositories, Diary/Notes/Tasks (PIN + AES-GCM), Reminder CRUD | Integration Test (SQLite) |
| 9 | Alarm Scheduler, Tray, Popup/Toast, Snooze, Missed Reminder, Resume/TimeChanged | Scheduler Unit Test |
| 10 | Desktop Widgets (১০ ধরন), Widget Settings, Wallpaper Manager (অনুমতি সাপেক্ষে) | Multi-monitor Position Restore |
| 11 | Settings (৬ বিভাগ), Backup/Restore (.sdpb, SHA-256, integrity_check, Safety Backup, Encrypted) | Corrupt Backup প্রত্যাখ্যান Test |
| 12 | Print/PDF (বাংলা যুক্তাক্ষর যাচাই), About পাতা | PDF-এ যুক্তাক্ষর চোখে পরীক্ষা |
| 13 | সম্পূর্ণ Test, Performance, DPI | সব Test সবুজ |
| 14 | Self-contained win-x64 Publish, .ico, Inno Setup Script (Custom Wizard Page), Uninstaller | প্রকৃত Install/Uninstall পরীক্ষা |
