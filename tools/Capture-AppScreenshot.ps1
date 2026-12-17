<#
.SYNOPSIS
  অ্যাপ চালিয়ে মূল জানালার Screenshot নেয় (UI যাচাইয়ের জন্য), তারপর অ্যাপ বন্ধ করে।
.EXAMPLE
  .\tools\Capture-AppScreenshot.ps1 -Out shot.png -AppArgs '--theme=Dark','--page=settings'
#>
param(
    [Parameter(Mandatory)][string]$Out,
    [string[]]$AppArgs = @(),
    [int]$WaitSeconds = 6,
    [int]$ScrollNotches = 0,
    [string]$Exe = (Join-Path (Split-Path -Parent $PSScriptRoot) 'src\SanatanDinpanjiPro.App\bin\Debug\net10.0-windows10.0.19041.0\win-x64\SanatanDinpanjiPro.exe')
)
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing
Add-Type @'
using System;
using System.Runtime.InteropServices;
public static class Win32Shot {
    [StructLayout(LayoutKind.Sequential)] public struct RECT { public int Left, Top, Right, Bottom; }
    [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h, out RECT r);
    [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr h);
    [DllImport("user32.dll")] public static extern bool SetProcessDPIAware();
    [DllImport("user32.dll")] public static extern bool SetCursorPos(int x, int y);
    [DllImport("user32.dll")] public static extern void mouse_event(uint flags, uint dx, uint dy, int data, UIntPtr extra);
}
'@
[Win32Shot]::SetProcessDPIAware() | Out-Null

# Debug build framework-dependent; ব্যবহারকারী-ফোল্ডারের .NET (DECISIONS.md D-001) ব্যবহার করতে
$userDotnet = Join-Path $env:USERPROFILE '.dotnet'
if (Test-Path (Join-Path $userDotnet 'dotnet.exe')) { $env:DOTNET_ROOT = $userDotnet }

$p = if ($AppArgs.Count -gt 0) { Start-Process -FilePath $Exe -ArgumentList $AppArgs -PassThru } else { Start-Process -FilePath $Exe -PassThru }
try {
    $deadline = (Get-Date).AddSeconds(30)
    while ($p.MainWindowHandle -eq 0 -and (Get-Date) -lt $deadline) { Start-Sleep -Milliseconds 300; $p.Refresh() }
    if ($p.MainWindowHandle -eq 0) { throw 'Main window did not appear.' }
    Start-Sleep -Seconds $WaitSeconds
    [Win32Shot]::SetForegroundWindow($p.MainWindowHandle) | Out-Null
    Start-Sleep -Milliseconds 500
    $r = New-Object Win32Shot+RECT
    [Win32Shot]::GetWindowRect($p.MainWindowHandle, [ref]$r) | Out-Null
    $w = $r.Right - $r.Left; $h = $r.Bottom - $r.Top
    if ($ScrollNotches -gt 0) {
        # কন্টেন্ট-এলাকার মাঝখানে কার্সর রেখে mouse wheel নিচে
        [Win32Shot]::SetCursorPos($r.Left + [int]($w * 0.6), $r.Top + [int]($h * 0.6)) | Out-Null
        for ($i = 0; $i -lt $ScrollNotches; $i++) { [Win32Shot]::mouse_event(0x0800, 0, 0, -120, [UIntPtr]::Zero); Start-Sleep -Milliseconds 60 }
        Start-Sleep -Milliseconds 700
    }
    $bmp = New-Object System.Drawing.Bitmap $w, $h
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    $g.CopyFromScreen($r.Left, $r.Top, 0, 0, $bmp.Size)
    $bmp.Save($Out, [System.Drawing.Imaging.ImageFormat]::Png)
    $g.Dispose(); $bmp.Dispose()
    "Saved $Out ($w x $h)"
}
finally {
    if (-not $p.HasExited) { $p.CloseMainWindow() | Out-Null; Start-Sleep -Milliseconds 800; if (-not $p.HasExited) { $p.Kill() } }
}
