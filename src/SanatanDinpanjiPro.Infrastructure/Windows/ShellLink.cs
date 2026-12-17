using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Text;

namespace SanatanDinpanjiPro.Infrastructure.Windows;

/// <summary>
/// Windows শর্টকাট (.lnk) লেখা/পড়া — Shell-এর Unicode ইন্টারফেস IShellLinkW + IPersistFile দিয়ে।
/// WScript.Shell ANSI পথে সেভ করে বলে বাংলা ফাইলনাম "????" হয়ে ব্যর্থ হয় (DECISIONS.md D-023)।
/// </summary>
[SupportedOSPlatform("windows")]
public static class ShellLink
{
    private const int MaxPath = 32768;

    public static void Create(string linkPath, string targetPath, string arguments = "", string description = "", string? iconPath = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(linkPath);
        ArgumentException.ThrowIfNullOrWhiteSpace(targetPath);
        var link = (IShellLinkW)new ShellLinkCoClass();
        try
        {
            Check(link.SetPath(targetPath));
            Check(link.SetArguments(arguments));
            Check(link.SetWorkingDirectory(Path.GetDirectoryName(targetPath) ?? ""));
            Check(link.SetIconLocation(iconPath ?? targetPath, 0));
            if (description.Length > 0) Check(link.SetDescription(description));
            ((IPersistFile)link).Save(linkPath, true);
        }
        finally
        {
            Marshal.FinalReleaseComObject(link);
        }
    }

    /// <summary>শর্টকাটের লক্ষ্য-পথ ও Arguments (যাচাইয়ের জন্য)।</summary>
    public static (string Target, string Arguments) Read(string linkPath)
    {
        var link = (IShellLinkW)new ShellLinkCoClass();
        try
        {
            ((IPersistFile)link).Load(linkPath, 0 /* STGM_READ */);
            var target = new StringBuilder(MaxPath);
            Check(link.GetPath(target, target.Capacity, IntPtr.Zero, 0x4 /* SLGP_RAWPATH */));
            var args = new StringBuilder(MaxPath);
            Check(link.GetArguments(args, args.Capacity));
            return (target.ToString(), args.ToString());
        }
        finally
        {
            Marshal.FinalReleaseComObject(link);
        }
    }

    private static void Check(int hr) => Marshal.ThrowExceptionForHR(hr);

    [ComImport, Guid("00021401-0000-0000-C000-000000000046")]
    private class ShellLinkCoClass;

    // vtable ক্রম অবশ্যই ShObjIdl_core.h-এর সঙ্গে হুবহু মিলতে হবে
    [ComImport, InterfaceType(ComInterfaceType.InterfaceIsIUnknown), Guid("000214F9-0000-0000-C000-000000000046")]
    private interface IShellLinkW
    {
        [PreserveSig] int GetPath([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder file, int cch, IntPtr findData, uint flags);
        [PreserveSig] int GetIDList(out IntPtr ppidl);
        [PreserveSig] int SetIDList(IntPtr pidl);
        [PreserveSig] int GetDescription([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder name, int cch);
        [PreserveSig] int SetDescription([MarshalAs(UnmanagedType.LPWStr)] string name);
        [PreserveSig] int GetWorkingDirectory([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder dir, int cch);
        [PreserveSig] int SetWorkingDirectory([MarshalAs(UnmanagedType.LPWStr)] string dir);
        [PreserveSig] int GetArguments([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder args, int cch);
        [PreserveSig] int SetArguments([MarshalAs(UnmanagedType.LPWStr)] string args);
        [PreserveSig] int GetHotkey(out short hotkey);
        [PreserveSig] int SetHotkey(short hotkey);
        [PreserveSig] int GetShowCmd(out int showCmd);
        [PreserveSig] int SetShowCmd(int showCmd);
        [PreserveSig] int GetIconLocation([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder iconPath, int cch, out int iconIndex);
        [PreserveSig] int SetIconLocation([MarshalAs(UnmanagedType.LPWStr)] string iconPath, int iconIndex);
        [PreserveSig] int SetRelativePath([MarshalAs(UnmanagedType.LPWStr)] string relPath, uint reserved);
        [PreserveSig] int Resolve(IntPtr hwnd, uint flags);
        [PreserveSig] int SetPath([MarshalAs(UnmanagedType.LPWStr)] string file);
    }

    [ComImport, InterfaceType(ComInterfaceType.InterfaceIsIUnknown), Guid("0000010b-0000-0000-C000-000000000046")]
    private interface IPersistFile
    {
        [PreserveSig] int GetClassID(out Guid classId);
        [PreserveSig] int IsDirty();
        void Load([MarshalAs(UnmanagedType.LPWStr)] string fileName, uint mode);
        void Save([MarshalAs(UnmanagedType.LPWStr)] string fileName, [MarshalAs(UnmanagedType.Bool)] bool remember);
        void SaveCompleted([MarshalAs(UnmanagedType.LPWStr)] string fileName);
        void GetCurFile([MarshalAs(UnmanagedType.LPWStr)] out string fileName);
    }
}
