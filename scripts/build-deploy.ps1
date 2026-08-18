param(
    [ValidateSet("Release")]
    [string]$Configuration = "Release",

    [string]$GameDir = "",

    [switch]$NoDeploy,

    [switch]$Clean
)

$ErrorActionPreference = "Stop"
Set-StrictMode -Version Latest

$ScriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$Root = Split-Path -Parent $ScriptDir
$LocalConfig = Join-Path $ScriptDir "build.local.ps1"

$configuredGameDir = ""
$configuredHarmonyFallback = ""

if (Test-Path $LocalConfig) {
    . $LocalConfig

    if (Get-Variable AdofaiGameDir -ErrorAction SilentlyContinue) {
        $configuredGameDir = $AdofaiGameDir
    }

    if (Get-Variable HarmonyFallback -ErrorAction SilentlyContinue) {
        $configuredHarmonyFallback = $HarmonyFallback
    }
}

function Add-Candidate {
    param(
        [System.Collections.Generic.List[string]]$List,
        [string]$Value
    )

    if ([string]::IsNullOrWhiteSpace($Value)) {
        return
    }

    $normalized = [Environment]::ExpandEnvironmentVariables(
        $Value.Trim().Trim('"')
    )

    if (-not $List.Contains($normalized)) {
        $List.Add($normalized)
    }
}

function Find-AdofaiGameDir {
    param([string]$Explicit)

    $candidates = New-Object 'System.Collections.Generic.List[string]'

    Add-Candidate $candidates $Explicit
    Add-Candidate $candidates $env:ADOFAI_GAME_DIR
    Add-Candidate $candidates $configuredGameDir
    Add-Candidate $candidates "E:\SteamLibrary\steamapps\common\A Dance of Fire and Ice"
    Add-Candidate $candidates "C:\Program Files (x86)\Steam\steamapps\common\A Dance of Fire and Ice"
    Add-Candidate $candidates "C:\Program Files\Steam\steamapps\common\A Dance of Fire and Ice"
    Add-Candidate $candidates "D:\SteamLibrary\steamapps\common\A Dance of Fire and Ice"

    foreach ($candidate in $candidates) {
        $exe = Join-Path $candidate "A Dance of Fire and Ice.exe"
        $managed = Join-Path $candidate "A Dance of Fire and Ice_Data\Managed"

        if ((Test-Path $exe) -and (Test-Path $managed)) {
            return (Resolve-Path $candidate).Path
        }
    }

    throw "ADOFAI game directory was not found. Edit scripts\build.local.ps1 or pass -GameDir."
}

function Resolve-UmmDir {
    param(
        [string]$ResolvedGameDir,
        [string]$ManagedDir
    )

    $candidates = New-Object 'System.Collections.Generic.List[string]'

    Add-Candidate $candidates $env:ADOFAI_UMM_MANAGED_DIR
    Add-Candidate $candidates (Join-Path $ManagedDir "UnityModManager")

    if (-not [string]::IsNullOrWhiteSpace($configuredHarmonyFallback)) {
        Add-Candidate $candidates (
            Split-Path -Parent $configuredHarmonyFallback
        )
    }

    Add-Candidate $candidates (
        Join-Path $ResolvedGameDir "Mods\UnityModManager\UnityModManagerInstaller"
    )

    foreach ($candidate in $candidates) {
        $umm = Join-Path $candidate "UnityModManager.dll"
        $harmony = Join-Path $candidate "0Harmony.dll"

        if ((Test-Path $umm) -and (Test-Path $harmony)) {
            return (Resolve-Path $candidate).Path
        }
    }

    throw @"
UnityModManager references were not found.

SpectrumJudge requires UnityModManager.dll and 0Harmony.dll from the same directory.
Configured Harmony fallback:
$configuredHarmonyFallback
"@
}

function Find-Builder {
    # net481 is the runtime-facing target, so prefer Visual Studio/MSBuild.
    $vswhereCandidates = @(
        "$env:ProgramFiles(x86)\Microsoft Visual Studio\Installer\vswhere.exe",
        "$env:ProgramFiles\Microsoft Visual Studio\Installer\vswhere.exe"
    )

    foreach ($vswhere in $vswhereCandidates) {
        if (-not (Test-Path $vswhere)) {
            continue
        }

        $msbuild = & $vswhere `
            -latest `
            -products * `
            -requires Microsoft.Component.MSBuild `
            -find MSBuild\**\Bin\MSBuild.exe |
            Select-Object -First 1

        if ($msbuild -and (Test-Path $msbuild)) {
            return @{
                Kind = "msbuild"
                Path = $msbuild
            }
        }
    }

    $msbuildCommand = Get-Command msbuild -ErrorAction SilentlyContinue
    if ($msbuildCommand) {
        return @{
            Kind = "msbuild"
            Path = $msbuildCommand.Source
        }
    }

    $dotnet = Get-Command dotnet -ErrorAction SilentlyContinue
    if ($dotnet) {
        return @{
            Kind = "dotnet"
            Path = $dotnet.Source
        }
    }

    throw "Neither MSBuild nor dotnet was found."
}

