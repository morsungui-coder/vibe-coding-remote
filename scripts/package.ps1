# SPDX-License-Identifier: GPL-3.0-only
# Windows x64. All outputs are local. No installation or upload.
[CmdletBinding()]
param([switch]$Msi,[switch]$NoRestore,[string]$OutputDirectory)
$ErrorActionPreference='Stop'
$repo=Split-Path $PSScriptRoot
if(!$OutputDirectory){$OutputDirectory=Join-Path $repo 'dist'}
$OutputDirectory=$ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($OutputDirectory)
$version='0.1.0-preview.1'
$name="RemoteMate-Community-$version-win-x64"
$build=Join-Path $OutputDirectory ('work-'+[guid]::NewGuid().ToString('N'))
$publish=Join-Path $build 'publish'
$pkg=Join-Path $build $name
New-Item $pkg -ItemType Directory -Force|Out-Null
function Invoke-CommunityDotnet {
    & dotnet @args
    if($LASTEXITCODE -ne 0){throw "dotnet failed with exit code $LASTEXITCODE"}
}
# Office suites can put a private Python first on PATH. Select a working
# interpreter for this build only and leave the user's environment unchanged.
$originalPath=$env:PATH
Push-Location $repo
try {
    if(Get-Command py -CommandType Application -ErrorAction SilentlyContinue){
        $selector=if($Msi){'-3.12'}else{'-3'}
        $pythonPath=& py $selector -c 'import sys, lzma; print(sys.executable)' 2>$null
        if($LASTEXITCODE -eq 0 -and $pythonPath -and (Test-Path -LiteralPath $pythonPath -PathType Leaf)){
            $env:PATH=(Split-Path -Parent $pythonPath)+';'+$originalPath
        }elseif($Msi){throw 'MSI packaging needs py -3.12 with lzma on Windows x64.'}
    }
    if(!$NoRestore){
        Invoke-CommunityDotnet restore .\RemoteBuddy.sln -r win-x64 '-p:SelfContained=true' '-p:PublishSingleFile=true'
    }
    $filter='FullyQualifiedName~RemoteBuddy.Tests.WudfHidTapTests.UnknownHogpDllReporter_|FullyQualifiedName~RemoteBuddy.Tests.NewRemoteProbeTests.ReportSanitizesFilenameAndOpensBlankTemplate|FullyQualifiedName~RemoteBuddy.Tests.VbCableInstallerTests|FullyQualifiedName~RemoteBuddy.Tests.CommunityPresetTests|FullyQualifiedName~RemoteBuddy.Tests.RemoteMotionTests|FullyQualifiedName~RemoteBuddy.Tests.QuickGuideTests|FullyQualifiedName~RemoteBuddy.Tests.RemoteButtonGesturesTests|FullyQualifiedName~RemoteBuddy.Tests.G9N9NProtocolTests|FullyQualifiedName~RemoteBuddy.Tests.G9N9NSmartToggleTests|FullyQualifiedName~RemoteBuddy.Tests.ButtonActionCatalogTests|FullyQualifiedName~RemoteBuddy.Tests.VoiceShortcutStateTests|FullyQualifiedName~RemoteBuddy.Tests.VoiceInputToolCatalogTests|FullyQualifiedName~RemoteBuddy.Tests.ConfigServiceTests|FullyQualifiedName~RemoteBuddy.Tests.RemoteCatalogTests|FullyQualifiedName~RemoteBuddy.Tests.MappingDeviceTests|FullyQualifiedName~RemoteBuddy.Tests.LocalizationTests|FullyQualifiedName~RemoteBuddy.Tests.OnboardingConnectionTests|FullyQualifiedName~RemoteBuddy.Tests.MainViewModelTests.DirectPassthrough_|FullyQualifiedName~RemoteBuddy.Tests.MainViewModelTests.GoogleG9N9N_DirectionalKey|FullyQualifiedName~RemoteBuddy.Tests.MainViewModelTests.MappingChangeToDirectPassthrough|FullyQualifiedName~RemoteBuddy.Tests.MainViewModelTests.MappedTemporaryVoiceShortcut'
    Invoke-CommunityDotnet test src\RemoteBuddy.Tests\RemoteBuddy.Tests.csproj -c Release -r win-x64 '-p:SelfContained=true' --no-restore --filter $filter --logger 'trx;LogFileName=community.trx' --results-directory $build
    Invoke-CommunityDotnet publish src\RemoteBuddy.App\RemoteBuddy.App.csproj -c Release -r win-x64 --self-contained true '-p:PublishSingleFile=true' '-p:IncludeNativeLibrariesForSelfExtract=true' '-p:EnableCompressionInSingleFile=true' --no-restore -o $publish
    $exe=Join-Path $pkg 'RemoteMate.Community.exe'
    Copy-Item -LiteralPath "$publish\RemoteBuddy.App.exe" -Destination $exe
    Copy-Item -LiteralPath "$publish\RemoteBuddyHidTap.dll","$publish\licenses" -Destination $pkg -Recurse
    foreach($leaf in 'LICENSE','THIRD_PARTY_NOTICES.md','NOTICE.md','README.md','README.en.md','PRIVACY.md','BUILD.md','DISTRIBUTION.md','RELEASE_CHECKLIST.md'){
        Copy-Item -LiteralPath $leaf -Destination $pkg
    }
    foreach($leaf in 'RemoteMateGuide.png','RemoteMateGuide.en.png'){
        $dir=Join-Path $pkg 'guide'
        New-Item -ItemType Directory -Force -Path $dir|Out-Null
        Copy-Item -LiteralPath "src\RemoteBuddy.App\Resources\$leaf" -Destination $dir
    }
    foreach($arg in '--release-smoke-test-zh','--release-smoke-test-en'){
        $p=Start-Process -FilePath $exe -ArgumentList $arg -WindowStyle Hidden -WorkingDirectory $pkg -PassThru
        if(!$p.WaitForExit(30000) -or $p.ExitCode -ne 0){throw "$arg failed"}
        "PASS $arg"
    }
    $zip=Join-Path $OutputDirectory "$name.zip"
    if(Test-Path $zip){throw "Choose a fresh output directory. Already exists: $zip"}
    [IO.Compression.ZipFile]::CreateFromDirectory($pkg,$zip,[IO.Compression.CompressionLevel]::Optimal,$true)
    if($Msi){
        & py -3.12 scripts\build-msi.py $pkg (Join-Path $OutputDirectory "$name.msi")
        if($LASTEXITCODE){throw 'MSI creation failed'}
    }
    "Local build complete in $OutputDirectory"
} finally {$env:PATH=$originalPath;Pop-Location}
