# সনাতন দিনপঞ্জি Pro — Master Development Prompt

তুমি একজন Senior Windows Desktop Software Developer, UI/UX Designer, Database Architect এবং Astronomical Calendar Engine Developer হিসেবে কাজ করবে।

আমার জন্য একটি সম্পূর্ণ কার্যকর, আধুনিক, ইনস্টলযোগ্য Windows Desktop Software তৈরি করো।

## ১. সফটওয়্যারের পরিচিতি

- Software Name: সনাতন দিনপঞ্জি Pro
- English Name: Sanatan Dinpanji Pro
- Developer: Creative Coading
- Version: 1.0.0
- Platform: Windows 10 এবং Windows 11 (64-bit)
- Installer: SanatanDinpanjiPro-Setup.exe
- Language: বাংলা ও English
- Default Language: বাংলা
- Application Type: Offline First Desktop Application

সফটওয়্যারটি ভবিষ্যতে নতুন ফিচার যুক্ত করার উপযোগী করে তৈরি করতে হবে।

## ২. Technology Stack

- C#
- .NET 10 LTS
- WPF
- XAML
- MVVM Architecture
- SQLite Database
- Entity Framework Core
- Dependency Injection
- Inno Setup Installer
- Noto Sans Bengali Font
- JSON Localization
- উপযুক্ত লাইসেন্সযুক্ত Astronomical Calculation Engine

সব লাইব্রেরি ব্যবহারের আগে তাদের লাইসেন্স ও Compatibility যাচাই করবে।

## ৩. UI Design Requirements

আমার দেওয়া UI Reference ছবিগুলো ভালোভাবে বিশ্লেষণ করো। সম্পূর্ণ সফটওয়্যার সেই ডিজাইনের সঙ্গে মিল রেখে তৈরি করতে হবে।

নিজের মতো করে সম্পূর্ণ ভিন্ন UI তৈরি করবে না।

### Color Palette

- Primary Maroon: #800000
- Deep Maroon: #4A0000
- Golden: #D4AF37
- Bright Gold: #FFD700
- Saffron: #FF9933
- Cream: #FFF5DC
- Dark Text: #241508

### Design Elements

- সোনালি বর্ডার
- মেরুন Sidebar
- ক্রিম Background
- গেরুয়া Gradient Button
- সনাতনী ফুল ও অলংকরণ
- মন্দিরের ছবি
- রাধাকৃষ্ণের ছবি
- সুন্দর বাংলা Typography
- Custom Icon
- Rounded Card
- Hover Animation
- Smooth Page Transition
- Light Mode
- Dark Mode
- Golden Sanatan Theme

UI কোনো একটি Screenshot হিসেবে ব্যবহার করা যাবে না। প্রতিটি Button, TextBox, Table, Calendar এবং অন্যান্য Control বাস্তব ও কার্যকর WPF Control দিয়ে তৈরি করতে হবে।

বিভিন্ন Screen Resolution এবং Windows DPI Scaling সমর্থন করতে হবে।

## ৪. Branding

আমার দেওয়া Creative Coading-এর আসল icon.png ব্যবহার করবে।

লোগোটি পুনরায় ডিজাইন করবে না। রঙ বা অনুপাত পরিবর্তন করবে না।

Developer Branding:

Creative Coading

Software • Apps • Web • IT Solutions

Creative Coading লোগো ব্যবহার করতে হবে:

- Installation Wizard
- Splash Screen
- About Page
- Uninstall Wizard
- PDF Footer (ঐচ্ছিক)

সনাতন দিনপঞ্জি Pro-এর নিজস্ব Application Logo আলাদা থাকবে।

## ৫. Installation Wizard

আমার দেওয়া Installation UI Reference অনুযায়ী Custom Setup Wizard তৈরি করো।

Installation Steps:

1. Welcome Screen
2. Language Selection
3. License Agreement
4. Installation Location
5. Additional Options
6. Installation Progress
7. Installation Complete