function Invoke-Build {
    param(
        [hashtable]$Builder,
        [string]$Project,
        [string]$Config,
        [string]$ManagedDir,
        [string]$UmmDir,
        [switch]$DoClean
    )

    if ($Builder.Kind -eq "dotnet") {
        $properties = @(
            "-p:Configuration=$Config",
            "-p:AdofaiManagedDir=$ManagedDir",
            "-p:UmmManagedDir=$UmmDir"
        )

        if ($DoClean) {
            & $Builder.Path clean $Project @properties
            if ($LASTEXITCODE -ne 0) {
                throw "Clean failed: $Project"
            }
        }

        Write-Host "Restoring:  $Project"
        & $Builder.Path restore $Project @properties
        if ($LASTEXITCODE -ne 0) {
            throw "Restore failed: $Project"
        }

        Write-Host "Building:   $Project"
        & $Builder.Path build $Project @properties --no-restore
        if ($LASTEXITCODE -ne 0) {
            throw "Build failed: $Project"
        }

        return
    }

    $properties = @(
        "/p:Configuration=$Config",
        "/p:AdofaiManagedDir=$ManagedDir",
        "/p:UmmManagedDir=$UmmDir"
    )

    if ($DoClean) {
        & $Builder.Path $Project /t:Clean @properties /nologo
        if ($LASTEXITCODE -ne 0) {
            throw "Clean failed: $Project"
        }
    }

    Write-Host "Restoring:  $Project"
    & $Builder.Path $Project /t:Restore @properties /nologo
    if ($LASTEXITCODE -ne 0) {
        throw "Restore failed: $Project"
    }

    Write-Host "Building:   $Project"
    & $Builder.Path $Project /t:Build @properties /nologo /p:RestoreDuringBuild=false
    if ($LASTEXITCODE -ne 0) {
        throw "Build failed: $Project"
    }
}

$resolvedGameDir = Find-AdofaiGameDir $GameDir
$managedDir = Join-Path $resolvedGameDir "A Dance of Fire and Ice_Data\Managed"
$ummDir = Resolve-UmmDir $resolvedGameDir $managedDir
$deployDir = Join-Path $resolvedGameDir "Mods\SpectrumJudge"

$requiredManaged = @(
    "Assembly-CSharp.dll",
    "RDTools.dll",
    "UnityEngine.dll",
    "UnityEngine.CoreModule.dll",
    "UnityEngine.IMGUIModule.dll",
    "UnityEngine.TextRenderingModule.dll",
    "UnityEngine.UIModule.dll",
    "UnityEngine.UI.dll"
)

foreach ($name in $requiredManaged) {
    $path = Join-Path $managedDir $name
    if (-not (Test-Path $path)) {
        throw "Required ADOFAI assembly is missing: $path"
    }
}

foreach ($name in @("UnityModManager.dll", "0Harmony.dll")) {
    $path = Join-Path $ummDir $name
    if (-not (Test-Path $path)) {
        throw "Required UMM assembly is missing: $path"
    }
}

$builder = Find-Builder

Write-Host ""
Write-Host "SpectrumJudge build/deploy"
Write-Host "Game:       $resolvedGameDir"
Write-Host "Managed:    $managedDir"
Write-Host "UMM refs:   $ummDir"
Write-Host "Builder:    $($builder.Path)"
Write-Host "Config:     $Configuration"
Write-Host ""

$projects = @(
    (Join-Path $Root "src\SpectrumJudge.Core\SpectrumJudge.Core.csproj"),
    (Join-Path $Root "src\SpectrumJudge.Loader.UMM\SpectrumJudge.Loader.UMM.csproj")
)

foreach ($project in $projects) {
    Invoke-Build `
        -Builder $builder `
        -Project $project `
        -Config $Configuration `
        -ManagedDir $managedDir `
        -UmmDir $ummDir `
        -DoClean:$Clean
}

$stageDir = Join-Path $Root "out\SpectrumJudge"

if (Test-Path $stageDir) {
    Remove-Item $stageDir -Recurse -Force
}

New-Item $stageDir -ItemType Directory -Force | Out-Null

Copy-Item (Join-Path $Root "mod\*") $stageDir -Recurse -Force

$outputs = @(
    (Join-Path $Root "src\SpectrumJudge.Core\bin\$Configuration\netstandard2.0\SpectrumJudge.Core.dll"),
    (Join-Path $Root "src\SpectrumJudge.Loader.UMM\bin\$Configuration\net481\SpectrumJudge.dll")
)

foreach ($file in $outputs) {
    if (-not (Test-Path $file)) {
        throw "Expected build output is missing: $file"
    }

    Copy-Item $file $stageDir -Force
}

Write-Host ""
Write-Host "Staged:     $stageDir"

if (-not $NoDeploy) {
    $running = Get-Process `
        -Name "A Dance of Fire and Ice" `
        -ErrorAction SilentlyContinue

    if ($running) {
        Write-Host "Close ADOFAI and run this script again to deploy."
        Write-Host "Staged:     $stageDir"
        $NoDeploy = $true
    }

    if (-not $NoDeploy -and -not (Test-Path $deployDir)) {
        New-Item $deployDir -ItemType Directory -Force | Out-Null
    }
    elseif (-not $NoDeploy) {
        Get-ChildItem $deployDir -Force | ForEach-Object {
            if ($_.Name -ne "Data") {
                Remove-Item $_.FullName -Recurse -Force
            }
        }
    }

    if (-not $NoDeploy) {
        Copy-Item (Join-Path $stageDir "*") $deployDir -Recurse -Force
        Write-Host "Deployed:   $deployDir"
    }
}

Write-Host "Build, staging and requested deployment completed."
