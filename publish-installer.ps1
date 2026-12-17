# =============================================================================
#  publish-installer.ps1 — Đóng gói bộ cài ClickOnce (setup.exe + .application)
# =============================================================================
#  Chạy từ thư mục gốc solution:
#      powershell -ExecutionPolicy Bypass -File .\publish-installer.ps1
#
#  Kết quả:
#      QuanLyVanTai.UI\bin\Release\net10.0-windows\win-x64\app.publish\
#          setup.exe                       <- Trình cài đặt ClickOnce Bootstrapper
#          QuanLyVanTai.UI.application     <- Deployment manifest ClickOnce
#          Application Files\              <- Gói ứng dụng kèm .NET 10 runtime (win-x64)
#
#  Yêu cầu máy build:
#      • .NET 10 SDK
#      • Visual Studio 2022/2026 (workload .NET Desktop Development có MSBuild ClickOnce)
# =============================================================================

[CmdletBinding()]
param()

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$project = Join-Path $root 'QuanLyVanTai.UI\QuanLyVanTai.UI.csproj'
$profile = 'ClickOnceProfile'

$appConfig = Join-Path $root 'QuanLyVanTai.UI\appsettings.json'
$exampleConfig = Join-Path $root 'QuanLyVanTai.UI\appsettings.example.json'
if ((-not (Test-Path $appConfig)) -and (Test-Path $exampleConfig)) {
    Copy-Item -Path $exampleConfig -Destination $appConfig
    Write-Host 'Đã khởi tạo QuanLyVanTai.UI\appsettings.json từ appsettings.example.json.' -ForegroundColor DarkYellow
}

Write-Host '=========================================================' -ForegroundColor Cyan
Write-Host ' QLVT - Build ClickOnce Installer (win-x64, v1.2.0)'      -ForegroundColor Cyan
Write-Host '=========================================================' -ForegroundColor Cyan

function Find-VsMsBuild {
    $vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'
    if (Test-Path $vswhere) {
        $found = & $vswhere -latest -requires Microsoft.Component.MSBuild -find 'MSBuild\**\Bin\MSBuild.exe' | Select-Object -First 1
        if ($found -and (Test-Path $found)) {
            return $found
        }
    }

    $candidates = @(
        'C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe',
        'C:\Program Files\Microsoft Visual Studio\18\Professional\MSBuild\Current\Bin\MSBuild.exe',
        'C:\Program Files\Microsoft Visual Studio\18\Enterprise\MSBuild\Current\Bin\MSBuild.exe',
        'C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe',
        'C:\Program Files\Microsoft Visual Studio\2022\Professional\MSBuild\Current\Bin\MSBuild.exe',
        'C:\Program Files\Microsoft Visual Studio\2022\Enterprise\MSBuild\Current\Bin\MSBuild.exe'
    )
    foreach ($candidate in $candidates) {
        if (Test-Path $candidate) {
            return $candidate
        }
    }

    $cmd = Get-Command 'msbuild.exe' -ErrorAction SilentlyContinue
    if ($cmd) {
        return $cmd.Source
    }

    throw 'Không tìm thấy Visual Studio MSBuild.exe để đóng gói ClickOnce. Vui lòng cài workload ".NET Desktop Development" trong Visual Studio.'
}

$msbuild = Find-VsMsBuild
Write-Host "`n[1/3] Sử dụng MSBuild: $msbuild" -ForegroundColor Gray

Write-Host "`n[2/3] Khôi phục gói NuGet cho win-x64 (dotnet restore -r win-x64) ..." -ForegroundColor Yellow
dotnet restore $project -r win-x64 --nologo
if ($LASTEXITCODE -ne 0) {
    throw "dotnet restore thất bại (exit code $LASTEXITCODE)."
}

$publishDir = Join-Path $root 'QuanLyVanTai.UI\bin\Release\net10.0-windows\win-x64\app.publish\'
if (Test-Path $publishDir) {
    Remove-Item -Path $publishDir -Recurse -Force
}

Write-Host "`n[3/3] Đóng gói bộ cài ClickOnce ($profile) ..." -ForegroundColor Yellow
& $msbuild $project `
    /t:Publish `
    /p:Configuration=Release `
    /p:PublishProfile=$profile `
    /p:RuntimeIdentifier=win-x64 `
    /p:SelfContained=True `
    /p:PublishDir="$publishDir" `
    /v:minimal `
    /nologo

if ($LASTEXITCODE -ne 0) {
    throw "Đóng gói ClickOnce thất bại (exit code $LASTEXITCODE)."
}

$manifestPath = Join-Path $publishDir 'QuanLyVanTai.UI.application'
$setupPath = Join-Path $publishDir 'setup.exe'
$appFilesDir = Join-Path $publishDir 'Application Files'

if (-not (Test-Path $manifestPath)) {
    throw "Không tìm thấy manifest bộ cài: $manifestPath"
}

Write-Host "`nKết quả bộ cài ClickOnce:" -ForegroundColor Green
if (Test-Path $setupPath) {
    $setupKb = [math]::Round((Get-Item $setupPath).Length / 1KB, 1)
    Write-Host "  OK: $setupPath ($setupKb KB)" -ForegroundColor Green
}
Write-Host "  OK: $manifestPath" -ForegroundColor Green
if (Test-Path $appFilesDir) {
    $verFolder = Get-ChildItem -Path $appFilesDir -Directory | Select-Object -First 1
    if ($verFolder) {
        Write-Host "  OK: $($verFolder.FullName)" -ForegroundColor Green
    }
}

Write-Host "`nHoàn tất! Chạy setup.exe hoặc QuanLyVanTai.UI.application trong thư mục sau để cài đặt:" -ForegroundColor Cyan
Write-Host "  $publishDir" -ForegroundColor White
