# Rail-Rider (Derail Valley plinking rifles + cab rack) 0.5.1

A lever-action BB rifle, Dad's Derry-22 Magnum side-lever air rifle, a cab rack, a resettable rat gallery and scatter targets.
Requires Unity Mod Manager and Custom Item Mod 0.2.0 (`custom_item_mod`).

## Install

With Derail Valley closed, install the ZIP from [GitHub Releases](https://github.com/james-taplin/rail-rider/releases) through Unity Mod Manager, or extract its `RailRider` folder into the game's `Mods` folder.

## What's new in 0.5.1

Both rifles lie flat across the shop shelf. The rack and rat gallery face the aisle. All four previews sit behind the shelf lip. Purchased items and saved items are unchanged.

[Update feed](repositories.json) for Unity Mod Manager and DVMM.

## Added in 0.5.0

- Dad's Derry-22 Magnum is available in shops for $3,000. It uses Claude's revised model materials and fits the existing cab rack. Lower the rifle and click the rack to mount it.
- Either rifle can change the points by hitting an upper plate on a stock switch sign. Both use the same plate hit tolerance and respect the game's switching permissions and the UMM setting.
- Close BB hits can topple cans and bottles. Distant BB hits nudge cans and plink off bottles. Derry-22 hits shatter bottles and transfer more momentum to cans up close.
- Paper and unidentified surfaces use a neutral dirt thud. The Rail-Rider's shake, handling and bump rattles play 20% higher.

## Build and package
`powershell -File build.ps1` builds Release and assembles `build_out\RailRider\` (DLL, Info.json, `Models`, `Audio`). It never installs.
For a separate versioned stage use `-OutputRoot build_out\0.5.1`. After a successful unchanged Release build, `-PackageOnly` packages that DLL without rebuilding. It requires an up-to-date assembly at the package version. If the offline Unity fixture is present and MSBuild resolves its `Assembly-CSharp.dll`, set `$env:AssemblySearchPath_UseCandidateAssemblyFiles = 'false'` before building.
For a manual build install, copy the staged `RailRider` folder to the game's `Mods` directory with the game closed and remove any stale `RailRider.dll.*.cache` in the mod folder.
The compiled DLL references the game's assemblies via `DVRoot` (default `B:\SteamLibrary\steamapps\common\Derail Valley`); pass `-DVRoot` to `build.ps1` to change it.

## Layout
- `*.cs` - the mod. `Factories.cs` and `Derry22Factory.cs` build the rifles and rack, `RifleController.cs` handles rifle states, and `Ballistics.cs` handles live projectiles and impacts.
- `Models/` - shipped art, including `rail_rider_rifle.glb`, `sidelever52.glb`, the rack and item icons.
- `Audio/` - shipped sounds (16-bit mono WAV). Any can be replaced by the player.
- `Model_Work/`, `Audio_Work/`, `Models/*.py` - Codex's Blender and audio source scripts for the shipped art and sounds.
- `CODEX_*_BRIEF.md` - briefs given to Codex for the model and icons.

## Controls

Press **Y** to raise or lower, **U** to cock, and **left click** to fire. Hold **Shift** while aiming to zoom. The Derry-22's automatic safety releases when you raise it. Rifle keys and the debug spawning toggle are in the UMM panel.

| Debug keys | Spawns |
|---|---|
| F8 | Rail-Rider BB rifle and a line-up of targets |
| Alt+F8 | Dad's Derry-22 Magnum |
| Shift+F8 | Rifle rack |
| Ctrl+F8 | Rat gallery |
| F7 | One of each can and a bottle |

## Design
- Items are built in code (no asset bundle) and injected into Custom Item Mod's item list.
- Model contract is `RifleRefs` (Lever, RearSight, FrontSight, Muzzle, Chamber, RackDock named nodes in the GLB).
- Rack = native `GadgetWithSnapPoint` + `SnapPointGadget` (LongCylinder). DV's own snap code handles parenting and save/load of the rifle-on-rack link.
- Cocked state is saved in the rifle's save data (`rrCocked`). Props and scatter are created with `BelongsToPlayer = false`, so they are never saved.
- Both rifles simulate projectile travel, gravity and drag. The default zeros are 15 m for the Rail-Rider and 25 m for the Derry-22.
- Switch-sign hitboxes cover the upper plates on the four stock layouts. Nearer solid objects block a shot. The game applies its normal switching rules.

## Offline validation
`tests/Run-OfflineChecks.ps1` creates an ignored, isolated Unity 2019.4.40f1 Play Mode physics fixture using exact copies of the projectile/profile/callback/sign-target sources. DV switch/item services and presentation are substituted; this is not a game session. `-Baseline` checks the original projectile source at `0ad22ce` first. No game assets or assemblies are committed or packaged with the tests.

`tests/validate_native_signs.py` reads the installed railway scene using locally installed UnityPy and checks all four stock sign layouts and calibration. See [the framework handover](FRAMEWORK_HANDOFF.md) for 0.5.0 verification and outstanding in-game checks.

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

