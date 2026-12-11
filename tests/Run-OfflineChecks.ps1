param(
    [string]$Unity = 'B:\Games\Unity 2019.4.40f1\Editor\Unity.exe',
    [string]$DVRoot = 'B:\SteamLibrary\steamapps\common\Derail Valley',
    [switch]$Baseline,
    [string]$EvidenceRoot
)
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$project = Join-Path $PSScriptRoot 'UnityProject'
$evidence = if ($EvidenceRoot) { $EvidenceRoot } else { Join-Path $root 'build_out\validation-0.4.0' }
New-Item -ItemType Directory -Force "$project/Assets/Plugins", "$project/Packages", "$project/ProjectSettings", $evidence | Out-Null
$production = @('Ballistics.cs','Breakable.cs','ContactCallbacks.cs','RifleProfile.cs','SwitchSigns.cs')
foreach ($name in $production) { Copy-Item -LiteralPath "$root/$name" -Destination "$project/Assets/$name" -Force }
if ($Baseline) {
    $original = & git -C $root show '0ad22ce:Ballistics.cs'
    if ($LASTEXITCODE -ne 0) { throw 'Cannot read baseline Ballistics source' }
    [IO.File]::WriteAllLines("$project/Assets/Ballistics.cs", [string[]]$original)
}
Copy-Item -LiteralPath "$PSScriptRoot/Stubs.cs", "$PSScriptRoot/SwitchSignChecks.cs" -Destination "$project/Assets" -Force
Copy-Item -LiteralPath "$DVRoot/DerailValley_Data/Managed/UnityModManager/0Harmony.dll" -Destination "$project/Assets/Plugins" -Force
[IO.File]::WriteAllText("$project/Packages/manifest.json", '{"dependencies":{"com.unity.modules.physics":"1.0.0"}}')
[IO.File]::WriteAllText("$project/ProjectSettings/ProjectVersion.txt", "m_EditorVersion: 2019.4.40f1`nm_EditorVersionWithRevision: 2019.4.40f1 (ffc62b691db5)`n")
$layers = @('Default','TransparentFX','Ignore Raycast','','Water','UI','','','Terrain','Player','Train_Big_Collider','Train_Walkable','Train_Interior','Interactable','Teleport_Destination','Laser_Pointer_Target','Camera_Dampening','','','','Render_Elements','No_Teleport_Interaction','Inventory','Controller','Hazmat','PostProcessing','Grabbed_Item','World_Item','Reflection_Probe_Only','Gadget_Mesh_Placing','','')
$tagManager = @('%YAML 1.1','%TAG !u! tag:unity3d.com,2011:','--- !u!78 &1','TagManager:','  serializedVersion: 2','  tags: []','  layers:')
$tagManager += $layers | ForEach-Object { '  - ' + $_ }
$tagManager += @('  m_SortingLayers:','  - name: Default','    uniqueID: 0','    locked: 0')
[IO.File]::WriteAllLines("$project/ProjectSettings/TagManager.asset", $tagManager)
$mode = if ($Baseline) { 'baseline' } else { 'feature' }
$method = if ($Baseline) { 'SwitchSignChecks.BeginBaseline' } else { 'SwitchSignChecks.Begin' }
$log = Join-Path $evidence "$mode-unity.log"
$copies = foreach ($name in $production) {
    $sourceHash = (Get-FileHash -LiteralPath "$root/$name").Hash
    $fixtureHash = (Get-FileHash -LiteralPath "$project/Assets/$name").Hash
    if ((!$Baseline -or $name -ne 'Ballistics.cs') -and $sourceHash -ne $fixtureHash) { throw "Stale source: $name" }
    [pscustomobject]@{ file=$name; sourceSHA256=$sourceHash; fixtureSHA256=$fixtureHash }
}
$copies | ConvertTo-Json | Set-Content -LiteralPath "$evidence/$mode-source-hashes.json"
if (Test-Path -LiteralPath "$project/checks.txt") { Remove-Item -LiteralPath "$project/checks.txt" -Force }
if (Test-Path -LiteralPath "$evidence/$mode-checks.txt") { Remove-Item -LiteralPath "$evidence/$mode-checks.txt" -Force }
$arguments = @('-batchmode','-nographics','-projectPath',('"'+$project+'"'),'-executeMethod',$method,'-logFile',('"'+$log+'"'))
$process = Start-Process -FilePath $Unity -ArgumentList $arguments -WindowStyle Hidden -PassThru
$process.WaitForExit()
if (Test-Path -LiteralPath "$project/checks.txt") { Copy-Item -LiteralPath "$project/checks.txt" -Destination "$evidence/$mode-checks.txt" -Force }
if ($process.ExitCode -ne 0 -or !(Test-Path -LiteralPath "$evidence/$mode-checks.txt")) { throw "Offline checks failed: inspect $log" }
Get-Content -LiteralPath "$evidence/$mode-checks.txt"
if (!(Select-String -LiteralPath "$evidence/$mode-checks.txt" -Pattern '^CHECKS=\d+ FAILURES=0$')) { throw 'Checks did not report success' }
