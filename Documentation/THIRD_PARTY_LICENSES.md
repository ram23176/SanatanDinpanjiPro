# Third-party License List

| Component | Version | License | ব্যবহার | যাচাই |
|---|---|---|---|---|
| .NET 10 Runtime / WPF / Windows Forms | 10.0 | MIT | Platform | ✅ |
| CosineKitty.AstronomyEngine (Don Cross) | 2.1.19 | MIT | সূর্য-চন্দ্রের অবস্থান, উদয়-অস্ত, গ্রহণ | ✅ NuGet licenseExpression = MIT (2026-12-16) |
| CommunityToolkit.Mvvm | 8.4.2 | MIT | MVVM | ✅ NuGet licenseExpression = MIT (2026-12-16) |
| Microsoft.Extensions.Hosting | 10.0.16 | MIT | DI, Hosting | ✅ |
| Microsoft.EntityFrameworkCore.Sqlite / Design | 10.0.16 | MIT | SQLite ORM, Migration | ✅ |
| Microsoft.Data.Sqlite.Core (EF Core-এর মাধ্যমে) | 10.0.16 | MIT | SQLite ADO.NET Provider | ✅ NuGet licenseExpression = MIT (2026-12-18) |
| SQLitePCLRaw.bundle_e_sqlite3 / core / lib / provider (EF Core-এর মাধ্যমে) | 2.1.14 | Apache-2.0 | SQLite native binding (e_sqlite3) | ✅ NuGet licenseExpression = Apache-2.0 (2026-12-18) |
| SQLite | — | Public Domain | Database | ✅ |
| xUnit, xunit.runner.visualstudio | 2.9.3 / 3.1.4 | Apache-2.0 | শুধু Test | ✅ |
| Microsoft.NET.Test.Sdk | 17.14.1 | MIT | শুধু Test | ✅ |
| coverlet.collector | 6.0.4 | MIT | শুধু Test | ✅ |
| Noto Sans Bengali (Google / Noto Project) | notofonts.github.io (Regular–Black, ৬টি TTF) | SIL Open Font License 1.1 | বাংলা Font, App-এ Embedded | ✅ লাইসেন্স ফাইল `Assets/Fonts/OFL.txt` (2026-12-17) |
| Google Material Icons (কিছু Path Geometry) | — | Apache-2.0 | UI আইকন (Themes/Icons.xaml) | ✅ (2026-12-17) |
| Microsoft.Extensions.DependencyInjection(.Abstractions) | 10.0.16 | MIT | DI (Infrastructure ও Test) | ✅ |
| Microsoft.EntityFrameworkCore.Design / dotnet-ef (Tool) | 10.0.16 | MIT | শুধু Migration তৈরিতে (Development) | ✅ |
| Microsoft.Windows.SDK.NET.Ref (Windows API Projection — `Windows.Devices.Geolocation`) | 10.0.19041.57 | Microsoft Windows SDK License (https://aka.ms/WinSDKLicenseURL) — বিনামূল্যে; Windows App তৈরি ও সঙ্গে বিতরণের জন্য Microsoft-এর প্রকাশিত | "আমার অবস্থান" বোতাম; `Microsoft.Windows.SDK.NET.dll` App-এর সঙ্গে যায় | ✅ nuspec-এ licenseUrl (2026-12-18) — MIT নয় |
| Inno Setup | 6.x | Inno Setup License (বিনামূল্যে, বাণিজ্যিক ব্যবহারও অনুমোদিত) | Installer তৈরি | Phase 14-এ যাচাই হবে |

## ডেটা (App-এর ভেতরে বিতরণ করা)

| উৎস | License | ব্যবহার | Attribution |
|---|---|---|---|
| **GeoNames** (https://www.geonames.org) — cities1000, cities5000, admin1CodesASCII, admin2Codes, countryInfo, alternateNames (IN, BD) | **Creative Commons Attribution 4.0** | অফলাইন অবস্থানের তালিকা (Infrastructure/Geo/gazetteer.json.gz, 	ools/GazetteerBuilder দিয়ে তৈরি, নির্বাচিত অংশ ও বাংলা নাম সংশোধিত) | Setup-এর অবস্থান ধাপে উৎস দেখানো হয়; About পাতায় Phase 12-এ। "Data © GeoNames, CC BY 4.0; modified (subset, Bengali names curated)." |
| বাংলা স্থাননাম সম্পূরক (	ools/GazetteerBuilder/bn-supplement.tsv) | প্রকল্পের নিজস্ব | GeoNames-এর বাংলা নাম সংশোধন | — |

## রেফারেন্স ডেটা (শুধু Test-এ)

| উৎস | ব্যবহার |
|---|---|
| NASA JPL Horizons (DE441) — U.S. Government work | সূর্য-চন্দ্রের ভোগাংশ যাচাই |
| U.S. Naval Observatory Astronomical Applications API — U.S. Government work | উদয়-অস্ত, চন্দ্রকলা যাচাই |

## বাতিল

| Component | কারণ |
|---|---|
| Swiss Ephemeris | AGPL অথবা পেইড Professional License — অনুমতি ছাড়া ব্যবহার করা হবে না (DECISIONS.md D-003) |