Additional Options:

- Create Desktop Shortcut
- Create Start Menu Shortcut
- Start with Windows
- Launch Application after Installation

Install এবং Uninstall সম্পূর্ণ কার্যকর হতে হবে।

ডিজিটাল সিগনেচার না থাকলে Unsigned EXE Installer তৈরি করবে। Windows SmartScreen বা নিরাপত্তা ব্যবস্থা বাইপাস করবে না।

## ৬. Splash Screen

সফটওয়্যার চালু হলে সুন্দর Splash Screen দেখাবে।

থাকবে:

- সনাতন দিনপঞ্জি Pro Logo
- Creative Coading Logo
- রাধাকৃষ্ণের ছবি
- Version Number
- Loading Progress
- Database Initialization Status
- Calendar Engine Loading Status

প্রকৃত Initialization Progress দেখাতে হবে। অপ্রয়োজনীয় Fake Loading ব্যবহার করবে না।

## ৭. First Time Setup

প্রথমবার সফটওয়্যার চালু করলে Initial Setup Wizard দেখাবে।

ব্যবহারকারী নির্বাচন করতে পারবে:

- বাংলা অথবা English
- দেশ
- রাজ্য
- জেলা
- শহর
- Latitude ও Longitude
- Time Zone
- পঞ্জিকা গণনাপদ্ধতি
- Default Calendar
- Theme
- Start with Windows
- Desktop Widget
- Alarm Notification

Default Calendar হবে পশ্চিমবঙ্গের হিন্দু বাংলা পঞ্জিকা।

ব্যবহারকারী পরবর্তীতে Settings থেকে সব পরিবর্তন করতে পারবে।

## ৮. Main Dashboard

Reference Image অনুযায়ী Main Dashboard তৈরি করো।

Header-এ থাকবে:

- সফটওয়্যারের লোগো
- সনাতন দিনপঞ্জি Pro
- মন্দিরের ছবি
- রাধাকৃষ্ণের ছবি
- বর্তমান সময়

Dashboard-এ থাকবে:

- আজকের বাংলা তারিখ
- আজকের ইংরেজি তারিখ
- বাংলা সন
- বার
- লাইভ ডিজিটাল ঘড়ি
- আজকের তিথি
- নক্ষত্র
- যোগ
- করণ
- পক্ষ
- সূর্যোদয়
- সূর্যাস্ত
- চন্দ্রোদয়
- চন্দ্রাস্ত
- আজকের পূজা
- আজকের ব্রত
- আজকের রিমাইন্ডার
- আগামী উৎসব
- উৎসবের Countdown
- Mini Calendar
- Quick Action Buttons

## ৯. Sidebar Navigation

নিচের Menu তৈরি করতে হবে:

1. ড্যাশবোর্ড
2. ক্যালেন্ডার
3. দৈনিক পঞ্জিকা
4. পূজা-পার্বণ
5. ব্রত ও উপবাস
6. শুভ মুহূর্ত
7. তারিখ রূপান্তর
8. অ্যালার্ম ও রিমাইন্ডার
9. ডায়েরি ও নোট
10. ডেস্কটপ উইজেট
11. প্রিন্ট / PDF
12. ব্যাকআপ ও রিস্টোর
13. সেটিংস
14. অ্যাপের তথ্য

Active Menu গেরুয়া ও গোল্ডেন Highlight দিয়ে দেখাতে হবে।

## ১০. Advanced Calendar Module

বাংলা এবং ইংরেজি ক্যালেন্ডার একই সঙ্গে দেখাতে হবে।

Calendar View:

- Daily View
- Weekly View
- Monthly View
- Yearly View

প্রতিটি তারিখের ঘরে থাকবে:

- বাংলা তারিখ
- ইংরেজি তারিখ
- তিথি
- পূজা-পার্বণ
- ব্রত
- সরকারি ছুটি
- ব্যক্তিগত রিমাইন্ডার

Features:

