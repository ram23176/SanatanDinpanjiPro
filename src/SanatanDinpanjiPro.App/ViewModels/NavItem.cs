using System.Windows.Media;

namespace SanatanDinpanjiPro.App.ViewModels;

/// <summary>Sidebar-এর একটি মেনু।</summary>
/// <param name="Key">স্থায়ী শনাক্তকারী (Navigation ও Settings-এ ব্যবহৃত)।</param>
/// <param name="TitleKey">Localization key।</param>
/// <param name="IconKey">Themes/Icons.xaml-এর Geometry key।</param>
/// <param name="PlannedPhase">যে Phase-এ মডিউলটি তৈরি হবে (এখনো তৈরি না হলে দেখানো হয়)।</param>
public sealed record NavItem(string Key, string TitleKey, string IconKey, int PlannedPhase)
{
    public Geometry? Icon => System.Windows.Application.Current?.TryFindResource(IconKey) as Geometry;
}
