using System.Windows;
using System.Windows.Media;
using SanatanDinpanjiPro.App.ViewModels;

namespace SanatanDinpanjiPro.App.Views;

public partial class SplashWindow : Window
{
    public SplashWindow(SplashViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
        // গোল কোণের ভেতরে ছবি যাতে বাইরে না যায়
        Root.SizeChanged += (_, e) =>
            Root.Clip = new RectangleGeometry(new Rect(e.NewSize), 15, 15);
    }
}
