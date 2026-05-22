# build.ps1 — Сборка TinCanImprovements мода
# Использование:
#   .\build.ps1          — Release-сборка + копирование в Mods/
#   .\build.ps1 -Debug   — Debug-сборка
#   .\build.ps1 -Clean   — очистка bin/ obj/

param(
    [switch]$Debug,
    [switch]$Clean
)

$ErrorActionPreference = "Stop"

$ProjectDir = $PSScriptRoot
$GameDir    = Join-Path $ProjectDir ".."
$ModsDir    = Join-Path $GameDir "Mods"
$Config     = if ($Debug) { "Debug" } else { "Release" }
$ModName    = "TinCanImprovements"

Write-Host "================================================" -ForegroundColor Cyan
Write-Host "  TinCanImprovements Builder  ($Config)" -ForegroundColor Cyan
Write-Host "================================================" -ForegroundColor Cyan

# ── Очистка ──────────────────────────────────────────────────────────────────
if ($Clean) {
    Write-Host "Очистка bin/ и obj/..." -ForegroundColor Yellow
    Remove-Item -Recurse -Force (Join-Path $ProjectDir "bin")  -ErrorAction SilentlyContinue
    Remove-Item -Recurse -Force (Join-Path $ProjectDir "obj")  -ErrorAction SilentlyContinue
    Write-Host "Очистка завершена." -ForegroundColor Green
    exit 0
}

# ── Сборка ────────────────────────────────────────────────────────────────────
Write-Host "Сборка ($Config)..." -ForegroundColor Yellow

Push-Location $ProjectDir
try {
    dotnet build "$ModName.csproj" -c $Config --nologo
    if ($LASTEXITCODE -ne 0) { throw "dotnet build завершился с кодом $LASTEXITCODE" }
}
finally {
    Pop-Location
}

$DllSrc = Join-Path $ProjectDir "bin\$Config\net6.0\$ModName.dll"

if (-not (Test-Path $DllSrc)) {
    Write-Error "DLL не найдена: $DllSrc"
    exit 1
}

# ── Копирование DLL в Mods/ ──────────────────────────────────────────────────
if (-not (Test-Path $ModsDir)) { New-Item -ItemType Directory $ModsDir | Out-Null }
Copy-Item $DllSrc $ModsDir -Force
Write-Host "  ✓ Скопировано: $ModName.dll → Mods/" -ForegroundColor Green

# ── Сборка .modcomponent ──────────────────────────────────────────────────────
$ModcompSrc = Join-Path $ProjectDir "modcomponent_src"
$ModcompDst = Join-Path $ModsDir "$ModName.modcomponent"

if (Test-Path $ModcompSrc)
{
    if (Test-Path $ModcompDst) { Remove-Item $ModcompDst -Force }
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    [System.IO.Compression.ZipFile]::CreateFromDirectory($ModcompSrc, $ModcompDst)
    Write-Host "  ✓ Собрано: $ModName.modcomponent → Mods/" -ForegroundColor Green
}

Write-Host ""
Write-Host "✓ Готово!" -ForegroundColor Green
