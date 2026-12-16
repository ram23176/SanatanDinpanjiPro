<#
.SYNOPSIS
  U.S. Naval Observatory (USNO) Astronomical Applications API থেকে সূর্যোদয়/সূর্যাস্ত/চন্দ্রোদয়/চন্দ্রাস্ত
  এবং অমাবস্যা/পূর্ণিমার সময় সংগ্রহ করে tests/CalendarTests/Fixtures/-এ সংরক্ষণ করে।
  USNO সময় মিনিট পর্যন্ত (রাউন্ড করা) দেয়। শুধু শহরের স্থানাঙ্ক ও তারিখ পাঠানো হয়।
#>
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$outDir = Join-Path $root 'tests\CalendarTests\Fixtures'
New-Item -ItemType Directory -Force $outDir | Out-Null

$cities = @(
    @{ name = 'Kolkata'; lat = 22.5726; lon = 88.3639; tz = 5.5 },
    @{ name = 'Delhi';   lat = 28.6139; lon = 77.2090; tz = 5.5 },
    @{ name = 'Dhaka';   lat = 23.8103; lon = 90.4125; tz = 6.0 }
)
$dates = @()
foreach ($m in 1..12) { $dates += [datetime]::new(2026, $m, 1); $dates += [datetime]::new(2026, $m, 16) }
$dates += [datetime]::new(2000, 3, 20), [datetime]::new(2000, 6, 21), [datetime]::new(2035, 9, 23), [datetime]::new(2035, 12, 22)

$cases = foreach ($c in $cities) {
    foreach ($d in $dates) {
        $ds = $d.ToString('yyyy-MM-dd')
        $u = "https://aa.usno.navy.mil/api/rstt/oneday?date=$ds&coords=$($c.lat),$($c.lon)&tz=$($c.tz)"
        $r = Invoke-RestMethod $u -TimeoutSec 60
        $sun = @{}; $r.properties.data.sundata | ForEach-Object { $sun[$_.phen] = $_.time }
        $moon = @{}; $r.properties.data.moondata | ForEach-Object { $moon[$_.phen] = $_.time }
        [ordered]@{
            city = $c.name; lat = $c.lat; lon = $c.lon; tzHours = $c.tz; date = $ds
            sunrise = $sun['Rise']; sunset = $sun['Set']; moonrise = $moon['Rise']; moonset = $moon['Set']
        }
        Start-Sleep -Milliseconds 250
    }
}
[ordered]@{
    source = 'U.S. Naval Observatory, Astronomical Applications API v4 (rstt/oneday). Times rounded to the minute, local standard time.'
    url = 'https://aa.usno.navy.mil/data/api'
    retrieved = (Get-Date).ToString('yyyy-MM-dd')
    cases = @($cases)
} | ConvertTo-Json -Depth 5 | Set-Content -Encoding utf8 (Join-Path $outDir 'usno_rise_set.json')
"rise/set: $(@($cases).Count) cases"

$phases = foreach ($y in 2000, 2026, 2027, 2045) {
    $p = Invoke-RestMethod "https://aa.usno.navy.mil/api/moon/phases/year?year=$y" -TimeoutSec 60
    $p.phasedata | Where-Object { $_.phase -in 'New Moon', 'Full Moon' } | ForEach-Object {
        [ordered]@{ utc = ('{0:D4}-{1:D2}-{2:D2}T{3}:00Z' -f $_.year, $_.month, $_.day, $_.time); phase = $_.phase }
    }
    Start-Sleep -Milliseconds 250
}
[ordered]@{
    source = 'U.S. Naval Observatory, Astronomical Applications API v4 (moon/phases/year). UT1, rounded to the minute.'
    url = 'https://aa.usno.navy.mil/data/api'
    retrieved = (Get-Date).ToString('yyyy-MM-dd')
    cases = @($phases)
} | ConvertTo-Json -Depth 5 | Set-Content -Encoding utf8 (Join-Path $outDir 'usno_moon_phases.json')
"phases: $(@($phases).Count) cases"