- Previous Month
- Next Month
- Go to Today
- Jump to Date
- Month Selection
- Year Selection
- Bengali Calendar Mode
- English Calendar Mode
- Dual Calendar Mode
- Festival Filter
- Holiday Filter

যেকোনো তারিখে ক্লিক করলে সেই দিনের বিস্তারিত পঞ্জিকা খুলবে।

## ১১. Hindu Panchang Calculation Engine

এটি সফটওয়্যারের সবচেয়ে গুরুত্বপূর্ণ মডিউল।

বাংলাদেশের সংশোধিত বাংলা ক্যালেন্ডারকে পশ্চিমবঙ্গের হিন্দু বাংলা পঞ্জিকা হিসেবে ব্যবহার করা যাবে না।

আলাদা Calendar Calculation Service তৈরি করো।

সমর্থন করতে হবে:

- পশ্চিমবঙ্গের বাংলা পঞ্জিকা
- দৃকসিদ্ধান্ত পদ্ধতি
- ঐতিহ্যবাহী পঞ্জিকা পদ্ধতি, নির্ভরযোগ্য নিয়ম পাওয়া সাপেক্ষে
- Gregorian Calendar
- শকাব্দ
- বিক্রম সংবৎ
- বাংলাদেশের সংশোধিত বাংলা বর্ষপঞ্জি — পৃথক ঐচ্ছিক পদ্ধতি

গণনা করতে হবে:

- বাংলা মাস ও তারিখ
- সংক্রান্তি
- তিথি শুরু ও শেষ
- নক্ষত্র শুরু ও শেষ
- যোগ
- করণ
- শুক্লপক্ষ
- কৃষ্ণপক্ষ
- সূর্যোদয়
- সূর্যাস্ত
- চন্দ্রোদয়
- চন্দ্রাস্ত
- চন্দ্ররাশি
- সূর্যরাশি
- অধিমাস
- ক্ষয়মাস
- পূর্ণিমা
- অমাবস্যা
- একাদশী
- গ্রহণের তথ্য

স্থানীয় Latitude, Longitude, Time Zone এবং Sunrise অনুযায়ী প্রযোজ্য গণনা করতে হবে।

Swiss Ephemeris বা অন্য উপযুক্ত Astronomical Engine ব্যবহারের আগে লাইসেন্স যাচাই করো।

কোনো পঞ্জিকার তথ্য অনুমান করে তৈরি করবে না। Hardcoded Demo Data-কে বাস্তব পঞ্জিকার তথ্য হিসেবে দেখাবে না।

Reference UI ছবির তারিখ, তিথি ও শুভ সময় শুধুমাত্র ডিজাইনের নমুনা হিসেবে বিবেচনা করবে।

বিশ্বস্ত প্রকাশিত পঞ্জিকার সঙ্গে ফলাফল যাচাই করার জন্য Automated Test তৈরি করবে।

গণনাপদ্ধতি, তথ্যের উৎস এবং সমর্থিত বছরের সীমা ব্যবহারকারীকে দেখাবে।

## ১২. পূজা-পার্বণ মডিউল

প্রধান হিন্দু উৎসবসমূহ অন্তর্ভুক্ত করো:

- দুর্গাপূজা
- কালীপূজা
- লক্ষ্মীপূজা
- সরস্বতী পূজা
- গণেশ চতুর্থী
- বিশ্বকর্মা পূজা
- জন্মাষ্টমী
- রাধাষ্টমী
- রথযাত্রা
- দোলযাত্রা
- মহাশিবরাত্রি
- রামনবমী
- হনুমান জয়ন্তী
- অক্ষয় তৃতীয়া
- মকর সংক্রান্তি
- পয়লা বৈশাখ
- ভাইফোঁটা
- জগদ্ধাত্রী পূজা
- রাস পূর্ণিমা
- মহালয়া

প্রতিটি উৎসবের জন্য থাকবে:

