using System.IO;
using System.Windows;
using System.Windows.Threading;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SanatanDinpanjiPro.App.Bootstrapping;
using SanatanDinpanjiPro.App.Services;
using SanatanDinpanjiPro.App.ViewModels;
using SanatanDinpanjiPro.App.Views;
using SanatanDinpanjiPro.Calendar;
using SanatanDinpanjiPro.Core.Abstractions;
using SanatanDinpanjiPro.Core.Models;
using SanatanDinpanjiPro.Infrastructure;
using SanatanDinpanjiPro.Infrastructure.Data;

namespace SanatanDinpanjiPro.App;

/// <summary>
/// চালু-প্রক্রিয়া: Splash (প্রকৃত Initialization) → প্রথমবার হলে First Run Setup → মূল Window।
///
/// কমান্ড-লাইন:
///   --tray            Windows Startup থেকে: Splash ছাড়া, ছোট করা অবস্থায় (Phase 9-এ System Tray)
///   --setup           Setup আবার দেখানো
///   --data-dir=PATH   অন্য ডেটা ফোল্ডার (পরীক্ষা/সহায়তার জন্য)
///   --theme=Dark --lang=en --page=settings   শুধু এই চালুর জন্য দেখার বিকল্প (সংরক্ষিত হয় না)
/// </summary>
public partial class App : Application
{
    /// <summary>Splash-এ "প্রস্তুত" অবস্থা ও আজকের তারিখ পড়ার সময় — Progress সম্পূর্ণ হওয়ার পরে, কৃত্রিম অগ্রগতি নয়।</summary>
    private static readonly TimeSpan ReadyHold = TimeSpan.FromMilliseconds(700);

    private IHost? _host;

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        DispatcherUnhandledException += OnUnhandledException;

        string? Arg(string name) => e.Args.FirstOrDefault(a => a.StartsWith($"--{name}=", StringComparison.OrdinalIgnoreCase))?.Split('=', 2)[1];
        bool Flag(string name) => e.Args.Any(a => string.Equals(a, $"--{name}", StringComparison.OrdinalIgnoreCase));

