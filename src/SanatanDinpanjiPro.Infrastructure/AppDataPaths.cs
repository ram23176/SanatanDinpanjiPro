namespace SanatanDinpanjiPro.Infrastructure;

/// <summary>
/// ব্যবহারকারীর ডেটার ফোল্ডার: %LOCALAPPDATA%\SanatanDinpanjiPro (Documentation/ARCHITECTURE.md §৬)।
/// Test ও ডেভেলপারের পরীক্ষার জন্য অন্য Root দেওয়া যায়।
/// </summary>
public sealed class AppDataPaths
{
    public AppDataPaths(string root)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(root);
        Root = Path.GetFullPath(root);
    }

    public static AppDataPaths Default { get; } =
        new(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SanatanDinpanjiPro"));

    public string Root { get; }
    public string DataDir => Path.Combine(Root, "data");
    public string DatabaseFile => Path.Combine(DataDir, "sanatan.db");
    public string LogsDir => Path.Combine(Root, "logs");
    public string BackupsDir => Path.Combine(Root, "backups");
}