- উৎসবের ছবি
- বাংলা তারিখ
- ইংরেজি তারিখ
- তিথি
- পূজার সময়
- সংক্ষিপ্ত বিবরণ
- পূজার উপকরণ
- রিমাইন্ডার
- Countdown
- Print ও PDF

উৎসবের তারিখ প্রতিবছর প্রযোজ্য পঞ্জিকার নিয়ম অনুযায়ী নির্ধারণ করতে হবে।

## ১৩. ব্রত ও উপবাস

আলাদা Advanced Module তৈরি করো।

থাকবে:

- সমস্ত একাদশী
- পূর্ণিমা
- অমাবস্যা
- প্রদোষ ব্রত
- শিবরাত্রি ব্রত
- সত্যনারায়ণ ব্রত
- অন্যান্য প্রচলিত ব্রত

প্রতিটি ব্রতের বিস্তারিত:

- ব্রতের নাম
- বাংলা ও ইংরেজি তারিখ
- তিথি শুরু
- তিথি শেষ
- পারণের সময়
- প্রচলিত ব্রতের নিয়ম
- ব্রতের মাহাত্ম্য
- প্রচলিত খাদ্যবিধি
- রিমাইন্ডার সেট

স্মার্ত ও বৈষ্ণব একাদশীর নিয়ম পৃথক হলে আলাদা করে দেখাতে হবে।

## ১৪. শুভ মুহূর্ত

নিচের বিভাগগুলো থাকবে:

- বিবাহ
- গৃহপ্রবেশ
- অন্নপ্রাশন
- নামকরণ
- উপনয়ন
- ব্যবসা শুরু
- গৃহ নির্মাণ
- নতুন যানবাহন ক্রয়
- অন্যান্য শুভ কাজ

ব্যবহারকারী কাজের ধরন, অবস্থান ও তারিখের পরিসর নির্বাচন করবে।

ফলাফলে থাকবে:

- বাংলা তারিখ
- ইংরেজি তারিখ
- বার
- শুভ সময়
- তিথি
- নক্ষত্র
- যোগ
- করণ
- প্রযোজ্য পঞ্জিকার নিয়ম

যাচাই করা নিয়ম ছাড়া কোনো শুভ মুহূর্ত তৈরি করবে না।

ব্যক্তিগত জন্মকুণ্ডলীভিত্তিক মুহূর্ত এবং সাধারণ পঞ্জিকাভিত্তিক মুহূর্তের পার্থক্য উল্লেখ করবে।

## ১৫. Date Converter

নিচের Conversion Mode থাকবে:

- English to Bengali
- Bengali to English
- English to Shakabda
- Shakabda to English
- English to Vikram Samvat
- Vikram Samvat to English

অতিরিক্ত Features:

- বার নির্ণয়
- তিথি নির্ণয়
- নক্ষত্র নির্ণয়
- জন্মতারিখ রূপান্তর
- বয়স গণনা
- দুটি তারিখের ব্যবধান
- Conversion History
- Copy Result
- Print / PDF

## ১৬. Alarm & Reminder

সম্পূর্ণ কার্যকর Background Alarm Service তৈরি করো।

Reminder Types:

- সাধারণ রিমাইন্ডার
- পূজা রিমাইন্ডার
- একাদশী রিমাইন্ডার
- ব্রত রিমাইন্ডার
- পারণের রিমাইন্ডার
- জন্মদিন
- জন্মতিথি
- মৃত্যু তিথি
- বাৎসরিক শ্রাদ্ধ
- বিবাহবার্ষিকী
- ব্যক্তিগত কাজ

Repeat Options:

- একবার
- প্রতিদিন
- প্রতি সপ্তাহ
- প্রতি মাস
- প্রতি বছর
- বাংলা তারিখ অনুযায়ী প্রতি বছর
- প্রযোজ্য চন্দ্রতিথি অনুযায়ী
- Custom Repeat

Alarm Sound:

