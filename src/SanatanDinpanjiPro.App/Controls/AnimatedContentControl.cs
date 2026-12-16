using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace SanatanDinpanjiPro.App.Controls;

/// <summary>Content বদলালে মসৃণ Fade + Slide (Smooth Page Transition)।</summary>
public sealed class AnimatedContentControl : ContentControl
{
    private readonly TranslateTransform _offset = new();

    public AnimatedContentControl()
    {
        RenderTransform = _offset;
    }

    protected override void OnContentChanged(object oldContent, object newContent)
    {
        base.OnContentChanged(oldContent, newContent);
        if (oldContent is null || !IsLoaded) return;
        if (SystemParameters.ClientAreaAnimation == false) return; // Windows "Animation effects" বন্ধ থাকলে সম্মান করা

        var ease = new CubicEase { EasingMode = EasingMode.EaseOut };
        BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(220)) { EasingFunction = ease });
        _offset.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(14, 0, TimeSpan.FromMilliseconds(260)) { EasingFunction = ease });
    }
}
