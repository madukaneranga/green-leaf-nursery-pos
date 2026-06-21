# Builds the Release app and creates NurseryPOS-Setup-*.exe (Inno Setup).
param(
    [ValidateSet("x64", "x86", "arm64")]
    [string]$Platform = "x64"
)

$ErrorActionPreference = "Stop"
$root = $PSScriptRoot
$buildDir = Join-Path $root "bin\Release\net8.0-windows10.0.26100.0\win-$Platform"

Write-Host "Building NurseryPOS ($Platform)..." -ForegroundColor Cyan
Push-Location $root
try {
    dotnet build -c Release
    if ($LASTEXITCODE -ne 0) { throw "dotnet build failed." }

    if (-not (Test-Path (Join-Path $buildDir "NurseryPOS.exe"))) {
        throw "Expected build output was not found: $buildDir\NurseryPOS.exe"
    }

    if ($Platform -ne "x64") {
        Write-Warning "Installer script is configured for x64 build output only."
        Write-Warning "Build completed. Update installer\NurseryPOS.iss for other platforms."
        return
    }

    $isccCandidates = @(
        "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe",
        "$env:ProgramFiles\Inno Setup 6\ISCC.exe",
        "$env:LOCALAPPDATA\Programs\Inno Setup 6\ISCC.exe"
    )
    $iscc = $isccCandidates | Where-Object { Test-Path $_ } | Select-Object -First 1

    if (-not $iscc) {
        Write-Host ""
        Write-Host "Build complete. Install Inno Setup 6 to build the setup exe:" -ForegroundColor Yellow
        Write-Host "  winget install JRSoftware.InnoSetup"
        Write-Host ""
        Write-Host "Then run:" -ForegroundColor Yellow
        Write-Host "  `"$env:LOCALAPPDATA\Programs\Inno Setup 6\ISCC.exe`" `"$root\installer\NurseryPOS.iss`""
        return
    }

    Write-Host "Building setup with Inno Setup..." -ForegroundColor Cyan
    & $iscc "$root\installer\NurseryPOS.iss"
    if ($LASTEXITCODE -ne 0) { throw "Inno Setup compile failed." }

    $setup = Get-ChildItem "$root\dist\NurseryPOS-Setup-*-x64.exe" | Sort-Object LastWriteTime -Descending | Select-Object -First 1
    if ($setup) {
        Write-Host ""
        Write-Host "Setup created:" -ForegroundColor Green
        Write-Host "  $($setup.FullName)"
    }
}
finally {
    Pop-Location
}