- মন্দিরের ঘণ্টা
- শঙ্খধ্বনি
- সাধারণ অ্যালার্ম
- Custom MP3 / WAV

Features:

- Snooze
- Dismiss
- Test Alarm
- Volume Control
- Desktop Notification
- Popup Notification
- Enable / Disable
- Missed Reminder History

Main Window বন্ধ করলেও System Tray-তে Application চলবে।

Windows Startup, Sleep থেকে Resume এবং System Time পরিবর্তনের পরে Alarm Schedule পুনরায় যাচাই করবে।

কম্পিউটার Shutdown থাকলে অ্যালার্ম বাজানোর মিথ্যা প্রতিশ্রুতি দেবে না। পরবর্তী Startup-এ Missed Reminder দেখাবে।

## ১৭. Desktop Widget

আমার দেওয়া Desktop Widget Reference অনুযায়ী আলাদা WPF Widget Window তৈরি করো।

Widget Types:

- বাংলা ও ইংরেজি তারিখ
- Digital Clock
- Monthly Calendar
- দৈনিক পঞ্জিকা
- আজকের বিশেষ দিন
- আসন্ন পূজা-পার্বণ
- শুভ মুহূর্ত
- উৎসব Countdown
- আজকের রিমাইন্ডার
- Quick Navigation

Widget Settings:

- Show / Hide
- Drag and Drop Position
- Resize
- Opacity Control
- Always on Top (ঐচ্ছিক)
- Lock Position
- Theme Selection
- Font Size
- Auto Start
- Multi-Monitor Support
- Reset Position

মূল সফটওয়্যার বন্ধ থাকলেও Background Process চালু থাকলে Widget চলবে।

## ১৮. Wallpaper Manager

সনাতনী Wallpaper Manager তৈরি করো।

Wallpaper Categories:

- রাধাকৃষ্ণ
- শ্রীকৃষ্ণ
- মহাদেব
- মা দুর্গা
- হনুমানজি
- শ্রী রাম
- গণেশজি
- অন্যান্য দেবদেবী

Features:

- Set Desktop Wallpaper
- Wallpaper Preview
- Custom Wallpaper Add
- Automatic Wallpaper Rotation
- ৫ মিনিট, ১৫ মিনিট, ৩০ মিনিট, ১ ঘণ্টা ও প্রতিদিন পরিবর্তন
- Multi-Monitor Support

শুধু আমার দেওয়া অথবা বৈধভাবে ব্যবহারের অনুমতিপ্রাপ্ত ছবি ব্যবহার করবে।

ব্যবহারকারীর অনুমতি ছাড়া Wallpaper পরিবর্তন করবে না।

## ১৯. ডায়েরি ও নোট

- দৈনিক ডায়েরি
- ব্যক্তিগত নোট
- To-Do List
- গুরুত্বপূর্ণ তারিখ
- Search
- Category
- Edit
- Delete
- PIN Protection
- PDF Export

ব্যক্তিগত তথ্যের জন্য যথাযথ Encryption ব্যবহার করবে। PIN Plain Text হিসেবে Database-এ সংরক্ষণ করবে না।

## ২০. Print & PDF Export

প্রিন্ট ও PDF করা যাবে:

- দৈনিক পঞ্জিকা
- মাসিক ক্যালেন্ডার
- বার্ষিক ক্যালেন্ডার
- পূজা-পার্বণের তালিকা
- একাদশীর তালিকা
- শুভ মুহূর্তের তালিকা
- ব্যক্তিগত রিমাইন্ডার
- ডায়েরি

Print Settings:

- A4
- A5
- Portrait
- Landscape
- Margin
- Print Preview
- Color / Black & White
- Header ও Footer

বাংলা যুক্তাক্ষর এবং Unicode Font সঠিকভাবে PDF-এ Render করতে হবে।

## ২১. Backup & Restore

SQLite Database এবং User Settings-এর সম্পূর্ণ Backup ব্যবস্থা তৈরি করো।

Features:

