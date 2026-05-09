# SmashPro - Setup and Launch Script
# This script sets the necessary environment variables and launches the Android emulator.

$SDK_ROOT = "$HOME\Android\Sdk"
$env:ANDROID_SDK_ROOT = $SDK_ROOT
$env:Path = "$SDK_ROOT\platform-tools;$SDK_ROOT\emulator;$SDK_ROOT\cmdline-tools\latest\bin;" + $env:Path

Write-Host "Checking for Android Emulator..." -ForegroundColor Cyan

$avds = emulator -list-avds
if ($avds.Count -eq 0) {
    Write-Host "No AVD found. Creating 'SmashProDevice'..." -ForegroundColor Yellow
    # Accept licenses first
    & { foreach($i in 1..20) { "y" } } | sdkmanager --licenses
    avdmanager create avd -n SmashProDevice -k "system-images;android-35;google_apis;x86_64" --force
} else {
    $avdName = $avds[0]
    Write-Host "Found emulator: $avdName" -ForegroundColor Green
}

Write-Host "Starting Emulator..." -ForegroundColor Cyan
Start-Process emulator -ArgumentList "-avd $($avds[0] ?? 'SmashProDevice')"

Write-Host "`nSetup Complete!" -ForegroundColor Green
Write-Host "To run the app, use:" -ForegroundColor White
Write-Host "dotnet build -t:Run -f net9.0-android" -ForegroundColor Magenta
