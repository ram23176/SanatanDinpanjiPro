using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace AssetPipeline;

/// <summary>
/// ব্যবহার: dotnet run --project tools/AssetPipeline -- [repoRoot]
/// সব উৎস ও crop-এর মাপ নিচের তালিকায়। উৎস ফাইল কখনো পরিবর্তন করা হয় না।
/// উৎস: ব্যবহারকারীর দেওয়া Assets/ ও UI-References/ (DECISIONS.md D-009)।
/// </summary>
public static class Program
{
    private sealed record Crop(string Source, int X, int Y, int W, int H, string Output, int? MaxWidth = null);

    private static readonly Crop[] Crops =
    [
        // Header ও Sidebar অলংকরণ — 07_Dashboard.png (1672×941)
        new("UI-References/07_Dashboard.png", 248, 40, 245, 140, "Assets/Backgrounds/temple-header.png"),
        new("UI-References/07_Dashboard.png", 14, 44, 222, 108, "Assets/Backgrounds/mandala-top.png"),
        new("UI-References/07_Dashboard.png", 8, 783, 234, 82, "Assets/Backgrounds/mandala-bottom.png"),

        // Splash — 05_Splash_Screen.png (1536×1024)
        new("UI-References/05_Splash_Screen.png", 648, 58, 240, 206, "Assets/Icons/om-emblem.png"),
        new("UI-References/05_Splash_Screen.png", 600, 588, 300, 272, "Assets/Backgrounds/kalash.png"),
        new("UI-References/05_Splash_Screen.png", 925, 625, 180, 212, "Assets/Backgrounds/diya.png"),
        new("UI-References/05_Splash_Screen.png", 225, 688, 345, 148, "Assets/Backgrounds/panjika-books.png"),
        new("UI-References/05_Splash_Screen.png", 1195, 165, 341, 290, "Assets/Backgrounds/temple-large.png"),

        // দেবদেবী / উৎসব
        new("UI-References/09_Festivals.png", 1032, 355, 268, 258, "Assets/Deities/durga.png"),
        new("UI-References/07_Dashboard.png", 1316, 337, 52, 52, "Assets/Deities/thumb-gita-jayanti.png"),
        new("UI-References/07_Dashboard.png", 1316, 398, 52, 52, "Assets/Deities/thumb-sankranti.png"),
        new("UI-References/07_Dashboard.png", 1316, 460, 52, 52, "Assets/Deities/thumb-saraswati.png"),
        new("Assets/Krishna and Radha at Golden Sunrise.png", 400, 0, 880, 600, "Assets/Deities/radhakrishna-header.png", 640),
    ];

    // 09_Festivals.png-এর তালিকার আইকন (প্রতি সারি ≈ ৩৩.৫ px)
    private static readonly (string Name, int CenterY)[] FestivalIcons =
    [
        ("makar-sankranti", 400), ("saraswati-puja", 433), ("shivaratri", 467), ("dol-yatra", 500),
        ("ram-navami", 533), ("hanuman-jayanti", 566), ("akshaya-tritiya", 600), ("ratha-yatra", 633),
        ("janmashtami", 666), ("mahalaya", 701), ("durga-puja", 738), ("lakshmi-puja", 773),
        ("kali-puja", 808), ("jagaddhatri-puja", 845),
    ];

