using SanatanDinpanjiPro.Infrastructure.Windows;

namespace IntegrationTests;

/// <summary>
/// বাংলা নামের শর্টকাট সত্যিই সেভ হয় কি না (আগে WScript.Shell-এ "?????.lnk" হয়ে ব্যর্থ হতো)।
/// আসল ডেস্কটপ নয় — শুধু একটি অস্থায়ী ফোল্ডারে লেখে।
/// </summary>
public sealed class ShellLinkTests : IDisposable
{
    private readonly string _dir = Path.Combine(Path.GetTempPath(), "sdp-lnk-" + Guid.NewGuid().ToString("N"));

    public ShellLinkTests() => Directory.CreateDirectory(_dir);

    public void Dispose()
    {
        try { Directory.Delete(_dir, true); } catch (IOException) { }
    }

    [Fact]
    public void Create_WithBengaliFileName_SavesAndReadsBack()
    {
        if (!OperatingSystem.IsWindows()) return;   // Windows Shell প্রয়োজন (অ্যাপটি শুধু Windows-এর জন্য)
        var target = Path.Combine(_dir, "লক্ষ্য ফোল্ডার", "SanatanDinpanjiPro.exe");
        Directory.CreateDirectory(Path.GetDirectoryName(target)!);
        File.WriteAllBytes(target, []);
        var link = Path.Combine(_dir, "সনাতন দিনপঞ্জি Pro.lnk");

        ShellLink.Create(link, target, "--tray", "বাংলা বিবরণ");

        Assert.True(File.Exists(link));
        Assert.Single(Directory.GetFiles(_dir, "*.lnk"));
        var (readTarget, args) = ShellLink.Read(link);
        Assert.Equal(target, readTarget, ignoreCase: true);
        Assert.Equal("--tray", args);
    }
}
