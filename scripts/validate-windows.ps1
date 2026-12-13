#requires -Version 7.2
param([switch]$FullGodot, [switch]$WithGameData)
$ErrorActionPreference = 'Stop'
if (-not $IsWindows -or [Runtime.InteropServices.RuntimeInformation]::OSArchitecture -ne 'X64') {
    throw 'Windows x64 is required.'
}
$Root = Split-Path -Parent $PSScriptRoot
$Source = Join-Path $Root 'third_party/deep-sea-runtime'
function Invoke-Checked([string]$Command, [string[]]$Arguments) {
    & $Command @Arguments
    if ($LASTEXITCODE -ne 0) { throw "$Command failed with exit code $LASTEXITCODE" }
}
Push-Location $Root
try {
    if (-not (Test-Path -LiteralPath $Source)) {
        Invoke-Checked python @('scripts/import_upstream.py')
    }
    Invoke-Checked python @('scripts/verify_upstream.py')
    Push-Location $Source
    try {
        Invoke-Checked dotnet @('build', 'tools/DeepSea.Inspector/DeepSea.Inspector.csproj', '-c', 'Release')
        Invoke-Checked dotnet @('build', 'game/DeepSea.Game.csproj', '-c', 'Release')
        $Mode = if ($WithGameData) { 'WithGameData' } else { 'UnitOnly' }
        Invoke-Checked pwsh @('-NoProfile', '-File', 'scripts/test.ps1', '-Mode', $Mode, '-Configuration', 'Release')
        if ($FullGodot) {
            $env:DEEPSEA_SILENT_AUDIO = '1'
            Invoke-Checked pwsh @('-NoProfile', '-File', 'scripts/bootstrap.ps1')
            Invoke-Checked pwsh @('-NoProfile', '-File', 'scripts/build.ps1')
        }
    } finally { Pop-Location }
} finally { Pop-Location }
