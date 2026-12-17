using System.ComponentModel;
using System.Windows;
using SanatanDinpanjiPro.App.Controls;
using SanatanDinpanjiPro.App.Services;
using SanatanDinpanjiPro.App.ViewModels;

namespace SanatanDinpanjiPro.App.Views;

/// <summary>First Run Setup। DialogResult true = সম্পন্ন ও সংরক্ষিত; false = ব্যবহারকারী বাতিল করেছেন।</summary>
public partial class FirstRunWindow : Window
{
    private readonly FirstRunViewModel _vm;
    private bool _closingConfirmed;

    public FirstRunWindow(FirstRunViewModel viewModel)
    {
        InitializeComponent();
        DataContext = _vm = viewModel;
        _vm.CloseRequested += OnCloseRequested;
        _vm.MessageRequested += (_, m) => MessageBox.Show(this, m.Message, m.Title, MessageBoxButton.OK, MessageBoxImage.Warning);
        StateChanged += (_, _) => UpdateMaximizeState();
        Closed += (_, _) => _vm.Detach();
    }

    private void OnCloseRequested(object? sender, bool completed)
    {
        if (completed)
        {
            _closingConfirmed = true;
            DialogResult = true;
            return;
        }
        if (ConfirmCancel())
        {
            _closingConfirmed = true;
            DialogResult = false;
        }
    }

    /// <summary>Alt+F4 বা টাস্কবার থেকে বন্ধ করলেও নিশ্চিতকরণ।</summary>
    protected override void OnClosing(CancelEventArgs e)
    {
        if (!_closingConfirmed && !ConfirmCancel()) e.Cancel = true;
        base.OnClosing(e);
    }

    private bool ConfirmCancel()
    {
        var L = LocalizationService.Instance;
        return MessageBox.Show(this, L["Setup.CancelConfirm"], L["Setup.Title"], MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No)
               == MessageBoxResult.Yes;
    }

    private void UpdateMaximizeState()
    {
        var max = WindowState == WindowState.Maximized;
        RootBorder.Margin = max ? new Thickness(7) : new Thickness(0);
        Ui.SetIcon(MaxButton, (System.Windows.Media.Geometry)FindResource(max ? "Icon.Win.Restore" : "Icon.Win.Maximize"));
        MaxButton.ToolTip = LocalizationService.Instance[max ? "Window.Restore" : "Window.Maximize"];
    }

    private void Minimize_Click(object sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;

    private void Maximize_Click(object sender, RoutedEventArgs e) =>
        WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
}
