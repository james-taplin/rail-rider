# Rail-Rider (Derail Valley plinking rifles + cab rack) 0.5.0 beta

A lever-action BB rifle, Dad's Derry-22 Magnum side-lever air rifle, a cab rack, a resettable rat gallery and scatter targets.
Needs Unity Mod Manager and Custom Item Mod 0.2.0 (`custom_item_mod`). Beta: tested in game by the author only; see `README_BETA.txt` for what is still unproven.

## Build and package
`powershell -File build.ps1` builds Release and assembles `build_out\RailRider\` (DLL, Info.json, `Models`, `Audio`). It never installs.
For a separate versioned stage use `-OutputRoot build_out\0.5.0`. After a successful unchanged Release build, `-PackageOnly` packages that DLL without rebuilding. It requires an up-to-date assembly at the package version. If the offline Unity fixture is present and MSBuild resolves its `Assembly-CSharp.dll`, set `$env:AssemblySearchPath_UseCandidateAssemblyFiles = 'false'` before building.
Install = copy that folder to `<Derail Valley>\Mods\RailRider` with the game closed, and delete any stale `*.cache` there.
The compiled DLL references the game's assemblies via `DVRoot` (default `B:\SteamLibrary\steamapps\common\Derail Valley`); pass `-DVRoot` to `build.ps1` to change it.

## Layout
- `*.cs` - the mod. `Factories.cs` builds the items, `RifleController.cs` is the rifle state machine, `Ballistics.cs` the live BB, `Scatter.cs` the litter, `Props.cs` the cans and bottle.
- `Models/` - shipped art: `rail_rider_rifle.glb`, `rail_rider_rack.glb`, `rail_rider_inventory.png`, `icons/`.
- `Audio/` - shipped sounds (16-bit mono WAV). Any can be replaced by the player.
- `Model_Work/`, `Audio_Work/`, `Models/*.py` - Codex's Blender and audio source scripts for the shipped art and sounds.
- `CODEX_*_BRIEF.md` - briefs given to Codex for the model and icons.

## Controls (UMM panel can rebind)
Y raise/lower, U cock, left click fire, Shift while aiming = subtle zoom. F8 debug spawns the BB rifle and targets, Alt+F8 the Derry-22, Shift+F8 the rack, Ctrl+F8 the rat gallery and F7 one of each prop.

## Design
- Items are built in code (no asset bundle) and injected into Custom Item Mod's item list.
- Model contract is `RifleRefs` (Lever, RearSight, FrontSight, Muzzle, Chamber, RackDock named nodes in the GLB).
- Rack = native `GadgetWithSnapPoint` + `SnapPointGadget` (LongCylinder). DV's own snap code handles parenting and save/load of the rifle-on-rack link.
- Cocked state is saved in the rifle's save data (`rrCocked`). Props and scatter are created with `BelongsToPlayer = false`, so they are never saved.
- BB is a live projectile (gravity, drag, travel time), zeroed for 15 m.
- Shoot either upper plate of a stock switch sign to request the normal native switch operation. Rail-Rider owns this feature; Hunting is optional and remains a dependent mod. Posts and nearby empty space do not count, and nearer solid impacts block the shot. Toggle it in the UMM panel.
- Switch-sign hitboxes follow the native sign and cover the four stock layouts. Replaced meshes with different bounds are skipped. Switching restrictions remain native; no occupied-track interlock is added.

## Offline validation
`tests/Run-OfflineChecks.ps1` creates an ignored, isolated Unity 2019.4.40f1 Play Mode physics fixture using exact copies of the projectile/profile/callback/sign-target sources. DV switch/item services and presentation are substituted; this is not a game session. `-Baseline` checks the original projectile source at `0ad22ce` first. No game assets or assemblies are committed or packaged with the tests.

`tests/validate_native_signs.py` reads the installed railway scene using locally installed UnityPy, checks all four stock sign layouts and calibration, and exports no game geometry. See `RELEASE_0.4.0.md` for evidence and the checks awaiting James in DV.

## Licence
MIT, see `LICENSE`. Requires Custom Item Mod by Tostiman, which has its own licence and is not included here.

## Shop prices (career base prices)
Scaled against DV's own General Store items, read from the game's scene data: Hammer $300 (stock 10), Soldering Gun $5,000 (stock 3).

| Item | Price | In hammers | In soldering guns |
|---|---|---|---|
| Rail-Rider rifle | $1,500 | 5 | 0.3 |
| Dad's Derry-22 Magnum | $3,000 | 10 | 0.6 |
| Rail-Rider rifle rack | $600 | 2 | 0.12 |
| Rail-Rider rat gallery | $900 | 3 | 0.18 |

Cans and bottles are never sold (litter only); their listed prices ($5, $8) are unused.

## Hunting framework handover
Rail-Rider 0.5.0 includes the Derry-22 as a separate shop item. It preserves the original item name and resource path for existing saves. With DV Hunting 0.8.0 also loaded, its earlier item registration takes precedence. See [the framework handover](FRAMEWORK_HANDOFF.md) for provenance and validation.

