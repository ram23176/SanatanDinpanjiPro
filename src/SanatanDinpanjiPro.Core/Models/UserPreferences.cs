namespace SanatanDinpanjiPro.Core.Models;

public enum TimeFormat
{
    Hour12 = 0,
    Hour24 = 1,
}

/// <summary>
/// ব্যবহারকারীর পছন্দ (First Run Setup ও Settings থেকে)। AppSettings টেবিলে Key/Value হিসেবে সংরক্ষিত।
/// ডিফল্ট মান CLAUDE.md অনুযায়ী: বাংলা ভাষা, পশ্চিমবঙ্গের হিন্দু বাংলা পঞ্জিকা।
/// </summary>
public sealed record UserPreferences
{
    public const string LanguageBengali = "bn";
    public const string LanguageEnglish = "en";

    /// <summary>"bn" অথবা "en"।</summary>
    public string Language { get; init; } = LanguageBengali;

    /// <summary>থিমের নাম: Golden, Saffron, Cream, Maroon, Dark।</summary>
    public string Theme { get; init; } = "Golden";

    /// <summary>লেখার আকারের গুণক, ০.৮৫–১.৪।</summary>
    public double FontScale { get; init; } = 1.0;

    public TimeFormat TimeFormat { get; init; } = TimeFormat.Hour12;

    public CalculationMethod CalculationMethod { get; init; } = CalculationMethod.DrikLahiri;

    public CalendarSystemKind DefaultCalendar { get; init; } = CalendarSystemKind.WestBengalBengali;

    /// <summary>Windows চালু হলে অ্যাপ চালু হবে (HKCU Run)।</summary>
    public bool StartWithWindows { get; init; }

    /// <summary>মূল উইন্ডো বন্ধ করলে System Tray-তে চলতে থাকবে (Phase 9-এ কার্যকর)।</summary>
    public bool KeepRunningInTray { get; init; } = true;

    /// <summary>Desktop Widget দেখানো হবে (Phase 10-এ কার্যকর)।</summary>
    public bool DesktopWidgetEnabled { get; init; }

    /// <summary>অ্যালার্ম ও রিমাইন্ডারের বিজ্ঞপ্তি (Phase 9-এ কার্যকর)।</summary>
    public bool AlarmNotificationsEnabled { get; init; } = true;

    /// <summary>প্রথমবারের Setup কবে শেষ হয়েছে; null হলে Setup দেখাতে হবে।</summary>
    public DateTimeOffset? FirstRunCompletedAt { get; init; }

    public bool IsFirstRunCompleted => FirstRunCompletedAt is not null;

    public bool IsBengali => Language == LanguageBengali;
}