    [STAThread]
    public static int Main(string[] args)
    {
        var root = Path.GetFullPath(args.Length > 0 ? args[0] : FindRepoRoot());
        Console.WriteLine($"Repo: {root}");

        foreach (var c in Crops) Save(Resize(CropOf(Load(root, c.Source), c), c.MaxWidth), Path.Combine(root, c.Output));
        foreach (var (name, cy) in FestivalIcons)
        {
            var c = new Crop("UI-References/09_Festivals.png", 338, cy - 17, 54, 34, $"Assets/Icons/Festivals/{name}.png");
            Save(CropOf(Load(root, c.Source), c), Path.Combine(root, c.Output));
        }

        // App Logo: সাদা পটভূমি (চার কোণ থেকে সংযুক্ত) স্বচ্ছ করা; লোগোর রঙ/অনুপাত অপরিবর্তিত
        var logo = RemoveConnectedWhite(Load(root, "UI-References/01_Logo.png"));
        Save(logo, Path.Combine(root, "Assets/Logos/app-logo.png"));
        foreach (var s in new[] { 512, 256, 128, 64, 32 })
            Save(ResizeTo(logo, s, s), Path.Combine(root, $"Assets/Logos/app-logo-{s}.png"));
        WriteIco(logo, [16, 20, 24, 32, 40, 48, 64, 96, 128, 256], Path.Combine(root, "Assets/Logos/app.ico"));

        // Creative Coading লোগো — হুবহু কপি
        File.Copy(Path.Combine(root, "Assets/icon.png"), Path.Combine(root, "Assets/Logos/creative-coading.png"), true);
        WriteIco(Load(root, "Assets/icon.png"), [16, 32, 48, 256], Path.Combine(root, "Assets/Logos/creative-coading.ico"));

        // পূর্ণ রাধাকৃষ্ণ ছবি — JPEG (আকার কমাতে), Wallpaper ও Splash-এর জন্য
        SaveJpeg(Load(root, "Assets/Krishna and Radha at Golden Sunrise.png"), Path.Combine(root, "Assets/Deities/radhakrishna-golden-sunrise.jpg"), 92);

        Console.WriteLine("Done.");
        return 0;
    }

    private static string FindRepoRoot()
    {
        var d = new DirectoryInfo(AppContext.BaseDirectory);
        while (d is not null && !File.Exists(Path.Combine(d.FullName, "SanatanDinpanjiPro.sln"))) d = d.Parent;
        return d?.FullName ?? throw new InvalidOperationException("Repo root not found; pass it as an argument.");
    }

    private static BitmapSource Load(string root, string rel)
    {
        var img = new BitmapImage();
        img.BeginInit();
        img.UriSource = new Uri(Path.Combine(root, rel));
        img.CacheOption = BitmapCacheOption.OnLoad;
        img.CreateOptions = BitmapCreateOptions.IgnoreColorProfile;
        img.EndInit();
        img.Freeze();
        return new FormatConvertedBitmap(img, PixelFormats.Bgra32, null, 0);
    }

    private static BitmapSource CropOf(BitmapSource src, Crop c)
    {
        var w = Math.Min(c.W, src.PixelWidth - c.X);
        var h = Math.Min(c.H, src.PixelHeight - c.Y);
        return new CroppedBitmap(src, new Int32Rect(c.X, c.Y, w, h));
    }

    private static BitmapSource Resize(BitmapSource src, int? maxWidth) =>
        maxWidth is { } mw && src.PixelWidth > mw
            ? ResizeTo(src, mw, (int)Math.Round(src.PixelHeight * (double)mw / src.PixelWidth))
            : src;

    private static BitmapSource ResizeTo(BitmapSource src, int w, int h)
    {
        var dv = new DrawingVisual();
        RenderOptions.SetBitmapScalingMode(dv, BitmapScalingMode.HighQuality);
        using (var dc = dv.RenderOpen()) dc.DrawImage(src, new Rect(0, 0, w, h));
        var rtb = new RenderTargetBitmap(w, h, 96, 96, PixelFormats.Pbgra32);
        rtb.Render(dv);
        return new FormatConvertedBitmap(rtb, PixelFormats.Bgra32, null, 0);
    }

