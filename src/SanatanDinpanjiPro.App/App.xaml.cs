using System.Windows;
using System.Windows.Threading;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SanatanDinpanjiPro.App.Services;
using SanatanDinpanjiPro.App.ViewModels;
using SanatanDinpanjiPro.App.Views;
using SanatanDinpanjiPro.Calendar;
using SanatanDinpanjiPro.Core.Abstractions;

namespace SanatanDinpanjiPro.App;

public partial class App : Application
{
    private IHost? _host;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        DispatcherUnhandledException += OnUnhandledException;

        _host = Host.CreateDefaultBuilder(e.Args)
            .ConfigureServices(s =>
            {
                s.AddSingleton<IPanchangService, PanchangService>();
                s.AddSingleton<ThemeService>();
                s.AddSingleton(LocalizationService.Instance);
                s.AddSingleton<ShellViewModel>();
                s.AddSingleton<ShellWindow>();
            })
            .Build();

        // Phase 4-এ Splash ও First Run Setup এখানে যুক্ত হবে; থিম তখন সংরক্ষিত Settings থেকে আসবে
        // ডেভেলপার/পরীক্ষার বিকল্প: --theme=Dark --page=settings --lang=en
        string? Arg(string name) => e.Args.FirstOrDefault(a => a.StartsWith($"--{name}=", StringComparison.OrdinalIgnoreCase))?.Split('=', 2)[1];
        var theme = Enum.TryParse<AppTheme>(Arg("theme"), true, out var t) ? t : AppTheme.Golden;
        _host.Services.GetRequiredService<ThemeService>().ApplyTheme(theme);
        if (Arg("lang") is "en") LocalizationService.Instance.SetLanguage("en");

        var shell = _host.Services.GetRequiredService<ShellWindow>();
        if (Arg("page") is { } page) _host.Services.GetRequiredService<ShellViewModel>().NavigateCommand.Execute(page);
        MainWindow = shell;
        shell.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _host?.Dispose();
        base.OnExit(e);
    }

    private static void OnUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        // Phase 8-এ AppLogs টেবিলে লগ হবে
        MessageBox.Show(e.Exception.Message, "সনাতন দিনপঞ্জি Pro — ত্রুটি", MessageBoxButton.OK, MessageBoxImage.Error);
        e.Handled = true;
    }
}
