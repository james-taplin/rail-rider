# Rail-Rider 0.4.0 staged checkpoint — 16 November 2026

Implemented and validated offline; **installed locally on 16 November 2026 at 00:34 UK**, following James's separate instruction. Not pushed or published. James owns DV gameplay testing. Current source is `B:/GitHub repo/dads-railrider`.

## Installation receipt

Derail Valley was confirmed closed immediately before copying and remained closed afterwards. Installed the verified 75-file 0.4.0 payload from source commit `6a8eae0` into `B:/SteamLibrary/steamapps/common/Derail Valley/Mods/RailRider`. Every installed payload file matches the staged SHA-256 inventory; DLL remains `9384C270DD671D3691B2646EC62116AB7EE7B267423911353F890E400589BF18`.

The previous 76-file installation was copied and independently hash-verified at `build_out/installation-backups/20261116-003400-before-0.4.0/RailRider`. Removed its stale `RailRider.dll.49910.cache`; retained the existing `Settings.xml` and `Models/README.txt` unchanged. Machine-readable receipt: `build_out/validation-0.4.0/installation-receipt.json`. No game launch or gameplay testing was performed. The staging-time statements below about the then-unchanged installation describe the earlier packaging check, before this separately authorized installation.

## Behavior and ownership

Rail-Rider owns shooting the upper direction plates of stock switch signs. A projectile reaching either plate calls the existing `VisualSwitch.Switch()` once and produces one metal impact. A nearer included solid collider wins. Posts, lower mechanisms, gaps between the plates and the broad native remote-control trigger do not count. The UMM checkbox defaults on and can disable this behavior.

The two thin rectangular trigger boxes are calibrated to the upper plates of the installed native `switch_sign` mesh. Small rounded perimeter corners use the rectangular approximation. All four stock layouts share that mesh; mirrored layouts counter the negative graphical scale for PhysX while preserving the measured target coordinates. Targets follow the sign transform and are not saved as items. The stock mesh remains unreadable; no production Read/Write setting, game prefab, model or bundle was changed.

Targets attach after native `VisualSwitch.Start`, with a one-time scan for switches already present when Rail-Rider loads. The local sibling hierarchy also matches the inspected Mapify stand arrangement. Unknown sign meshes with different names/bounds are skipped. Targets unregister when destroyed and are disabled immediately on Rail-Rider unload.

Native switching permissions, branch cycling, animation, positional switch audio and junction save handling remain with DV. The inspected `VisualSwitch.Switch` checks `JunctionSwitcherManager.IsSwitchingAllowed`, then invokes `Junction.Switch(REGULAR)`; it does not establish an occupied-track interlock. DV Signals' installed controller listens to the resulting `Junction.Switched` event. Neither game coexistence nor multiplayer is claimed from this inspection.

Hunting remains optional to Rail-Rider and depends on it. Switch contacts are resolved internally before external callbacks, including the chamber-to-muzzle bore check. The public two- and three-argument `Ballistics.Fire`, profile registration and single-registration `ContactCallbacks` API remain. Ordinary airborne contacts retain their external callback behavior; the pre-existing bore path still does not offer unrelated contacts externally. No new DLL dependency or callback registry was introduced.

## Validation evidence

Evidence lives under ignored `build_out/validation-0.4.0/`:

- Baseline Release compilation of source at task start: zero warnings/errors (`baseline-build.log`). Baseline commit `0ad22ce`; original untracked consolidation evidence was present and retained.
- 0.4.0 Release compilation against the installed native assemblies: zero warnings/errors (`release-build.log`).
- Original projectile source from `0ad22ce`: **9/9 checks pass** in an isolated Unity **2019.4.40f1 Play Mode** fixture (`baseline-checks.txt`).
- Current projectile, profile, callback and switch-target sources: **56/56 checks pass** in that fixture (`feature-checks.txt`). Exact source-copy SHA-256 records accompany each run. This exercises actual Unity casts, colliders, impulses and Harmony attachment; native DV/item services, presentation and the switch operation are explicit test substitutes. It does not run DV or the actual Hunting animal behavior.
- Native railway scene: **29/29 checks pass**, reading `level520` and `sharedassets520.assets` with UnityPy (`native-scene-checks.json`). Checks cover a representative instance of each of the four stock layouts, sibling ownership, absent native sign collider, layer, unreadability, mesh bounds, measured face coverage within the BB-radius tolerance and exclusion of the lower mechanism. Plate coordinates are read from production source. No extracted game geometry is retained or shipped.

