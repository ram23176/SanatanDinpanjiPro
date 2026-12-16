# সনাতন দিনপঞ্জি Pro (Sanatan Dinpanji Pro)

বাংলা (হিন্দু পঞ্জিকা) ও ইংরেজি ক্যালেন্ডার — Windows 10/11 (x64) Offline Desktop Application।

**Developer:** Creative Coading — Software • Apps • Web • IT Solutions
**Version:** 1.0.0 (উন্নয়নাধীন — অগ্রগতি: [DEVELOPMENT_PROGRESS.md](DEVELOPMENT_PROGRESS.md))

## Build

প্রয়োজন: .NET 10 SDK (x64)।

```powershell
.\build.ps1             # Debug build + সব Test
.\build.ps1 -Release    # Release + Test + self-contained win-x64 publish → artifacts\publish
```

Test রেফারেন্স ডেটা নতুন করে সংগ্রহ করতে (ইন্টারনেট লাগবে):

```powershell
.\tools\Fetch-HorizonsFixtures.ps1
.\tools\Fetch-HorizonsFixtures.ps1 -TimeType TT
.\tools\Fetch-UsnoFixtures.ps1
```

## কাঠামো

| Folder | বিষয় |
|---|---|
| `src/SanatanDinpanjiPro.Core` | Domain Model, Interface, নাম ও বাংলা অঙ্ক |
| `src/SanatanDinpanjiPro.Calendar` | পঞ্জিকা Engine (দৃক, লাহিড়ী), বাংলা/শকাব্দ/বিক্রম/বাংলাদেশ ক্যালেন্ডার |
| `src/SanatanDinpanjiPro.Infrastructure` | SQLite (EF Core), Backup, নিরাপত্তা |
| `src/SanatanDinpanjiPro.Widgets` | Desktop Widget |
| `src/SanatanDinpanjiPro.App` | WPF অ্যাপ্লিকেশন |
| `tests/` | Unit, Calendar Accuracy, Integration Test |
| `Documentation/` | Architecture, Database Schema, Validation Plan, Accuracy Report, License |

গুরুত্বপূর্ণ সিদ্ধান্ত: [DECISIONS.md](DECISIONS.md)
