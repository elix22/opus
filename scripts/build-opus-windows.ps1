# Opus for Windows: .\build-opus-windows.ps1 [-Architecture x64] [-BuildType Release]  ->  libs\windows\<arch>\<release|debug>\opus.dll
param([string]$Architecture = "x64", [string]$BuildType = "Release")
$ErrorActionPreference = "Stop"
$OpusDir = Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path)
$BuildDir = Join-Path $OpusDir "build-windows-$Architecture"
cmake -S $OpusDir -B $BuildDir -A $Architecture -DOPUS_BUILD_SHARED_LIBRARY=ON -DOPUS_BUILD_TESTING=OFF -DOPUS_BUILD_PROGRAMS=OFF `
    -DOPUS_INSTALL_PKG_CONFIG_MODULE=OFF -DOPUS_INSTALL_CMAKE_CONFIG_MODULE=OFF
if ($LASTEXITCODE -ne 0) { exit 1 }
cmake --build $BuildDir --config $BuildType --target opus
if ($LASTEXITCODE -ne 0) { exit 1 }
$Dll = Get-ChildItem -Path $BuildDir -Recurse -Filter "opus.dll" | Select-Object -First 1
if (-not $Dll) { Write-Host "opus.dll not found"; exit 1 }
$Out = Join-Path $OpusDir "libs\windows\$Architecture\$($BuildType.ToLower())"
New-Item -ItemType Directory -Force -Path $Out | Out-Null
Copy-Item $Dll.FullName $Out -Force
Write-Host "Copied $($Dll.FullName) to $Out"
