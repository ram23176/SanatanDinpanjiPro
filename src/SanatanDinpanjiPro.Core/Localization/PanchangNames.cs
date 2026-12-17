using System.Text;

namespace SanatanDinpanjiPro.Core.Localization;

/// <summary>পঞ্জিকার নামসমূহ (বাংলা ও ইংরেজি)। সব Index 1-ভিত্তিক।</summary>
public static class PanchangNames
{
    private static readonly string[] TithiBn =
    [
        "প্রতিপদ", "দ্বিতীয়া", "তৃতীয়া", "চতুর্থী", "পঞ্চমী", "ষষ্ঠী", "সপ্তমী", "অষ্টমী",
        "নবমী", "দশমী", "একাদশী", "দ্বাদশী", "ত্রয়োদশী", "চতুর্দশী",
    ];

    private static readonly string[] TithiEn =
    [
        "Pratipada", "Dwitiya", "Tritiya", "Chaturthi", "Panchami", "Shashthi", "Saptami", "Ashtami",
        "Navami", "Dashami", "Ekadashi", "Dwadashi", "Trayodashi", "Chaturdashi",
    ];

    private static readonly string[] NakshatraBn =
    [
        "অশ্বিনী", "ভরণী", "কৃত্তিকা", "রোহিণী", "মৃগশিরা", "আর্দ্রা", "পুনর্বসু", "পুষ্যা", "অশ্লেষা",
        "মঘা", "পূর্বফাল্গুনী", "উত্তরফাল্গুনী", "হস্তা", "চিত্রা", "স্বাতী", "বিশাখা", "অনুরাধা", "জ্যেষ্ঠা",
        "মূলা", "পূর্বাষাঢ়া", "উত্তরাষাঢ়া", "শ্রবণা", "ধনিষ্ঠা", "শতভিষা", "পূর্বভাদ্রপদ", "উত্তরভাদ্রপদ", "রেবতী",
    ];

    private static readonly string[] NakshatraEn =
    [
        "Ashwini", "Bharani", "Krittika", "Rohini", "Mrigashira", "Ardra", "Punarvasu", "Pushya", "Ashlesha",
        "Magha", "Purva Phalguni", "Uttara Phalguni", "Hasta", "Chitra", "Swati", "Vishakha", "Anuradha", "Jyeshtha",
        "Mula", "Purva Ashadha", "Uttara Ashadha", "Shravana", "Dhanishtha", "Shatabhisha", "Purva Bhadrapada", "Uttara Bhadrapada", "Revati",
    ];

    private static readonly string[] YogaBn =
    [
        "বিষ্কম্ভ", "প্রীতি", "আয়ুষ্মান", "সৌভাগ্য", "শোভন", "অতিগণ্ড", "সুকর্মা", "ধৃতি", "শূল",
        "গণ্ড", "বৃদ্ধি", "ধ্রুব", "ব্যাঘাত", "হর্ষণ", "বজ্র", "সিদ্ধি", "ব্যতীপাত", "বরীয়ান",
        "পরিঘ", "শিব", "সিদ্ধ", "সাধ্য", "শুভ", "শুক্ল", "ব্রহ্মা", "ঐন্দ্র", "বৈধৃতি",
    ];

    private static readonly string[] YogaEn =
    [
        "Vishkambha", "Priti", "Ayushman", "Saubhagya", "Shobhana", "Atiganda", "Sukarma", "Dhriti", "Shula",
        "Ganda", "Vriddhi", "Dhruva", "Vyaghata", "Harshana", "Vajra", "Siddhi", "Vyatipata", "Variyan",
        "Parigha", "Shiva", "Siddha", "Sadhya", "Shubha", "Shukla", "Brahma", "Indra", "Vaidhriti",
    ];

