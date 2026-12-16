# Database Schema — SQLite (EF Core)

- সব টেবিলে `Id INTEGER PRIMARY KEY AUTOINCREMENT` (ব্যতিক্রম উল্লেখিত)।
- সময় UTC-তে `TEXT` (ISO-8601) হিসেবে; স্থানীয় তারিখ `TEXT yyyy-MM-dd`।
- `CreatedAt`, `UpdatedAt` সব ব্যবহারকারী-ডেটার টেবিলে।
- Schema Version: EF Core `__EFMigrationsHistory` + `AppSettings['SchemaVersion']`।

| টেবিল | প্রধান কলাম | Index / FK / Validation |
|---|---|---|
| **AppSettings** | Key (PK, TEXT), Value (TEXT), UpdatedAt | Key ≤ 100 অক্ষর |
| **UserProfiles** | Name, Language (bn/en), DefaultCalendarSystem, Theme, TimeFormat, WeekStartDay, LocationId→Locations, IsActive | FK LocationId; একটিমাত্র IsActive=1 (Partial Unique Index) |
| **Locations** | NameBn, NameEn, Country, State, District, City, Latitude, Longitude, ElevationM, TimeZoneId, IsBuiltIn | Lat −90..90, Lon −180..180 (CHECK); Index (Country, State, City) |
| **CalendarCache** | LocationId, GregorianDate, System, Year, Month, Day, MonthName, PayloadJson, EngineVersion | Unique (LocationId, GregorianDate, System, EngineVersion) |
| **PanchangCache** | LocationId, GregorianDate, Method, PayloadJson (তিথি/নক্ষত্র/যোগ/করণ + শুরু-শেষ), EngineVersion, ComputedAt | Unique (LocationId, GregorianDate, Method, EngineVersion) |
| **FestivalRules** | Code (Unique), NameBn, NameEn, RuleType (SolarDate/LunarTithi/Sankranti/Fixed), RuleJson, Tradition (Smarta/Vaishnava/General), SourceNote, IsVerified, IsBuiltIn | Code Unique |
| **Festivals** | FestivalRuleId→FestivalRules, Year, LocationId, Method, StartUtc, EndUtc, LocalDate, TithiInfo, PujaTimeJson, DescriptionBn, MaterialsBn, ImageKey | Unique (FestivalRuleId, Year, LocationId, Method); Index LocalDate |
| **VratRules** | Code, NameBn, NameEn, RuleJson, Tradition, ParanaRuleJson, RulesBn, SignificanceBn, DietBn, SourceNote, IsVerified | Code Unique |
| **Vrats** | VratRuleId→VratRules, Year, LocationId, Method, LocalDate, TithiStartUtc, TithiEndUtc, ParanaStartUtc, ParanaEndUtc, Tradition | Unique (VratRuleId, LocalDate, LocationId, Method, Tradition) |
| **MuhurtaRules** | Category (Vivaha/Grihapravesh/...), RuleJson (অনুমোদিত তিথি/নক্ষত্র/বার/মাস, বর্জ্য যোগ/করণ), SourceNote, IsVerified | Category Index |
| **Reminders** | Title, Notes, Type, RepeatKind (Once/Daily/Weekly/Monthly/Yearly/BengaliYearly/LunarTithi/Custom), RepeatRuleJson, FirstOccurrenceLocal, TimeOfDay, LeadMinutes, Sound, Volume, IsEnabled, LocationId | Title 1..200; Index IsEnabled |
| **ReminderOccurrences** | ReminderId→Reminders (Cascade), DueUtc, Status (Pending/Fired/Snoozed/Dismissed/Missed), SnoozeUntilUtc | Index (Status, DueUtc); Unique (ReminderId, DueUtc) |
| **ReminderHistory** | ReminderId→Reminders (SetNull), OccurrenceDueUtc, Action (Fired/Snoozed/Dismissed/Missed), ActionAtUtc, TitleSnapshot | Index ActionAtUtc |
| **DiaryEntries** | EntryDate, Title, Category, BodyPlain (অসুরক্ষিত হলে), BodyCipher (BLOB), Nonce, Tag, IsProtected, Mood | Index EntryDate, Category |
| **Notes** | Title, Category, Body/BodyCipher, IsPinned, IsProtected, ImportantDate | Index Category, ImportantDate |
| **Tasks** | Title, IsDone, DueDate, Priority, Category, SortOrder, CompletedAt | Index (IsDone, DueDate) |
| **DateConversionHistory** | Mode, InputText, ResultText, CreatedAt | Index CreatedAt |
| **WidgetSettings** | WidgetType (Unique), IsVisible, Left, Top, Width, Height, MonitorDeviceName, Opacity (0.2–1), AlwaysOnTop, IsLocked, Theme, FontScale, AutoStart | WidgetType Unique |
| **WallpaperSettings** | IsRotationEnabled, IntervalMinutes, CategoriesCsv, CurrentPath, PerMonitor, LastChangedUtc, UserConsentAt | একটি সারি |
| **BackupHistory** | FilePath, CreatedAt, Kind (Manual/Auto/Safety), SizeBytes, Sha256, IsEncrypted, VerifiedOk, Note | Index CreatedAt |
| **LicenseInfo** | Edition (Free), LicenseKeyHash, ActivatedAt, ExpiresAt, FeaturesJson | একটি সারি; Free Edition-এ কোনো বাধা নেই |
| **AppLogs** | Level, Category, Message, Exception, CreatedAt | Index CreatedAt; ৩০ দিনের বেশি পুরোনো স্বয়ংক্রিয় মুছে ফেলা |
| **SecuritySettings** | PinHash, PinSalt, PinIterations, WrappedDataKey, WrapNonce, WrapTag, FailedAttempts, LockedUntilUtc | একটি সারি (PIN প্লেইন টেক্সটে নেই) |

## Backup ফাইল (.sdpb)

ZIP কন্টেইনার:
```
manifest.json   { format: "sdpb", version: 1, appVersion, schemaVersion, createdAt, encrypted, files:[{name, sha256}] }
sanatan.db      (SQLite Online Backup API দিয়ে তৈরি সুসংগত কপি)
settings.json
```
Encrypted হলে `payload.bin` = AES-256-GCM(ZIP), Header-এ salt/nonce/iteration। Restore-এর আগে: manifest ও SHA-256 যাচাই → `PRAGMA integrity_check` → বর্তমান DB-র Safety Backup → প্রতিস্থাপন।