    /// <summary>চার কোণ থেকে flood-fill করে প্রায়-সাদা পটভূমি স্বচ্ছ করে; সীমানায় নরম (anti-aliased) প্রান্ত।</summary>
    private static BitmapSource RemoveConnectedWhite(BitmapSource src)
    {
        int w = src.PixelWidth, h = src.PixelHeight, stride = w * 4;
        var px = new byte[h * stride];
        src.CopyPixels(px, stride, 0);
        bool IsWhite(int i) => px[i] > 236 && px[i + 1] > 236 && px[i + 2] > 236;

        var bg = new bool[w * h];
        var q = new Queue<(int, int)>();
        foreach (var (x0, y0) in new[] { (0, 0), (w - 1, 0), (0, h - 1), (w - 1, h - 1) })
            if (IsWhite((y0 * w + x0) * 4)) { bg[y0 * w + x0] = true; q.Enqueue((x0, y0)); }
        while (q.Count > 0)
        {
            var (x, y) = q.Dequeue();
            foreach (var (nx, ny) in new[] { (x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1) })
            {
                if (nx < 0 || ny < 0 || nx >= w || ny >= h) continue;
                var k = ny * w + nx;
                if (bg[k] || !IsWhite(k * 4)) continue;
                bg[k] = true;
                q.Enqueue((nx, ny));
            }
        }

        for (var y = 0; y < h; y++)
        for (var x = 0; x < w; x++)
        {
            var k = y * w + x;
            var i = k * 4;
            if (bg[k]) { px[i] = px[i + 1] = px[i + 2] = px[i + 3] = 0; continue; }
            // পটভূমির পাশের হালকা পিক্সেল: সাদা থেকে দূরত্ব অনুযায়ী আংশিক স্বচ্ছতা
            var nearBg = (x > 0 && bg[k - 1]) || (x < w - 1 && bg[k + 1]) || (y > 0 && bg[k - w]) || (y < h - 1 && bg[k + w]);
            if (!nearBg) continue;
            var minC = Math.Min(px[i], Math.Min(px[i + 1], px[i + 2]));
            if (minC > 200) px[i + 3] = (byte)Math.Clamp((255 - minC) * 255 / 55, 0, 255);
        }

        var wb = new WriteableBitmap(w, h, 96, 96, PixelFormats.Bgra32, null);
        wb.WritePixels(new Int32Rect(0, 0, w, h), px, stride, 0);
        wb.Freeze();
        return wb;
    }

    private static byte[] PngBytes(BitmapSource src)
    {
        var enc = new PngBitmapEncoder();
        enc.Frames.Add(BitmapFrame.Create(src));
        using var ms = new MemoryStream();
        enc.Save(ms);
        return ms.ToArray();
    }

    private static void Save(BitmapSource src, string path)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllBytes(path, PngBytes(src));
        Console.WriteLine($"  {path} ({src.PixelWidth}x{src.PixelHeight})");
    }

    private static void SaveJpeg(BitmapSource src, string path, int quality)
    {
        var enc = new JpegBitmapEncoder { QualityLevel = quality };
        enc.Frames.Add(BitmapFrame.Create(new FormatConvertedBitmap(src, PixelFormats.Bgr24, null, 0)));
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        using var fs = File.Create(path);
        enc.Save(fs);
        Console.WriteLine($"  {path}");
    }

    /// <summary>PNG-ভিত্তিক Windows .ico (Vista+)।</summary>
    private static void WriteIco(BitmapSource src, int[] sizes, string path)
    {
        var images = sizes.Select(s => (Size: s, Data: PngBytes(ResizeTo(src, s, s)))).ToList();
        using var fs = File.Create(path);
        using var bw = new BinaryWriter(fs);
        bw.Write((short)0); bw.Write((short)1); bw.Write((short)images.Count);
        var offset = 6 + 16 * images.Count;
        foreach (var (s, data) in images)
        {
            bw.Write((byte)(s >= 256 ? 0 : s)); bw.Write((byte)(s >= 256 ? 0 : s));
            bw.Write((byte)0); bw.Write((byte)0);
            bw.Write((short)1); bw.Write((short)32);
            bw.Write(data.Length); bw.Write(offset);
            offset += data.Length;
        }
        foreach (var (_, data) in images) bw.Write(data);
        Console.WriteLine($"  {path} ({string.Join(",", sizes)})");
    }
}