    // করণ: ৭টি চর (Bava..Vishti) ও ৪টি স্থির (Shakuni, Chatushpada, Naga, Kimstughna)
    private static readonly string[] KaranaBn = ["বব", "বালব", "কৌলব", "তৈতিল", "গর", "বণিজ", "বিষ্টি", "শকুনি", "চতুষ্পদ", "নাগ", "কিংস্তুঘ্ন"];
    private static readonly string[] KaranaEn = ["Bava", "Balava", "Kaulava", "Taitila", "Gara", "Vanija", "Vishti", "Shakuni", "Chatushpada", "Naga", "Kimstughna"];

    private static readonly string[] RashiBn = ["মেষ", "বৃষ", "মিথুন", "কর্কট", "সিংহ", "কন্যা", "তুলা", "বৃশ্চিক", "ধনু", "মকর", "কুম্ভ", "মীন"];
    private static readonly string[] RashiEn = ["Mesha", "Vrishabha", "Mithuna", "Karka", "Simha", "Kanya", "Tula", "Vrishchika", "Dhanu", "Makara", "Kumbha", "Meena"];

    /// <summary>বাংলা সৌরমাস: 1 = বৈশাখ।</summary>
    private static readonly string[] BengaliMonthBn = ["বৈশাখ", "জ্যৈষ্ঠ", "আষাঢ়", "শ্রাবণ", "ভাদ্র", "আশ্বিন", "কার্তিক", "অগ্রহায়ণ", "পৌষ", "মাঘ", "ফাল্গুন", "চৈত্র"];
    private static readonly string[] BengaliMonthEn = ["Boishakh", "Jyoishtho", "Asharh", "Shrabon", "Bhadro", "Ashwin", "Kartik", "Ogrohayon", "Poush", "Magh", "Falgun", "Choitro"];

    /// <summary>চান্দ্রমাস ও শকাব্দ মাস: 1 = চৈত্র।</summary>
    private static readonly string[] LunarMonthBn = ["চৈত্র", "বৈশাখ", "জ্যৈষ্ঠ", "আষাঢ়", "শ্রাবণ", "ভাদ্র", "আশ্বিন", "কার্তিক", "অগ্রহায়ণ", "পৌষ", "মাঘ", "ফাল্গুন"];
    private static readonly string[] LunarMonthEn = ["Chaitra", "Vaishakha", "Jyeshtha", "Ashadha", "Shravana", "Bhadrapada", "Ashvina", "Kartika", "Margashirsha", "Pausha", "Magha", "Phalguna"];

    private static readonly string[] GregorianMonthBn = ["জানুয়ারি", "ফেব্রুয়ারি", "মার্চ", "এপ্রিল", "মে", "জুন", "জুলাই", "আগস্ট", "সেপ্টেম্বর", "অক্টোবর", "নভেম্বর", "ডিসেম্বর"];

    private static readonly string[] VaraBn = ["রবিবার", "সোমবার", "মঙ্গলবার", "বুধবার", "বৃহস্পতিবার", "শুক্রবার", "শনিবার"];
    private static readonly string[] VaraShortBn = ["রবি", "সোম", "মঙ্গল", "বুধ", "বৃহঃ", "শুক্র", "শনি"];

    public static string Tithi(int index, bool bengali = true)
    {
        if (index is < 1 or > 30) throw new ArgumentOutOfRangeException(nameof(index));
        if (index == 15) return bengali ? "পূর্ণিমা" : "Purnima";
        if (index == 30) return bengali ? "অমাবস্যা" : "Amavasya";
        var i = (index - 1) % 15;
        return bengali ? TithiBn[i] : TithiEn[i];
    }

    public static string TithiWithPaksha(int index, bool bengali = true)
    {
        if (index is 15 or 30) return Tithi(index, bengali);
        var paksha = index <= 15 ? (bengali ? "শুক্ল" : "Shukla") : (bengali ? "কৃষ্ণ" : "Krishna");
        return $"{paksha} {Tithi(index, bengali)}";
    }

    public static string PakshaName(Models.Paksha p, bool bengali = true) => p switch
    {
        Models.Paksha.Shukla => bengali ? "শুক্লপক্ষ" : "Shukla Paksha",
        _ => bengali ? "কৃষ্ণপক্ষ" : "Krishna Paksha",
    };

