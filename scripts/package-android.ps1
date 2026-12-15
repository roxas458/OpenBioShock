#requires -Version 7.2
. "$PSScriptRoot/common.ps1"
if (-not $IsLinuxHost -or $UnsupportedHost) { throw 'Android preview script requires Linux x64; use the Godot editor on other supported hosts.' }
Push-Location $RepoRoot
try {
    Assert-DotnetSdk
    $sdk = if ($env:ANDROID_SDK_ROOT) { $env:ANDROID_SDK_ROOT } else { $env:ANDROID_HOME }
    if (-not $sdk -or -not (Test-Path "$sdk/platform-tools/adb")) { throw 'Android SDK not found.' }
    if (-not $env:JAVA_HOME -or -not (Test-Path "$env:JAVA_HOME/bin/java")) { throw 'Configure JDK 17 via JAVA_HOME.' }
    foreach ($item in 'build-tools/35.0.1/apksigner','platforms/android-35/android.jar','ndk/28.1.13356709/source.properties') {
        if (-not (Test-Path "$sdk/$item")) { throw "Missing Android SDK component: $item" }
    }
    $version = (Get-Content VERSION -Raw).Trim()
    if ($version -cnotmatch '^[0-9]+\.[0-9]+\.[0-9]+(?:-[a-zA-Z0-9]+(?:[.-][a-zA-Z0-9]+)*)?$') { throw 'Invalid VERSION.' }
    $revision = (git rev-parse --verify HEAD).Trim()
    if ($LASTEXITCODE -ne 0 -or $revision -notmatch '^[a-f0-9]{40}$') { throw 'Git revision required.' }
    if (git status --porcelain --untracked-files=normal) { throw 'Use a clean committed source tree.' }
    $scratch = Join-Path $RepoRoot ('tmp/android-' + [guid]::NewGuid().ToString('N'))
    $out = Join-Path $RepoRoot 'artifacts/mobile'
    New-Item -ItemType Directory -Force -Path "$scratch/source",$out | Out-Null
    $oldData = $env:XDG_DATA_HOME
    $oldConfig = $env:XDG_CONFIG_HOME
    try {
        Invoke-Checked git @('archive','--format=tar',"--output=$scratch/source.tar",$revision)
        Invoke-Checked tar @('-xf',"$scratch/source.tar",'-C',"$scratch/source")
        $env:XDG_DATA_HOME = "$scratch/data"
        $env:XDG_CONFIG_HOME = "$scratch/config"
        & "$PSScriptRoot/bootstrap.ps1" -AndroidTemplates
        $templates = Join-Path $GodotDownloadDir 'templates'
        $templateVersion = (Get-Content "$templates/version.txt" -Raw).Trim()
        $templateTarget = "$env:XDG_DATA_HOME/godot/export_templates/$templateVersion"
        New-Item -ItemType Directory -Force -Path $templateTarget,"$env:XDG_CONFIG_HOME/godot" | Out-Null
        foreach ($name in 'android_debug.apk','android_release.apk','icudt_godot.dat','version.txt') {
            Copy-Item -LiteralPath "$templates/$name" -Destination $templateTarget
        }
        $key = "$scratch/debug.keystore"
        Invoke-Checked "$env:JAVA_HOME/bin/keytool" @('-genkeypair','-noprompt','-keystore',$key,'-storepass','android','-keypass','android','-alias','androiddebugkey','-keyalg','RSA','-keysize','2048','-validity','365','-dname','CN=OpenBS experimental debug')
        $sdkLiteral = ConvertTo-Json -InputObject $sdk -Compress
        $javaLiteral = ConvertTo-Json -InputObject $env:JAVA_HOME -Compress
        $keyLiteral = ConvertTo-Json -InputObject $key -Compress
        @"
[gd_resource type="EditorSettings" format=3]

[resource]
export/android/android_sdk_path = $sdkLiteral
export/android/java_sdk_path = $javaLiteral
export/android/debug_keystore = $keyLiteral
export/android/debug_keystore_user = "androiddebugkey"
export/android/debug_keystore_pass = "android"
"@ | Set-Content -Encoding utf8 "$env:XDG_CONFIG_HOME/godot/editor_settings-4.7.tres"
        $game = "$scratch/source/game"
        $log = "$out/android-export.log"
        $name = "OpenBioShock-$version-android-arm64.apk"
        $apk = "$scratch/$name"
        $args = @('--headless','--audio-driver','Dummy','--path',$game)
        Invoke-Checked $GodotConsole ($args + @('--editor','--import','--log-file',"$out/android-import.log"))
        Invoke-Checked $GodotConsole ($args + @('--log-file',$log,'--export-debug','Android ARM64 Experimental',$apk))
        if (Select-String -LiteralPath $log -Pattern '^(SCRIPT )?ERROR:' -Quiet) { throw 'Godot export reported errors.' }
        Invoke-Checked "$sdk/build-tools/35.0.1/apksigner" @('verify','--verbose',$apk)
        Invoke-Checked python3 @("$PSScriptRoot/verify-android-package.py",$apk)
        Move-Item -LiteralPath $apk -Destination "$out/$name" -Force
        $hash=(Get-FileHash -LiteralPath "$out/$name" -Algorithm SHA256).Hash.ToLowerInvariant()
        [IO.File]::WriteAllText("$out/$name.sha256","$hash  $name`n")
        [IO.File]::WriteAllText("$out/SOURCE.txt","Revision: $revision`nVersion: $version`nDebug-signed experimental APK; original game assets not included. No device test.`n")
        foreach ($notice in 'LICENSE','AUTHORS.md','THIRD_PARTY.md','MODIFICATIONS.md') {
            Copy-Item -LiteralPath "$RepoRoot/$notice" -Destination $out
        }
        New-Item -ItemType Directory -Force -Path "$out/notices" | Out-Null
        Invoke-Checked $GodotConsole ($args + @('--script',"$scratch/source/packaging/windows/write-godot-notices.gd",'--',"$out/notices/GODOT.txt"))
        Copy-Item -LiteralPath "$RepoRoot/licenses/MoonSharp.txt" -Destination "$out/notices/MOONSHARP.txt"
        # Include the upstream runtime licensing files from restored NuGet packs when present.
        Get-ChildItem -LiteralPath $env:NUGET_PACKAGES -Directory -ErrorAction SilentlyContinue |
            Where-Object Name -Like 'microsoft.netcore.app.runtime*' | ForEach-Object {
                $pack=$_.Name
                Get-ChildItem -LiteralPath $_.FullName -Directory | ForEach-Object {
                    foreach ($notice in 'LICENSE.TXT','THIRD-PARTY-NOTICES.TXT') {
                        if (Test-Path "$($_.FullName)/$notice") { Copy-Item -LiteralPath "$($_.FullName)/$notice" -Destination "$out/notices/$pack-$($_.Name)-$notice" }
                    }
                }
            }
    } finally {
        $env:XDG_DATA_HOME=$oldData
        $env:XDG_CONFIG_HOME=$oldConfig
        if (Test-Path $scratch) { Remove-Item -LiteralPath $scratch -Recurse -Force }
    }
} finally { Pop-Location }
