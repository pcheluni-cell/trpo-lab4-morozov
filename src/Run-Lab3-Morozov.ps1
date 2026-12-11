[CmdletBinding()]
param([ValidateSet('Unit','CodedUI','All','IDE')][string]$Mode = 'All')
$ErrorActionPreference = 'Stop'
Push-Location -LiteralPath $PSScriptRoot
try {
    $locator = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'
    if (!(Test-Path -LiteralPath $locator)) {throw 'Visual Studio Installer (vswhere.exe) was not found.'}
    $vs = & $locator -version '[16.0,17.0)' -products Microsoft.VisualStudio.Product.Enterprise -latest -property installationPath
    if (!$vs) {throw 'Visual Studio 2019 Enterprise was not found.'}
    $env:MorozovVsPublicAssemblies = Join-Path $vs 'Common7\IDE\PublicAssemblies'
    $coded = Join-Path $env:MorozovVsPublicAssemblies 'Microsoft.VisualStudio.QualityTools.CodedUITestFramework.dll'
    if (!(Test-Path -LiteralPath $coded)) {throw 'Add the Coded UI Test component in Visual Studio Installer.'}
    $env:RIDEACTION_UI_EXE_Morozov = Join-Path $PSScriptRoot 'RideActionWinFormsMorozov\bin\Debug\RideActionWinFormsMorozov.exe'
    $sln = Join-Path $PSScriptRoot 'RideActionLab3Morozov.sln'
    if ($Mode -eq 'IDE') {
        Start-Process -FilePath (Join-Path $vs 'Common7\IDE\devenv.exe') -ArgumentList ('"' + $sln + '"')
        return
    }
    $msbuild = Join-Path $vs 'MSBuild\Current\Bin\MSBuild.exe'
    $vstest = Join-Path $vs 'Common7\IDE\CommonExtensions\Microsoft\TestWindow\vstest.console.exe'
    & $msbuild $sln '/restore' '/p:Configuration=Debug' '/p:Platform=Any CPU' '/nologo' '/verbosity:minimal'
    if ($LASTEXITCODE -ne 0) {throw "MSBuild failed (exit code $LASTEXITCODE)."}
    $result = Join-Path $PSScriptRoot ('TestResults-Morozov-' + (Get-Date -Format 'yyyyMMdd-HHmmss'))
    New-Item -ItemType Directory -Force -Path $result | Out-Null
    $failed = @()
    if ($Mode -in 'Unit','All') {
        & $vstest 'RideActionUnitTestsMorozov\bin\Debug\RideActionUnitTestsMorozov.dll' 'RideActionDataDrivenTestsMorozov\bin\Debug\RideActionDataDrivenTestsMorozov.dll' "/ResultsDirectory:$result" '/Logger:trx;LogFileName=Unit-Morozov.trx' /EnableCodeCoverage
        if ($LASTEXITCODE -ne 0) { $failed += 'Unit' }
    }
    if ($Mode -in 'CodedUI','All') {
        Write-Host 'Keep the interactive Windows desktop unlocked; do not use the mouse or keyboard during playback.'
        & $vstest 'RideActionCodedUITestsMorozov\bin\Debug\RideActionCodedUITestsMorozov.dll' 'RideActionDataDrivenCodedUITestsMorozov\bin\Debug\RideActionDataDrivenCodedUITestsMorozov.dll' /Platform:x86 "/ResultsDirectory:$result" '/Logger:trx;LogFileName=CodedUI-Morozov.trx'
        if ($LASTEXITCODE -ne 0) { $failed += 'Coded UI' }
    }
    Write-Host "Results: $result"
    if ($failed) {throw ('Test stage failed: ' + ($failed -join ', '))}
} finally { Pop-Location }