        AppDataPaths paths;
        try
        {
            paths = Arg("data-dir") is { Length: > 0 } dir ? new AppDataPaths(dir) : AppDataPaths.Default;
        }
        catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException)
        {
            MessageBox.Show(ex.Message, "সনাতন দিনপঞ্জি Pro", MessageBoxButton.OK, MessageBoxImage.Error);
            Shutdown(1);
            return;
        }
        FileLog.Directory = paths.LogsDir;
        FileLog.Info($"Start v{typeof(App).Assembly.GetName().Version} args=[{string.Join(' ', e.Args)}]");

        _host = Host.CreateDefaultBuilder()
            .ConfigureServices(s =>
            {
                s.AddSanatanInfrastructure(paths);
                s.AddSingleton<IPanchangService, PanchangService>();
                s.AddSingleton<ThemeService>();
                s.AddSingleton(LocalizationService.Instance);
                s.AddSingleton<AppState>();
                s.AddSingleton<StartupPipeline>();
                s.AddSingleton<StartupRegistration>();
                s.AddSingleton<DesktopShortcut>();
                s.AddSingleton<DeviceLocator>();
                s.AddTransient<FirstRunViewModel>();
                s.AddSingleton<ShellViewModel>();
                s.AddSingleton<ShellWindow>();
            })
            .Build();
        var sp = _host.Services;
        var theme = sp.GetRequiredService<ThemeService>();

        var trayStart = Flag(StartupRegistration.TrayArgument.TrimStart('-'));
        var splashVm = new SplashViewModel();
        SplashWindow? splash = trayStart ? null : new SplashWindow(splashVm);
        splash?.Show();

        StartupResult? result = await RunPipelineAsync(sp, splashVm, theme, paths, Flag("setup"));
        if (result is null)
        {
            splash?.Close();
            Shutdown(1);
            return;
        }

        if (splash is not null)
        {
            splashVm.ShowToday(result.Today);
            await Task.Delay(ReadyHold);
        }

        // শুধু এই চালুর জন্য দেখার বিকল্প (স্ক্রিনশট/পরীক্ষা)
        if (Enum.TryParse<AppTheme>(Arg("theme"), true, out var t)) theme.ApplyTheme(t);
        if (Arg("lang") is "en" or "bn") LocalizationService.Instance.SetLanguage(Arg("lang")!);

        if (result.NeedsSetup)
        {
            splash?.Close();
            splash = null;
            var setup = new FirstRunWindow(sp.GetRequiredService<FirstRunViewModel>());
            if (setup.ShowDialog() != true)
            {
                FileLog.Info("First run setup cancelled");
                Shutdown(0);
                return;
            }
        }

        var shell = sp.GetRequiredService<ShellWindow>();
        if (Arg("page") is { } page) sp.GetRequiredService<ShellViewModel>().NavigateCommand.Execute(page);
        MainWindow = shell;
        ShutdownMode = ShutdownMode.OnMainWindowClose;
        if (trayStart) shell.WindowState = WindowState.Minimized;
        shell.Show();
        splash?.Close();
        FileLog.Info($"Ready in {result.Elapsed.TotalMilliseconds:0} ms (schema v{result.Database.SchemaVersion}, setup={result.NeedsSetup})");
    }

    /// <summary>Pipeline চালানো; ক্ষতিগ্রস্ত Database হলে ব্যবহারকারীর সম্মতিতে সরিয়ে রেখে একবার আবার চেষ্টা।</summary>
    private static async Task<StartupResult?> RunPipelineAsync(IServiceProvider sp, SplashViewModel progress, ThemeService theme, AppDataPaths paths, bool forceSetup)
    {
        var pipeline = sp.GetRequiredService<StartupPipeline>();
        void ApplyVisuals(UserPreferences p)
        {
            theme.ApplyTheme(Enum.TryParse<AppTheme>(p.Theme, out var t) ? t : AppTheme.Golden);
            theme.ApplyFontScale(p.FontScale);
            LocalizationService.Instance.SetLanguage(p.Language);
        }

        for (var attempt = 0; ; attempt++)
        {
            try
            {
                return await pipeline.RunAsync(progress, ApplyVisuals, forceSetup);
            }
            catch (DatabaseCorruptException ex) when (attempt == 0)
            {
                FileLog.Error("Database corrupt", ex);
                var L = LocalizationService.Instance;
                var answer = MessageBox.Show(string.Format(L["Startup.DbCorrupt"], ex.DatabasePath), L["App.NameFull"],
                    MessageBoxButton.YesNo, MessageBoxImage.Error, MessageBoxResult.No);
                if (answer != MessageBoxResult.Yes) return null;
                try
                {
                    var moved = DatabaseInitializer.QuarantineDatabase(paths);
                    FileLog.Info($"Corrupt database moved to {moved}");
                }
                catch (Exception moveEx) when (moveEx is IOException or UnauthorizedAccessException)
                {
                    FileLog.Error("Quarantine database", moveEx);
                    MessageBox.Show(moveEx.Message, L["App.NameFull"], MessageBoxButton.OK, MessageBoxImage.Error);
                    return null;
                }
            }
            catch (Exception ex) when (ex is not OutOfMemoryException)
            {
                FileLog.Error("Startup failed", ex);
                var L = LocalizationService.Instance;
                MessageBox.Show(string.Format(L["Startup.Failed"], ex.Message, paths.LogsDir), L["App.NameFull"], MessageBoxButton.OK, MessageBoxImage.Error);
                return null;
            }
        }
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _host?.Dispose();
        Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
        base.OnExit(e);
    }

    private static void OnUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        // Phase 8-এ AppLogs টেবিলেও যাবে
        FileLog.Error("Unhandled", e.Exception);
        MessageBox.Show(e.Exception.Message, "সনাতন দিনপঞ্জি Pro — ত্রুটি", MessageBoxButton.OK, MessageBoxImage.Error);
        e.Handled = true;
    }
}
