using SanatanDinpanjiPro.Core.Localization;
using SanatanDinpanjiPro.Core.Models;

namespace UnitTests;

/// <summary>Phase 4: Setup-এ হাতে লেখা অক্ষাংশ/দ্রাঘিমা/উচ্চতা পড়ার নিয়ম।</summary>
public class BengaliNumeralsTests
{
    [Theory]
    [InlineData("22.5726", 22.5726)]
    [InlineData("২২.৫৭২৬", 22.5726)]
    [InlineData("  ৮৮,৩৬৩৯ ", 88.3639)]   // কমা দশমিক চিহ্ন হিসেবে
    [InlineData("-৩৩.৮৬", -33.86)]
    [InlineData("0", 0)]
    [InlineData("২১২৭", 2127)]
    public void TryParseDecimal_AcceptsBengaliAndAsciiDigits(string text, double expected)
    {
        Assert.True(BengaliNumerals.TryParseDecimal(text, out var v));
        Assert.Equal(expected, v, 9);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("abc")]
    [InlineData("1.234.5")]
    [InlineData("1,234.5")]   // হাজারের বিভাজক গ্রহণযোগ্য নয়
    [InlineData("NaN")]
    [InlineData("Infinity")]
    [InlineData("1e400")]     // double সীমার বাইরে → ∞
    public void TryParseDecimal_RejectsInvalidInput(string? text)
    {
        Assert.False(BengaliNumerals.TryParseDecimal(text, out _));
    }

    [Fact]
    public void RoundTrip_AsciiAndBengali()
    {
        Assert.Equal("১৪৩৩", BengaliNumerals.ToBengali(1433));
        Assert.Equal("1433-02-05", BengaliNumerals.ToAscii("১৪৩৩-০২-০৫"));
    }

    [Fact]
    public void UserPreferences_Defaults_MatchSpecification()
    {
        // CLAUDE.md: ডিফল্ট ভাষা বাংলা, ডিফল্ট ক্যালেন্ডার পশ্চিমবঙ্গের হিন্দু বাংলা পঞ্জিকা
        var p = new UserPreferences();
        Assert.Equal(UserPreferences.LanguageBengali, p.Language);
        Assert.True(p.IsBengali);
        Assert.Equal(CalendarSystemKind.WestBengalBengali, p.DefaultCalendar);
        Assert.False(p.IsFirstRunCompleted);
        Assert.False(p.StartWithWindows);   // ব্যবহারকারীর অনুমতি ছাড়া Startup-এ যুক্ত হবে না
    }
}
