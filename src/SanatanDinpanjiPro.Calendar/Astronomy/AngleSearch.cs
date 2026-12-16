using CosineKitty;
using SanatanDinpanjiPro.Core.Models;

namespace SanatanDinpanjiPro.Calendar.Astronomy;

/// <summary>একটি একমুখী-বর্ধমান কোণ (যেমন চন্দ্র−সূর্য) কোন মুহূর্তে নির্দিষ্ট মান অতিক্রম করে তা খোঁজে।</summary>
public sealed class AngularQuantity
{
    public AngularQuantity(string name, Func<AstroTime, double> angle, double spanDegrees, double meanRateDegPerDay)
    {
        Name = name;
        Angle = angle;
        SpanDegrees = spanDegrees;
        MeanRateDegPerDay = meanRateDegPerDay;
        Count = (int)Math.Round(360.0 / spanDegrees);
    }

    public string Name { get; }
    public Func<AstroTime, double> Angle { get; }
    public double SpanDegrees { get; }
    public double MeanRateDegPerDay { get; }
    public int Count { get; }

    public static readonly AngularQuantity Tithi = new("Tithi", SkyPositions.Elongation, 12.0, 12.19);
    public static readonly AngularQuantity Karana = new("Karana", SkyPositions.Elongation, 6.0, 12.19);
    public static readonly AngularQuantity Nakshatra = new("Nakshatra", SkyPositions.MoonSidereal, 360.0 / 27.0, 13.18);
    public static readonly AngularQuantity Yoga = new("Yoga", SkyPositions.YogaAngle, 360.0 / 27.0, 14.17);
    public static readonly AngularQuantity MoonRashi = new("MoonRashi", SkyPositions.MoonSidereal, 30.0, 13.18);
    public static readonly AngularQuantity SunRashi = new("SunRashi", SkyPositions.SunSidereal, 30.0, 0.9856);

    /// <summary>এই মুহূর্তে কোন অংশ (1-ভিত্তিক) চলছে।</summary>
    public int IndexAt(DateTime utc)
    {
        var a = Angle(SkyPositions.ToAstroTime(utc));
        var i = (int)Math.Floor(a / SpanDegrees);
        return Math.Clamp(i, 0, Count - 1) + 1;
    }

    /// <summary>এই মুহূর্তে চলমান অংশ, তার শুরু ও শেষসহ।</summary>
    public TimedElement ElementAt(DateTime utc)
    {
        var a = Angle(SkyPositions.ToAstroTime(utc));
        var i = Math.Clamp((int)Math.Floor(a / SpanDegrees), 0, Count - 1);
        var startTarget = i * SpanDegrees;
        var endTarget = (i + 1) * SpanDegrees;
        var start = FindCrossing(startTarget, utc.AddDays(-(a - startTarget) / MeanRateDegPerDay));
        var end = FindCrossing(endTarget, utc.AddDays((endTarget - a) / MeanRateDegPerDay));
        return new TimedElement(i + 1, start, end);
    }

    /// <summary>[fromUtc, toUtc) সময়ে যেসব অংশ চলে — প্রথমটি fromUtc মুহূর্তে চলমান।</summary>
    public IReadOnlyList<TimedElement> ElementsBetween(DateTime fromUtc, DateTime toUtc)
    {
        var list = new List<TimedElement>(3);
        var e = ElementAt(fromUtc);
        list.Add(e);
        var guard = 0;
        while (e.EndUtc < toUtc && guard++ < 10)
        {
            var nextIndex = e.Index % Count + 1;
            var endTarget = nextIndex * SpanDegrees;
            var end = FindCrossing(endTarget, e.EndUtc.AddDays(SpanDegrees / MeanRateDegPerDay));
            e = new TimedElement(nextIndex, e.EndUtc, end);
            list.Add(e);
        }
        return list;
    }

    /// <summary>কোণটি targetDeg-এ পৌঁছানোর মুহূর্ত (guessUtc-এর নিকটতম)। নির্ভুলতা ≈ ০.১ সেকেন্ড।</summary>
    public DateTime FindCrossing(double targetDeg, DateTime guessUtc)
    {
        var t = SkyPositions.ToAstroTime(guessUtc);
        const double probe = 1.0 / 24.0; // ১ ঘণ্টা
        for (var iter = 0; iter < 60; iter++)
        {
            var a = Angle(t);
            var diff = AngleMath.Norm180(a - targetDeg);
            var a2 = Angle(t.AddDays(probe));
            var rate = AngleMath.Norm180(a2 - a) / probe;
            if (rate <= 0 || double.IsNaN(rate)) rate = MeanRateDegPerDay;
            var step = -diff / rate;
            // অস্বাভাবিক বড় লাফ ঠেকাতে
            var maxStep = 0.6 * 360.0 / MeanRateDegPerDay / 2;
            step = Math.Clamp(step, -maxStep, maxStep);
            t = t.AddDays(step);
            if (Math.Abs(step) < 1.0e-6) // ≈ ০.০৯ সেকেন্ড
                return SkyPositions.ToUtc(t);
        }
        throw new InvalidOperationException($"{Name}: crossing search for {targetDeg}° did not converge near {guessUtc:O}.");
    }
}