The 56 checks include both plate faces from both sides in all four mirrored/yaw combinations, one-consumption behavior, a callback that would otherwise consume all hits, disabled setting/switch, native permission refusal via substitute, branch cycling, moved/rotated parents, unload/destruction, unknown art, nearer Train_Walkable obstruction, farther solids, bore contact, fast external rifle profile, saturated query buffers and a real Harmony Start postfix. Existing callback, gallery/bottle dispatch and prop impulse routes also pass their baseline regression checks. Gallery/bottle presentation and Hunting animals are substituted, not full content acceptance.

Initial restricted Unity launch stopped on machine-identity/licence access before compilation. The identical fixture succeeded with normal machine access using the existing licence. No licence files were modified. Unity logs retain the initial licence-client startup retry; there were no C# errors, feature exceptions or negative-scale collider errors in the successful feature run.

Reproduce with `tests/Run-OfflineChecks.ps1 -Baseline`, then without `-Baseline`; use the existing machine licence and the Unity 2019.4.40f1 Editor. `tests/validate_native_signs.py` requires locally installed UnityPy and reads the installed game without modifying it. All test-project generated files and its local Harmony copy are ignored and excluded from packages.

## Staged artifact

`build_out/0.4.0/RailRider/` is the fresh package folder. `build_out/0.4.0/Rail-Rider-0.4.0-beta.zip` wraps that folder for UMM. `build_out/validation-0.4.0/package-verification.json` records the exact file inventory, SHA-256 values, version, archive verification and confirmation that the existing installed 0.3.1 DLL/metadata stayed unchanged.

The stage contains 75 files; each file and each archived entry was SHA-256 verified against its source. Candidate DLL SHA-256: `9384C270DD671D3691B2646EC62116AB7EE7B267423911353F890E400589BF18`. Current ZIP SHA-256 after the readme revision: `3DE6A365861AAF741EB5FB5B225C458CBB7A565A5E4FD80604E8D00C32B48AD2`. At original staging, installed 0.3.1 DLL was still `A716E5033CCA50CA3B1AFACB0E76B9ACB5810A0DD5E0806FAAD99CD872F6F2F7`; see the installation receipt above for its later replacement. The compiled callback class decompiles identically to the baseline; no fixture/stub types appear in the candidate DLL.

Readme revision, 16 November: shortened `README_BETA.txt` and the packaged `README.txt` to 265 words, retaining player instructions and credits while removing old changelogs, implementation details and test notes. Updated the existing ZIP in place; verified that its other 74 files are unchanged. No rebuild, backup copy or installation was performed for this documentation edit. The installation receipt continues to describe the earlier installed readme.

After the successful unchanged Release build, packaging uses `build.ps1 -PackageOnly -OutputRoot build_out/0.4.0`; this avoids rebuilding production for fixture or documentation changes. The packaging path also includes the current beta readme, MIT licence and the existing placeholder fallback's brand texture. No D52/Derry content, game DLLs, test sources or debug symbols are shipped.

## Hunting build integration follow-up

The separate Hunting source project deliberately pins the old `Ballistics.cs` hash and fixture copies. Its build guard must be reviewed/refreshed before a future Hunting build uses these changed framework sources. Its integration project also hard-codes assembly version 0.3.1 despite compiling Rail-Rider sources. Those files were left untouched by this Rail-Rider-only release task; do not bypass its guard or let a future Hunting package overwrite 0.4.0 with an old-labelled framework. Existing runtime API compatibility is retained. Hunting's declared minimum RailRider-0.3.1 dependency accepts 0.4.0.

## Awaiting James in DV

Now installed: shoot both upper plates from both sides on left/right and outer-sign layouts; confirm visible movement, switch sound and route change once per shot. Check post/gap misses, a nearer obstruction, the UMM toggle, moving-cab shots and a Derry-22 shot if using Hunting. Save/reload the changed junction and check the installed Mapify/DV Signals combination. VR and multiplayer are unverified. These are gameplay acceptance checks, not an app-control or approval blocker.

This version is the original BB rifle/framework plus switch-sign shooting. It is distinct from the historical experimental 0.4/D52 build discussed in the older framework handover; that removed experimental DLL remains obsolete.
