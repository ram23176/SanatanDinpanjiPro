using System.Windows;
using SanatanDinpanjiPro.App.Controls;
using SanatanDinpanjiPro.App.ViewModels;

namespace SanatanDinpanjiPro.App.Views;

public partial class ShellWindow : Window
{
    public ShellWindow(ShellViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
        StateChanged += (_, _) => UpdateMaximizeState();
    }

    private void UpdateMaximizeState()
    {
        var max = WindowState == WindowState.Maximized;
        // WindowStyle=None অবস্থায় Maximize করলে জানালা পর্দার বাইরে কিছুটা যায় — সেই অংশ পূরণ
        RootBorder.Margin = max ? new Thickness(7) : new Thickness(0);
        Ui.SetIcon(MaxButton, (System.Windows.Media.Geometry)FindResource(max ? "Icon.Win.Restore" : "Icon.Win.Maximize"));
        MaxButton.ToolTip = Services.LocalizationService.Instance[max ? "Window.Restore" : "Window.Maximize"];
    }

    private void Minimize_Click(object sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;

    private void Maximize_Click(object sender, RoutedEventArgs e) =>
        WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;

    private void Close_Click(object sender, RoutedEventArgs e) => Close();
}
