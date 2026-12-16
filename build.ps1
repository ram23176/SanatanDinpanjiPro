<#
.SYNOPSIS
  সনাতন দিনপঞ্জি Pro — Build, Test ও Publish Script।
.EXAMPLE
  .\build.ps1                 # Debug build + সব Test
  .\build.ps1 -Release        # Release build + Test + self-contained win-x64 publish (artifacts\publish)
  .\build.ps1 -SkipTests
#>
param(
    [switch]$Release,
    [switch]$SkipTests
)
$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot

# .NET SDK: প্রথমে ব্যবহারকারী-ফোল্ডারের SDK (D-001), না থাকলে PATH
$userDotnet = Join-Path $env:USERPROFILE '.dotnet\dotnet.exe'
if (Test-Path $userDotnet) {
    $env:DOTNET_ROOT = Split-Path $userDotnet
    $env:PATH = "$env:DOTNET_ROOT;$env:PATH"
}
$env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
$env:DOTNET_NOLOGO = '1'
$dotnet = (Get-Command dotnet -ErrorAction Stop).Source
& $dotnet --version

$config = if ($Release) { 'Release' } else { 'Debug' }

& $dotnet build SanatanDinpanjiPro.sln -c $config
if ($LASTEXITCODE -ne 0) { throw "Build failed ($LASTEXITCODE)" }

if (-not $SkipTests) {
    & $dotnet test SanatanDinpanjiPro.sln -c $config --no-build --logger "trx;LogFileName=results.trx"
    if ($LASTEXITCODE -ne 0) { throw "Tests failed ($LASTEXITCODE)" }
}

if ($Release) {
    $out = Join-Path $PSScriptRoot 'artifacts\publish'
    & $dotnet publish src\SanatanDinpanjiPro.App\SanatanDinpanjiPro.App.csproj -c Release -r win-x64 --self-contained true `
        -p:PublishReadyToRun=true -o $out
    if ($LASTEXITCODE -ne 0) { throw "Publish failed ($LASTEXITCODE)" }
    Write-Host "Published to $out"
}
