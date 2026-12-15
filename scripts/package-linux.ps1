#requires -Version 7.2
. "$PSScriptRoot/common.ps1"
if (-not $IsLinuxHost -or $UnsupportedHost) { throw 'Linux x64 required.' }
$build = Join-Path $RepoRoot ('tmp/linux-' + [guid]::NewGuid().ToString('N'))
$source = Join-Path $build 'source'
$stage = Join-Path $build 'player'
$output = Join-Path $RepoRoot 'artifacts/preview'
$packageVersion = (Get-Content -LiteralPath (Join-Path $RepoRoot 'VERSION') -Raw).Trim()
if ($packageVersion -cnotmatch '^[0-9]+\.[0-9]+\.[0-9]+(?:-[a-zA-Z0-9]+(?:[.-][a-zA-Z0-9]+)*)?
$oldData = $env:XDG_DATA_HOME
Push-Location $RepoRoot
try {
    $revision = (git rev-parse --verify HEAD).Trim()
    if ($LASTEXITCODE -ne 0 -or $revision -notmatch '^[0-9a-f]{40}$') { throw 'Git revision required.' }
    $dirty = git status --porcelain --untracked-files=normal
    if ($LASTEXITCODE -ne 0 -or $dirty) { throw 'Use a clean committed source tree.' }
    New-Item -ItemType Directory -Force -Path $source,$stage | Out-Null
    $snapshot = Join-Path $build 'source.tar'
    Invoke-Checked git @('archive','--format=tar',"--output=$snapshot",$revision)
    Invoke-Checked tar @('-xf',$snapshot,'-C',$source)
    $game = Join-Path $source 'game'
    $env:XDG_DATA_HOME = Join-Path $build 'profile'
    & "$PSScriptRoot/bootstrap.ps1" -ExportTemplates
    $templates = Join-Path $GodotDownloadDir 'templates'
    $version = (Get-Content (Join-Path $templates 'version.txt') -Raw).Trim()
    $target = Join-Path $env:XDG_DATA_HOME "godot/export_templates/$version"
    New-Item -ItemType Directory -Force -Path $target | Out-Null
    foreach ($template in 'linux_release.x86_64','linux_debug.x86_64','icudt_godot.dat','version.txt') {
        Copy-Item -LiteralPath (Join-Path $templates $template) -Destination $target
    }
    Invoke-Checked chmod @('+x',(Join-Path $target 'linux_release.x86_64'),(Join-Path $target 'linux_debug.x86_64'))
    $args = @('--headless','--audio-driver','Dummy','--path',$game)
    Invoke-Checked $GodotConsole ($args + @('--editor','--import'))
    $log = Join-Path $build 'export.log'
    Invoke-Checked $GodotConsole ($args + @('--log-file',$log,'--export-release','Linux x64',(Join-Path $stage 'OpenBioShock.x86_64')))
    if (Select-String -LiteralPath $log -Pattern '^(SCRIPT )?ERROR:' -Quiet) { throw 'Godot export reported errors.' }
    Invoke-Checked chmod @('+x',(Join-Path $stage 'OpenBioShock.x86_64'))
    Invoke-Checked python3 @((Join-Path $PSScriptRoot 'smoke-launcher.py'), (Join-Path $stage 'OpenBioShock.x86_64'), (Join-Path $build 'launcher-smoke.log'))
    Copy-Item -LiteralPath (Join-Path $source 'LICENSE'),(Join-Path $source 'AUTHORS.md'),(Join-Path $source 'THIRD_PARTY.md'),(Join-Path $source 'MODIFICATIONS.md') -Destination $stage
    $reference = "Local source revision $revision"
    if ($env:GITHUB_ACTIONS -ceq 'true') {
        if ($env:GITHUB_SHA -cne $revision -or -not $env:GITHUB_REPOSITORY) { throw 'Checkout mismatch.' }
        $reference = "$env:GITHUB_SERVER_URL/$env:GITHUB_REPOSITORY/tree/$revision"
    }
    [IO.File]::WriteAllText((Join-Path $stage 'README-RELEASE.txt'),"OpenBioShock $packageVersion — Linux x64 experimental preview`nSource for this build: $reference`nBased on Deep Sea Runtime. Original BioShock (2007) files required; not included.`nRun ./OpenBioShock.x86_64 from the extracted directory.`n")
    $notices = New-Item -ItemType Directory -Path (Join-Path $stage 'notices')
    Invoke-Checked $GodotConsole ($args + @('--script',(Join-Path $source 'packaging/windows/write-godot-notices.gd'),'--',(Join-Path $notices 'GODOT.txt')))
    Copy-Item -LiteralPath (Join-Path $source 'licenses/MoonSharp.txt') -Destination (Join-Path $notices 'MOONSHARP.txt')
    $configs = @(Get-ChildItem -LiteralPath $stage -Recurse -Filter 'DeepSea.Game.runtimeconfig.json')
    if ($configs.Count -ne 1) { throw 'Expected one exported runtime config.' }
    $config = Get-Content -Raw $configs[0].FullName | ConvertFrom-Json
    $framework = $config.runtimeOptions.includedFrameworks | Where-Object name -eq 'Microsoft.NETCore.App'
    if (-not $framework.version) { throw 'Self-contained .NET runtime required.' }
    $pack = Join-Path $env:NUGET_PACKAGES "microsoft.netcore.app.runtime.linux-x64/$($framework.version)"
    foreach ($item in 'LICENSE','THIRD-PARTY-NOTICES') {
        Copy-Item -LiteralPath "$pack/$item.TXT" -Destination "$notices/DOTNET-$item.txt"
    }
    Invoke-Checked python3 @((Join-Path $PSScriptRoot 'verify-linux-package.py'),$stage,$game)
    New-Item -ItemType Directory -Force -Path $output | Out-Null
    $archive = Join-Path $build $name
    Invoke-Checked tar @('-czf',$archive,'-C',$stage,'.')
    $hash = (Get-FileHash -LiteralPath $archive -Algorithm SHA256).Hash.ToLowerInvariant()
    [IO.File]::WriteAllText("$archive.sha256","$hash  $name`n")
    Move-Item -LiteralPath $archive -Destination (Join-Path $output $name) -Force
    Move-Item -LiteralPath "$archive.sha256" -Destination (Join-Path $output "$name.sha256") -Force
} finally {
    $env:XDG_DATA_HOME = $oldData
    Pop-Location
    if (Test-Path -LiteralPath $build) { Remove-Item -LiteralPath $build -Recurse -Force }
}
) { throw 'Invalid VERSION' }
$name = "OpenBioShock-$packageVersion-linux-x64.tar.gz"
$oldData = $env:XDG_DATA_HOME
Push-Location $RepoRoot
try {
    $revision = (git rev-parse --verify HEAD).Trim()
    if ($LASTEXITCODE -ne 0 -or $revision -notmatch '^[0-9a-f]{40}$') { throw 'Git revision required.' }
    $dirty = git status --porcelain --untracked-files=normal
    if ($LASTEXITCODE -ne 0 -or $dirty) { throw 'Use a clean committed source tree.' }
    New-Item -ItemType Directory -Force -Path $source,$stage | Out-Null
    $snapshot = Join-Path $build 'source.tar'
    Invoke-Checked git @('archive','--format=tar',"--output=$snapshot",$revision)
    Invoke-Checked tar @('-xf',$snapshot,'-C',$source)
    $game = Join-Path $source 'game'
    $env:XDG_DATA_HOME = Join-Path $build 'profile'
    & "$PSScriptRoot/bootstrap.ps1" -ExportTemplates
    $templates = Join-Path $GodotDownloadDir 'templates'
    $version = (Get-Content (Join-Path $templates 'version.txt') -Raw).Trim()
    $target = Join-Path $env:XDG_DATA_HOME "godot/export_templates/$version"
    New-Item -ItemType Directory -Force -Path $target | Out-Null
    foreach ($template in 'linux_release.x86_64','linux_debug.x86_64','icudt_godot.dat','version.txt') {
        Copy-Item -LiteralPath (Join-Path $templates $template) -Destination $target
    }
    Invoke-Checked chmod @('+x',(Join-Path $target 'linux_release.x86_64'),(Join-Path $target 'linux_debug.x86_64'))
    $args = @('--headless','--audio-driver','Dummy','--path',$game)
    Invoke-Checked $GodotConsole ($args + @('--editor','--import'))
    $log = Join-Path $build 'export.log'
    Invoke-Checked $GodotConsole ($args + @('--log-file',$log,'--export-release','Linux x64',(Join-Path $stage 'OpenBioShock.x86_64')))
    if (Select-String -LiteralPath $log -Pattern '^(SCRIPT )?ERROR:' -Quiet) { throw 'Godot export reported errors.' }
    Invoke-Checked chmod @('+x',(Join-Path $stage 'OpenBioShock.x86_64'))
    Invoke-Checked python3 @((Join-Path $PSScriptRoot 'smoke-launcher.py'), (Join-Path $stage 'OpenBioShock.x86_64'), (Join-Path $build 'launcher-smoke.log'))
    Copy-Item -LiteralPath (Join-Path $source 'LICENSE'),(Join-Path $source 'AUTHORS.md'),(Join-Path $source 'THIRD_PARTY.md'),(Join-Path $source 'MODIFICATIONS.md') -Destination $stage
    $reference = "Local source revision $revision"
    if ($env:GITHUB_ACTIONS -ceq 'true') {
        if ($env:GITHUB_SHA -cne $revision -or -not $env:GITHUB_REPOSITORY) { throw 'Checkout mismatch.' }
        $reference = "$env:GITHUB_SERVER_URL/$env:GITHUB_REPOSITORY/tree/$revision"
    }
    [IO.File]::WriteAllText((Join-Path $stage 'README-RELEASE.txt'),"OpenBioShock 1.4.2 Alpha — Linux x64 experimental preview`nSource for this build: $reference`nBased on Deep Sea Runtime. Original BioShock (2007) files required; not included.`nRun ./OpenBioShock.x86_64 from the extracted directory.`n")
    $notices = New-Item -ItemType Directory -Path (Join-Path $stage 'notices')
    Invoke-Checked $GodotConsole ($args + @('--script',(Join-Path $source 'packaging/windows/write-godot-notices.gd'),'--',(Join-Path $notices 'GODOT.txt')))
    Copy-Item -LiteralPath (Join-Path $source 'licenses/MoonSharp.txt') -Destination (Join-Path $notices 'MOONSHARP.txt')
    $configs = @(Get-ChildItem -LiteralPath $stage -Recurse -Filter 'DeepSea.Game.runtimeconfig.json')
    if ($configs.Count -ne 1) { throw 'Expected one exported runtime config.' }
    $config = Get-Content -Raw $configs[0].FullName | ConvertFrom-Json
    $framework = $config.runtimeOptions.includedFrameworks | Where-Object name -eq 'Microsoft.NETCore.App'
    if (-not $framework.version) { throw 'Self-contained .NET runtime required.' }
    $pack = Join-Path $env:NUGET_PACKAGES "microsoft.netcore.app.runtime.linux-x64/$($framework.version)"
    foreach ($item in 'LICENSE','THIRD-PARTY-NOTICES') {
        Copy-Item -LiteralPath "$pack/$item.TXT" -Destination "$notices/DOTNET-$item.txt"
    }
    Invoke-Checked python3 @((Join-Path $PSScriptRoot 'verify-linux-package.py'),$stage,$game)
    New-Item -ItemType Directory -Force -Path $output | Out-Null
    $archive = Join-Path $build $name
    Invoke-Checked tar @('-czf',$archive,'-C',$stage,'.')
    $hash = (Get-FileHash -LiteralPath $archive -Algorithm SHA256).Hash.ToLowerInvariant()
    [IO.File]::WriteAllText("$archive.sha256","$hash  $name`n")
    Move-Item -LiteralPath $archive -Destination (Join-Path $output $name) -Force
    Move-Item -LiteralPath "$archive.sha256" -Destination (Join-Path $output "$name.sha256") -Force
} finally {
    $env:XDG_DATA_HOME = $oldData
    Pop-Location
    if (Test-Path -LiteralPath $build) { Remove-Item -LiteralPath $build -Recurse -Force }
}
