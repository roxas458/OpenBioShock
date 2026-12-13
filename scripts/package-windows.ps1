#requires -Version 7.2
param([string]$PythonExecutable = (Get-Command python -CommandType Application).Source)
$ErrorActionPreference = 'Stop'
if (-not $IsWindows -or [Runtime.InteropServices.RuntimeInformation]::OSArchitecture -ne 'X64') {
    throw 'Windows x64 is required.'
}
$Root = Split-Path -Parent $PSScriptRoot
function Invoke-Checked([string]$Command, [string[]]$Arguments) {
    & $Command @Arguments
    if ($LASTEXITCODE -ne 0) { throw "$Command failed with exit code $LASTEXITCODE" }
}
function Replace-Exact([string]$Path, [string]$Old, [string]$New) {
    $text = [IO.File]::ReadAllText($Path)
    if (-not $text.Contains($Old)) { throw "Expected upstream text not found in $Path" }
    [IO.File]::WriteAllText($Path, $text.Replace($Old, $New))
}
$Temp = Join-Path ([IO.Path]::GetTempPath()) ('OpenBioShock-' + [guid]::NewGuid().ToString('N'))
$Source = Join-Path $Temp 'source'
$PreviousActions = $env:GITHUB_ACTIONS
Push-Location $Root
try {
    $revision = (git rev-parse --verify HEAD).Trim()
    if ($LASTEXITCODE -ne 0 -or $revision -notmatch '^[0-9a-f]{40}$') { throw 'A source commit is required.' }
    $dirty = git status --porcelain --untracked-files=no
    if ($LASTEXITCODE -ne 0 -or $dirty) { throw 'Commit tracked changes before exporting.' }
    Invoke-Checked $PythonExecutable @('scripts/verify_upstream.py')
    New-Item -ItemType Directory -Path $Source -Force | Out-Null
    $archive = Join-Path $Temp 'source.zip'
    Invoke-Checked git @('archive', '--format=zip', "--output=$archive", "${revision}:third_party/deep-sea-runtime")
    [IO.Compression.ZipFile]::ExtractToDirectory($archive, $Source)
    Replace-Exact (Join-Path $Source 'game/project.godot') 'config/name="Deep Sea Runtime"' 'config/name="OpenBioShock"'
    Replace-Exact (Join-Path $Source 'packaging/windows/README-RELEASE.txt') 'Deep Sea Runtime | Windows x64 player preview' 'OpenBioShock | Experimental Windows x64 preview (based on Deep Sea Runtime)'
    $sourceUrl = "https://github.com/roxas458/OpenBioShock/tree/$revision"
    Replace-Exact (Join-Path $Source 'scripts/package-windows.ps1') 'Unpublished local candidate, Git commit $revision' $sourceUrl
    Push-Location $Source
    try {
        # The upstream packager needs a clean Git checkout. This temporary commit is never pushed.
        Invoke-Checked git @('init','--quiet')
        Invoke-Checked git @('config','user.name','Local packaging workspace')
        Invoke-Checked git @('config','user.email','packaging@localhost.invalid')
        Invoke-Checked git @('config','core.autocrlf','false')
        Invoke-Checked git @('add','--force','.')
        Invoke-Checked git @('-c','commit.gpgsign=false','commit','--quiet','-m','Temporary OpenBioShock export source')
        $env:GITHUB_ACTIONS = 'false'
        Invoke-Checked pwsh @('-NoProfile','-File','scripts/package-windows.ps1','-PythonExecutable',$PythonExecutable)
        $inputZip = Join-Path $Source 'artifacts/preview/DeepSeaRuntime-windows-x64.zip'
        $out = Join-Path $Root 'artifacts/preview'
        New-Item -ItemType Directory -Path $out -Force | Out-Null
        $name = 'OpenBioShock-0.3.0-alpha-windows-x64.zip'
        $target = Join-Path $out $name
        Copy-Item -LiteralPath $inputZip -Destination $target -Force
        $hash = (Get-FileHash -LiteralPath $target -Algorithm SHA256).Hash.ToLowerInvariant()
        [IO.File]::WriteAllText("$target.sha256", "$hash  $name`n")
        Write-Host "Verified package: $target"
    } finally { Pop-Location }
} finally {
    $env:GITHUB_ACTIONS = $PreviousActions
    Pop-Location
    if (Test-Path -LiteralPath $Temp) { Remove-Item -LiteralPath $Temp -Recurse -Force }
}
