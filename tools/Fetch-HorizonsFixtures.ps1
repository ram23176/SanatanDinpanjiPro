<#
.SYNOPSIS
  NASA JPL Horizons থেকে সূর্য ও চন্দ্রের apparent ecliptic-of-date longitude সংগ্রহ করে
  tests/CalendarTests/Fixtures/ ফোল্ডারে JSON Fixture হিসেবে সংরক্ষণ করে।
  কোনো ব্যক্তিগত তথ্য পাঠানো হয় না — শুধু Body ও সময়সীমা।
#>
param(
    [string]$Start = '1900-01-01 00:00',
    [string]$Stop  = '2100-12-31 00:00',
    [string]$Step  = '173d',
    [ValidateSet('UT', 'TT')][string]$TimeType = 'UT'
)
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$outDir = Join-Path $root 'tests\CalendarTests\Fixtures'
New-Item -ItemType Directory -Force $outDir | Out-Null

function Get-Horizons([string]$command, [string]$name) {
    $q = [ordered]@{
        format = 'text'; COMMAND = "'$command'"; CENTER = "'500@399'"; MAKE_EPHEM = "'YES'"
        EPHEM_TYPE = "'OBSERVER'"; START_TIME = "'$Start'"; STOP_TIME = "'$Stop'"; STEP_SIZE = "'$Step'"
        QUANTITIES = "'31'"; TIME_TYPE = "'$TimeType'"; CSV_FORMAT = "'YES'"; ANG_FORMAT = "'DEG'"; EXTRA_PREC = "'YES'"
    }
    $qs = ($q.GetEnumerator() | ForEach-Object { "$($_.Key)=$([uri]::EscapeDataString($_.Value))" }) -join '&'
    $text = Invoke-RestMethod "https://ssd.jpl.nasa.gov/api/horizons.api?$qs"
    $lines = $text -split "`n"
    $s = [Array]::IndexOf($lines, ($lines | Where-Object { $_ -match '^\$\$SOE' } | Select-Object -First 1))
    $e = [Array]::IndexOf($lines, ($lines | Where-Object { $_ -match '^\$\$EOE' } | Select-Object -First 1))
    $ephemLine = ($lines | Where-Object { $_ -match 'Target body name|EPHEMERIS / WWW_USER|Ephemeris /' } | Select-Object -First 2) -join ' | '
    $cases = for ($i = $s + 1; $i -lt $e; $i++) {
        $p = $lines[$i].Split(',') | ForEach-Object { $_.Trim() }
        $dt = [datetime]::ParseExact($p[0], 'yyyy-MMM-dd HH:mm', [Globalization.CultureInfo]::InvariantCulture)
        [ordered]@{ utc = $dt.ToString('yyyy-MM-ddTHH:mm:ssZ'); expected = [double]$p[3] }
    }
    $obj = [ordered]@{
        source = "NASA JPL Horizons API, observer table QUANTITIES=31 (apparent ecliptic-of-date longitude, IAU76/80), geocentre 500@399, time scale $TimeType. $ephemLine"
        url = 'https://ssd.jpl.nasa.gov/horizons/'
        retrieved = (Get-Date).ToString('yyyy-MM-dd')
        body = $name
        unit = 'degrees'
        timeScale = $TimeType
        cases = @($cases)
    }
    $path = Join-Path $outDir "horizons_$($name.ToLower())_longitude$(if($TimeType -eq 'TT'){'_tt'}else{''}).json"
    $obj | ConvertTo-Json -Depth 5 | Set-Content -Encoding utf8 $path
    "$name : $($cases.Count) cases -> $path"
}

Get-Horizons '10' 'Sun'
Get-Horizons '301' 'Moon'