- Manual Backup
- Automatic Backup
- Backup Location Selection
- Daily Backup
- Weekly Backup
- Backup History
- Restore Backup
- Backup Verification
- Optional Encrypted Backup
- Google Drive Backup — ঐচ্ছিক

Backup File Extension: .sdpb

Restore করার আগে বর্তমান Database-এর Safety Backup নিতে হবে।

Corrupted Backup File থেকে Restore করা যাবে না।

Google Drive Integration-এর জন্য ব্যবহারকারীর অনুমতি এবং প্রয়োজনীয় OAuth Configuration ব্যবহার করবে। Fake Cloud Sync তৈরি করবে না।

## ২২. Settings

Settings বিভাগে থাকবে:

### General

- Language
- Default Calendar
- Location
- Time Zone
- Time Format
- Week Start Day

### Appearance

- Golden Theme
- Saffron Theme
- Cream Theme
- Maroon Theme
- Dark Mode
- Font Size
- UI Scaling

### Panchang

- Calculation Method
- Calendar Rules
- Location
- Festival Rules

### Notification

- Alarm Sound
- Volume
- Popup
- Festival Notification
- Reminder Notification

### System

- Start with Windows
- Minimize to System Tray
- Close to System Tray
- Desktop Widget
- Update Check

### Data

- Backup Location
- Auto Backup
- Restore
- Reset Settings

Reset বা Delete করার আগে Confirmation নিতে হবে।

## ২৩. License Architecture

প্রাথমিকভাবে সফটওয়্যারটি Free Edition হিসেবে তৈরি করো।

ভবিষ্যতে প্রয়োজন হলে License Key এবং Premium Edition যুক্ত করার উপযোগী Modular Architecture রাখবে।

আমার অনুমোদন ছাড়া বাধ্যতামূলক License Activation বা Premium Restriction চালু করবে না।

## ২৪. About Application

Reference Image অনুযায়ী About Page তৈরি করো।

থাকবে:

- Application Logo
- Software Name
- Version
- Release Date
- License Information
- Main Features
- Creative Coading Original Logo
- Developer Information
- Website
- Support Email
- User Manual
- FAQ
- Check for Updates
- Third-party License Information

আমি আসল Website, Email এবং Phone Number না দেওয়া পর্যন্ত কাল্পনিক যোগাযোগের তথ্য ব্যবহার করবে না।

## ২৫. Database Design

SQLite Database-এ প্রয়োজন অনুযায়ী নিচের Table তৈরি করো:

- AppSettings
- UserProfiles
- Locations
- CalendarCache
- PanchangCache
- FestivalRules
- Festivals
- VratRules
- Vrats
- MuhurtaRules
- Reminders
- ReminderOccurrences
- ReminderHistory
- DiaryEntries
- Notes
- Tasks
- DateConversionHistory
- WidgetSettings
- WallpaperSettings
- BackupHistory
- LicenseInfo
- AppLogs

প্রতিটি Table-এ উপযুক্ত Primary Key, Foreign Key, Index এবং Validation থাকবে।

Database Migration এবং Schema Versioning ব্যবহার করবে।

## ২৬. Project Structure

পরিষ্কার Modular Solution তৈরি করো।

SanatanDinpanjiPro/

- src/
  - SanatanDinpanjiPro.App/
  - SanatanDinpanjiPro.Core/
  - SanatanDinpanjiPro.Calendar/
  - SanatanDinpanjiPro.Infrastructure/
  - SanatanDinpanjiPro.Widgets/
- tests/
  - UnitTests/
  - CalendarTests/
  - IntegrationTests/
- Assets/
  - Logos/
  - Icons/
  - Wallpapers/
  - Deities/
  - Backgrounds/
  - Fonts/
  - Sounds/
- UI-References/
- Installer/
- Documentation/
- README.md
- CLAUDE.md
- SanatanDinpanjiPro.sln

