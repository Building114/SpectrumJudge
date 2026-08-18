param(
    [ValidateSet("Release")]
    [string]$Configuration = "Release"
)

$ErrorActionPreference = "Stop"
Set-StrictMode -Version Latest

$ScriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$Root = Split-Path -Parent $ScriptDir
$StageDir = Join-Path $Root "out\SpectrumJudge"
$ZipPath = Join-Path $Root "out\SpectrumJudge-UMM-$Configuration.zip"

& (Join-Path $ScriptDir "build-deploy.ps1") `
    -Configuration $Configuration `
    -NoDeploy

if ($LASTEXITCODE -ne 0) {
    throw "Build failed."
}

if (Test-Path $ZipPath) {
    Remove-Item $ZipPath -Force
}

Compress-Archive `
    -Path $StageDir `
    -DestinationPath $ZipPath `
    -CompressionLevel Optimal

Write-Host "Created: $ZipPath"
