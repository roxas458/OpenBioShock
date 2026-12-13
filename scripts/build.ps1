# Modified by OpenBioShock, 2026-12-14: solution name.
param([switch]$SkipImport)
. "$PSScriptRoot/common.ps1"
Push-Location $RepoRoot
try {
    Assert-Toolchain
    Invoke-Checked dotnet @('build', 'OpenBioShock.sln', '-c', 'Debug')
    if (-not $SkipImport) {
        $audio = @(Get-GodotAudioArgs)
        Invoke-Checked $GodotConsole ($audio + @('--headless', '--path', (Join-Path $RepoRoot 'game'), '--editor', '--import'))
    }
    Write-Host 'Build succeeded.'
} finally { Pop-Location }
