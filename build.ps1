param(
    [string]$DVRoot = 'B:\SteamLibrary\steamapps\common\Derail Valley',
    [string]$OutputRoot = (Join-Path $PSScriptRoot 'build_out'),
    [switch]$PackageOnly
)
$ErrorActionPreference = 'Stop'
$dotnet = Join-Path $env:ProgramW6432 'dotnet\dotnet.exe'
if (-not (Test-Path $dotnet)) { $dotnet = (Get-Command dotnet).Source }
if (!$PackageOnly) {
    & $dotnet build (Join-Path $PSScriptRoot 'RailRider.csproj') -c Release --nologo "/p:DVRoot=$DVRoot" -p:NuGetAudit=false
    if ($LASTEXITCODE -ne 0) { throw 'build failed' }
}
$dll = Get-Item -LiteralPath (Join-Path $PSScriptRoot 'bin\Release\net48\RailRider.dll')
$version = [Version](Get-Content -LiteralPath (Join-Path $PSScriptRoot 'Info.json') -Raw | ConvertFrom-Json).Version
$assemblyVersion = [Reflection.AssemblyName]::GetAssemblyName($dll.FullName).Version
if ($assemblyVersion.Major -ne $version.Major -or $assemblyVersion.Minor -ne $version.Minor -or $assemblyVersion.Build -ne $version.Build) { throw 'DLL and package versions differ' }
if ($PackageOnly) {
    $inputs = @(Get-ChildItem -LiteralPath $PSScriptRoot -Filter '*.cs' -File) + @(Get-Item -LiteralPath (Join-Path $PSScriptRoot 'RailRider.csproj'))
    if ($inputs | Where-Object LastWriteTimeUtc -gt $dll.LastWriteTimeUtc) { throw 'Source changed after DLL build; build before packaging' }
}
$pkg = Join-Path $OutputRoot 'RailRider'
New-Item -ItemType Directory -Force $pkg | Out-Null
Copy-Item (Join-Path $PSScriptRoot 'bin\Release\net48\RailRider.dll') $pkg -Force
Copy-Item (Join-Path $PSScriptRoot 'Info.json') $pkg -Force
Copy-Item (Join-Path $PSScriptRoot 'repositories.json') $pkg -Force
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'README_BETA.txt') -Destination (Join-Path $pkg 'README.txt') -Force
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'LICENSE') -Destination $pkg -Force
New-Item -ItemType Directory -Force (Join-Path $pkg "Models") | Out-Null
Get-ChildItem -LiteralPath (Join-Path $PSScriptRoot 'Models') -File | Where-Object { $_.Extension -eq '.glb' -or $_.Name -in @('rail_rider_inventory.png','rail_rider_brand_plate.png') } | Copy-Item -Destination (Join-Path $pkg 'Models') -Force
$audioOut = Join-Path $pkg 'Audio'
New-Item -ItemType Directory -Force $audioOut | Out-Null
Get-ChildItem (Join-Path $PSScriptRoot 'Audio') -Filter '*.wav' | Copy-Item -Destination $audioOut -Force
Write-Host "Built (NOT installed): $pkg"

if (Test-Path (Join-Path $PSScriptRoot "Models\icons")) { New-Item -ItemType Directory -Force (Join-Path $pkg "Models\icons") | Out-Null; Get-ChildItem (Join-Path $PSScriptRoot "Models\icons") -Filter *.png | Copy-Item -Destination (Join-Path $pkg "Models\icons") -Force }