প্রয়োজন অনুযায়ী Views, ViewModels, Models, Services, Repositories, Resources এবং Localization Folder তৈরি করবে।

## ২৭. Security & Performance

- SQL Injection প্রতিরোধ
- Input Validation
- Exception Handling
- Error Logging
- Database Transaction
- Safe Backup
- Secure PIN Storage
- Sensitive Data Protection
- Async Data Loading
- Calendar Data Caching
- Low CPU Usage
- Low RAM Usage
- Background Process Optimization
- Offline Support

ব্যবহারকারীর ব্যক্তিগত তথ্য অনুমতি ছাড়া কোনো Server-এ পাঠানো যাবে না।

## ২৮. Development Roadmap

Phase 1: Project Initialization এবং Architecture

Phase 2: Branding, Theme ও Shared UI Components

Phase 3: Calendar Engine Prototype ও Accuracy Test

Phase 4: Splash Screen ও Initial Setup

Phase 5: Dashboard ও Calendar UI

Phase 6: Daily Panchang, Festivals ও Vrats

Phase 7: Muhurta ও Date Converter

Phase 8: SQLite Database, Diary ও Reminder

Phase 9: Background Alarm ও System Tray

Phase 10: Desktop Widgets ও Wallpaper Manager

Phase 11: Settings, Backup ও Restore

Phase 12: Print, PDF ও About Page

Phase 13: Full Testing

Phase 14: Release Build ও Installer

প্রতিটি Phase শেষ হলে Build ও Test করবে। Error থাকলে ঠিক করে তারপর পরবর্তী Phase-এ যাবে।

## ২৯. Final Deliverables

চূড়ান্তভাবে আমাকে দিতে হবে:

- Complete Source Code
- Visual Studio Solution
- Database Migration
- UI Assets
- Application Icon (.ico)
- Release Build
- Windows x64 Executable
- Inno Setup Script
- SanatanDinpanjiPro-Setup.exe
- Uninstaller
- বাংলা User Manual
- Developer Documentation
- Calendar Accuracy Test Report
- Third-party License List
- Build Instructions

সম্ভব হলে Self-contained Windows x64 Release তৈরি করবে, যাতে আলাদাভাবে .NET Runtime Install করতে না হয়।

## ৩০. গুরুত্বপূর্ণ নির্দেশনা

১. প্রথমে আমার দেওয়া UI Reference এবং Assets বিশ্লেষণ করবে।

২. কোনো Button Dummy রাখা যাবে না।

৩. অসম্পূর্ণ Feature-কে সম্পূর্ণ বলে দাবি করবে না।

৪. বাংলা বানান ও যুক্তাক্ষর সঠিক রাখতে হবে।

৫. পঞ্জিকার তথ্যের নির্ভুলতাকে সর্বোচ্চ অগ্রাধিকার দিতে হবে।

৬. প্রয়োজনীয় প্রতিটি File বাস্তবে তৈরি করবে। শুধু Code Example দিয়ে থেমে যাবে না।

৭. Build Error হলে নিজে বিশ্লেষণ করে সমাধান করবে।

৮. আমার অনুমোদন ছাড়া মূল UI Design পরিবর্তন করবে না।

৯. কোনো Paid API বা Paid Library ব্যবহারের আগে অনুমতি নেবে।

১০. প্রকৃত Build ও Test সফল না হলে EXE Installer তৈরি হয়েছে বলে দাবি করবে না।

১১. প্রতিটি Phase-এর অগ্রগতি DEVELOPMENT_PROGRESS.md ফাইলে লিখবে।

১২. গুরুত্বপূর্ণ প্রযুক্তিগত সিদ্ধান্ত DECISIONS.md ফাইলে লিখবে।

এখন প্রথমে Project Folder, UI Reference Images এবং Assets পরীক্ষা করো। এরপর Implementation Plan, Database Schema, Calendar Engine Validation Plan এবং Project Architecture তৈরি করো।

তারপর Phase 1 থেকে বাস্তব Development শুরু করো।