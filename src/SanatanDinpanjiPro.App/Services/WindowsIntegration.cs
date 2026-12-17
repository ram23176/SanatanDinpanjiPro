using System.IO;
using System.Runtime.InteropServices;
using Microsoft.Win32;
using SanatanDinpanjiPro.Infrastructure.Windows;
using Windows.Devices.Geolocation;

namespace SanatanDinpanjiPro.App.Services;

/// <summary>
/// "Windows চালু হলে স্বয়ংক্রিয়ভাবে চালু" — শুধু বর্তমান ব্যবহারকারীর HKCU\...\Run (Admin লাগে না)।
/// ব্যবহারকারী চালু করলে তবেই লেখা হয়; বন্ধ করলে মুছে ফেলা হয়।
/// </summary>
public sealed class StartupRegistration
{
    private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    public const string ValueName = "SanatanDinpanjiPro";
    public const string TrayArgument = "--tray";

    public static string CurrentExecutable =>
        Environment.ProcessPath ?? throw new InvalidOperationException("Executable path unavailable.");

    public bool IsEnabled()
    {
        using var key = Registry.CurrentUser.OpenSubKey(RunKey, false);
        return key?.GetValue(ValueName) is string s && s.Contains(CurrentExecutable, StringComparison.OrdinalIgnoreCase);
    }

    public void Set(bool enabled)
    {
        using var key = Registry.CurrentUser.CreateSubKey(RunKey, true);
        if (enabled) key.SetValue(ValueName, $"\"{CurrentExecutable}\" {TrayArgument}", RegistryValueKind.String);
        else if (key.GetValue(ValueName) is not null) key.DeleteValue(ValueName, false);
    }
}

/// <summary>
/// ডেস্কটপে শর্টকাট (.lnk) তৈরি — Windows Shell-এর Unicode ইন্টারফেস IShellLinkW + IPersistFile দিয়ে।
/// (WScript.Shell ANSI পথে সেভ করে, তাই বাংলা ফাইলনাম "????" হয়ে ব্যর্থ হয় — DECISIONS.md D-023)
/// </summary>
public sealed class DesktopShortcut
{
    public const string FileName = "সনাতন দিনপঞ্জি Pro.lnk";

    public static string ShortcutPath =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), FileName);

    public bool Exists() => File.Exists(ShortcutPath);

    public void Create() => ShellLink.Create(ShortcutPath, StartupRegistration.CurrentExecutable,
        description: "Sanatan Dinpanji Pro — বাংলা (হিন্দু পঞ্জিকা) ও ইংরেজি ক্যালেন্ডার");
}

public enum LocateStatus
{
    Ok,
    Denied,
    Unavailable,
    TimedOut,
    Failed,
}

/// <summary>
/// Windows Location Service থেকে বর্তমান স্থানাঙ্ক — শুধু ব্যবহারকারী বোতাম চাপলে।
/// অ্যাপ এই স্থানাঙ্ক কোথাও পাঠায় না; শুধু অফলাইন তালিকার নিকটতম শহর খুঁজতে ব্যবহার করে।
/// </summary>
public sealed class DeviceLocator
{
    public async Task<(LocateStatus Status, double Latitude, double Longitude, double AccuracyMeters)> LocateAsync(CancellationToken ct = default)
    {
        try
        {
            var access = await Geolocator.RequestAccessAsync().AsTask(ct);
            if (access != GeolocationAccessStatus.Allowed) return (LocateStatus.Denied, 0, 0, 0);

            var locator = new Geolocator { DesiredAccuracy = PositionAccuracy.Default };
            if (locator.LocationStatus == PositionStatus.Disabled) return (LocateStatus.Denied, 0, 0, 0);
            if (locator.LocationStatus == PositionStatus.NotAvailable) return (LocateStatus.Unavailable, 0, 0, 0);

            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
            timeout.CancelAfter(TimeSpan.FromSeconds(20));
            var pos = await locator.GetGeopositionAsync(TimeSpan.FromMinutes(10), TimeSpan.FromSeconds(15)).AsTask(timeout.Token);
            var c = pos.Coordinate.Point.Position;
            return (LocateStatus.Ok, c.Latitude, c.Longitude, pos.Coordinate.Accuracy);
        }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested)
        {
            return (LocateStatus.TimedOut, 0, 0, 0);
        }
        catch (UnauthorizedAccessException)
        {
            return (LocateStatus.Denied, 0, 0, 0);
        }
        catch (Exception ex) when (ex is COMException or InvalidOperationException or TimeoutException)
        {
            return (LocateStatus.Failed, 0, 0, 0);
        }
    }

    /// <summary>Windows Settings-এর Location পাতা খোলে (ব্যবহারকারী নিজে চালু করবেন)।</summary>
    public static void OpenLocationSettings() =>
        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("ms-settings:privacy-location") { UseShellExecute = true });
}

/// <summary>
/// সাধারণ ফাইল লগ: %LOCALAPPDATA%\SanatanDinpanjiPro\logs\app-YYYYMMDD.log।
/// Database চালু হওয়ার আগের ত্রুটিও যাতে হারিয়ে না যায় (AppLogs টেবিল Phase 8-এ)।
/// </summary>
public static class FileLog
{
    private static readonly object Gate = new();
    public static string? Directory { get; set; }

    public static void Error(string context, Exception ex) => Write("ERROR", $"{context}: {ex}");

    public static void Info(string message) => Write("INFO", message);

    private static void Write(string level, string message)
    {
        if (Directory is null) return;
        try
        {
            lock (Gate)
            {
                System.IO.Directory.CreateDirectory(Directory);
                File.AppendAllText(Path.Combine(Directory, $"app-{DateTime.Now:yyyyMMdd}.log"),
                    $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [{level}] {message}{Environment.NewLine}");
            }
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }
}