    public static string Nakshatra(int index, bool bengali = true) => Pick(bengali ? NakshatraBn : NakshatraEn, index);
    public static string Yoga(int index, bool bengali = true) => Pick(bengali ? YogaBn : YogaEn, index);
    public static string Rashi(int index, bool bengali = true) => Pick(bengali ? RashiBn : RashiEn, index);
    public static string BengaliMonth(int month, bool bengali = true) => Pick(bengali ? BengaliMonthBn : BengaliMonthEn, month);
    public static string LunarMonth(int month, bool bengali = true) => Pick(bengali ? LunarMonthBn : LunarMonthEn, month);
    public static string SakaMonth(int month, bool bengali = true) => LunarMonth(month, bengali);
    public static string GregorianMonth(int month, bool bengali = true) =>
        bengali ? Pick(GregorianMonthBn, month) : System.Globalization.CultureInfo.InvariantCulture.DateTimeFormat.GetMonthName(month);

    public static string Vara(DayOfWeek d, bool bengali = true) => bengali ? VaraBn[(int)d] : d.ToString();
    public static string VaraShort(DayOfWeek d, bool bengali = true) => bengali ? VaraShortBn[(int)d] : d.ToString()[..3];

    /// <summary>করণ-স্লট (1–60) থেকে করণের ধরন (1–11)।</summary>
    public static int KaranaType(int slot)
    {
        if (slot is < 1 or > 60) throw new ArgumentOutOfRangeException(nameof(slot));
        return slot switch
        {
            1 => 11,                       // কিংস্তুঘ্ন (শুক্ল প্রতিপদের প্রথমার্ধ)
            58 => 8,                       // শকুনি
            59 => 9,                       // চতুষ্পদ
            60 => 10,                      // নাগ
            _ => ((slot - 2) % 7) + 1,     // বব … বিষ্টি
        };
    }

    public static string Karana(int slot, bool bengali = true) => Pick(bengali ? KaranaBn : KaranaEn, KaranaType(slot));

    private static string Pick(string[] arr, int index1)
    {
        if (index1 < 1 || index1 > arr.Length) throw new ArgumentOutOfRangeException(nameof(index1));
        return arr[index1 - 1];
    }
}

/// <summary>বাংলা অঙ্ক রূপান্তর।</summary>
public static class BengaliNumerals
{
    private const string Digits = "০১২৩৪৫৬৭৮৯";

    public static string ToBengali(string s)
    {
        var sb = new StringBuilder(s.Length);
        foreach (var c in s) sb.Append(c is >= '0' and <= '9' ? Digits[c - '0'] : c);
        return sb.ToString();
    }

    public static string ToBengali(int n) => ToBengali(n.ToString(System.Globalization.CultureInfo.InvariantCulture));

    public static string ToAscii(string s)
    {
        var sb = new StringBuilder(s.Length);
        foreach (var c in s)
        {
            var i = Digits.IndexOf(c);
            sb.Append(i >= 0 ? (char)('0' + i) : c);
        }
        return sb.ToString();
    }

    /// <summary>
    /// ব্যবহারকারীর লেখা দশমিক সংখ্যা পড়ে — বাংলা বা ইংরেজি অঙ্ক, দশমিক চিহ্ন '.' অথবা ','।
    /// হাজারের বিভাজক গ্রহণ করে না (অক্ষাংশ/দ্রাঘিমা/উচ্চতার জন্য অপ্রয়োজনীয় ও বিভ্রান্তিকর)। NaN/∞ বাতিল।
    /// </summary>
    public static bool TryParseDecimal(string? text, out double value)
    {
        value = 0;
        if (string.IsNullOrWhiteSpace(text)) return false;
        var s = ToAscii(text.Trim()).Replace(',', '.');
        return double.TryParse(s, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out value)
               && double.IsFinite(value);
    }
}
