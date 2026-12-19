# Rail-Rider 0.5.1 shop previews

CIM 0.2.0 AddShelfSample clones the supplied object with its gameplay pivot and a default 180 degree yaw. ShelfBounds.x/y reserve width and depth only. DV ShelfPlacer centres the slot at the front edge. Native flashlight and shovel samples in sharedassets5 sit above Y=0 and behind Z=0.

For other mods, orient only the sample under ShopData.shelfItem before the scanner is added. Measure the scaled, rotated meshes in shelf space. Centre X, put min Y at zero and max Z slightly negative. Leave the shelf root, scanner and gameplay prefab alone.

Offline Unity 2019.4.40f1 measured all four production GLBs using the production placement helper and a simulated CIM shelf hierarchy. X centres and minimum Y were zero, front edges were 25 mm behind the lip and all four fit their slots. James owns the in-game shop and purchase check. The update feed is repositories.json at the root of main, linked by Info.json and included in the package.

# Rail-Rider 0.5.0 Derry-22 integration

## Pellet switch hits and impact audio

Both rifles already routed switch plate contacts through the native switch operation. The play log showed BB switch hits and Derry-22 misses. The Derry-22 now shares the BB's 6 mm sweep radius for switch plates, with the pellet's narrower radius retained for ordinary collisions. The fixture verified pellet hits at the plate edge and misses outside the shared tolerance. Exact aim in the original play session is unknown.

Paper, cardboard and unknown surfaces use the existing dirt thud. Known metal, cans, rolling stock and switch plates keep their impact sounds. The Rail-Rider's shake, handling and bump rattles play at 120% of their previous pitch. The release build succeeded, 85 physics and routing checks passed, and the separate playback fixture verified the pitch settings and loaded all six dirt takes.

James authorised installation and the GitHub release. The install updated the DLL, cleared the stale UMM cache and preserved settings. All 84 files in the installed payload match `build_out/0.5.0/Rail-Rider-0.5.0.zip`. See the installation and ZIP verification receipts in `build_out/validation-switch-audio`. James's in-game switch and sound checks are pending.

## Derry-22 material restoration

The original port used the GLB from the DV Hunting 0.8.0 checkout. Claude's later material revision is in the separate `DVCAT-DVHunting-0.9.3.zip` transfer package under `Claudes Place/DV_Cat_Transfer`. Its asset SHA-256 is `01C364D9E9BF511B6A6DFB4EBD83AE49B9D596BBE2BE774B5B92559CF237931F`. The staged replacement is byte-identical to that export. All mesh and animation accessor buffers match the earlier asset, including geometry, UVs, vertex normals, animation samples and the rack and sight markers. The revised walnut colour and normal maps and the updated surface finishes live in the GLB.

The Unity fixture passed 37 checks, including binding Claude's walnut colour and normal maps and loading the revised roughness. James authorised installation on 11 December 2026 and confirmed the model looks good in game. The updated `build_out/0.5.0/Rail-Rider-0.5.0-beta.zip` matches all 84 files in that installation. Its two updated files are Claude's model and the DLL with the Alt+F8 fix. See `build_out/validation-derry22-render/installation-receipt.json` and `release-verification.json` in the same directory.

## Derry-22 debug spawn

The 11 December game log records successful shop registration and a failed Alt+F8 prefab lookup. Custom Item Mod 0.2.0 intercepts the non-generic `Resources.Load(string)` overload. The Derry-22 debug spawn now uses that overload, as the working rack command does. The rifle keeps its existing prefab path and save identity.

James authorised installing the fix. The install updated the DLL and homepage metadata, verified all 84 staged files, preserved settings and cleared the stale UMM cache. The game log now records a successful Derry-22 debug spawn. See `build_out/validation-derry22-spawn/installation-receipt.json`.

## Derry-22 rack fit

The Derry-22 already used the game's `LongCylinder` snap type. Its original mount point put the stock through both hooks. The 0.5.0 revision adjusts the Derry-22's `RackDock` before Custom Item Mod finalization, including when DV Hunting 0.8.0 supplied the item. The existing rack model and snap point are unchanged.

Blender found no mesh intersections in the corrected pose and measured about 1 mm of clearance at each hook. The registration fixture passed 35 checks, including both paths to the adjusted anchor. The updated ZIP is at `build_out/0.5.0/Rail-Rider-0.5.0-beta.zip`. James authorised installation on 11 December 2026. The install replaced the DLL, verified all 84 release files, preserved settings and removed one stale UMM cache. See `build_out/validation-derry22-rack/installation-receipt.json`. James's in-game snap, grab and save/reload checks are pending.

## Plinking impact tuning

The staged tuning changes only the impact response for cans and bottles. Both flight profiles retain their existing mass, speed, drag and zero. Rail-Rider BB bottle movement fades from 4 to 10 m, and a BB cannot shatter a bottle directly or during the resulting knockdown. Derry-22 hits still shatter bottles, and can hits use full incoming momentum through 8 m, fading to 35% transfer at 45 m.

James chose to retain the rounded can collider and accept that a distant BB nudge can tip the can. The grounded Unity fixture measured 2 cm of displacement and observed a tip in its representative case. The 9 historical baseline checks and 80 current checks passed. James authorised installing the tuned 0.5.0 stage on 6 December 2026. The install verified all 84 payload files, preserved `Settings.xml` and removed one stale UMM cache. The existing 0.4.0 ZIP contains the previous installed DLL. See `build_out/validation-plinking/installation-receipt.json`. Gameplay validation is pending James's check.

## Derry-22 port

Rail-Rider registers Dad's Derry-22 Magnum through Custom Item Mod and uses the existing rifle controller, rack, projectile and contact callbacks. The BB rifle and its 0.4.1 band repair remain part of the package. The Derry-22 retains its original Custom Item Mod name and resource path, `dvhunting.derry22` profile key, shop price and profile settings.

The original model, icon and seven sounds came from `B:/GitHub repo/DV HUNTING/parts/d52-sidelever` at DV Hunting commit `03eade2d5a5cf7c019825f4973e84c6e1a34507e`. The matching James Taplin MIT licence is included with Rail-Rider. Editable art remains in that source project.

DV Hunting 0.8.0 registers the same item at normal Harmony priority. Rail-Rider runs its Derry-22 registration later and checks the CIM list before building its own. The registrar that supplied the item also supplies Alt+F8. This preserves the existing Hunting release and keeps Rail-Rider usable on its own.

The Release build passed with zero warnings or errors. An isolated Unity 2019.4.40f1 Play Mode fixture passed 33 checks with real Harmony, the two registration implementations, the model and its clips. Game item services were substituted. The fixture covered single registration in both configurations, repeat finalization, resource identity, rack metadata, icon decoding and WAV format. The 84 files in the 0.5.0 ZIP matched the staged files.

James owns gameplay acceptance. Check shop stock and price, existing saved rifle restoration, carry/aim/cock/fire and safety animation, accessory sounds, rack fit and an Alt+F8 spawn in a loaded game. With both mods enabled, check that the shop carries one Derry-22 entry and a shot reaches Hunting's animal contact callback.

# Historical checkpoint — 16 November 2026: Rail-Rider 0.4.0

See `RELEASE_0.4.0.md` for the implemented Rail-Rider-owned switch-sign feature, offline evidence, staged package and James-owned gameplay checks. Following James's separate instruction, 0.4.0 was installed at 00:34 UK on 16 November with DV confirmed closed; 75 payload hashes verified, prior installation backed up and settings preserved. No game launch, gameplay testing or publication was performed. Public rifle/profile/contact APIs remain; Hunting is a dependent consumer, not the owner of switch shooting. Its separate build hash/fixture pins and hard-coded integration assembly version need review before its next rebuild; they were not changed here.

This new 0.4.0 is the normal BB rifle/framework with switch shooting, not the historical experimental 0.4/D52 DLL warned against below. It now replaces installed 0.3.1, which is retained in the verified backup. Older notes below are preserved as history; use the new release handover for current build/stage/install status.

# RailRider rifle framework checkpoint — 2 November 2026

## Current: 0.3.1 generic profiles + retained hunting API

James authorized Derry-22 integration through this framework. Normal source now has generic externally registered RifleProfile values, clip registration, public GltfLoader, profile-owned audio directories and shared profile-specific controller/projectiles. No D52 factory/tuning/assets or registration was added to RailRider.Main. DV Hunting owns Dad's Derry-22 Magnum. Both the original two-argument Ballistics.Fire and ContactCallbacks ABI remain. Alt is reserved by the framework spawner so DV Hunting owns Alt+F8.

The concurrent 0.3.1 rat-gallery animation-speed change in Main/RatGallery was preserved. A concurrently installed standalone build (381DC58681D8A267EC76BB95014D98F3EEEEA0B97DBAE42937C6F8C5297A7EBD) was compared against the integration build: all decompiled code identical, only AssemblyInformationalVersion repository metadata differs. Current installed integration-built framework SHA256 is A716E5033CCA50CA3B1AFACB0E76B9ACB5810A0DD5E0806FAAD99CD872F6F2F7. Its source project still builds normally; standalone build_out/ZIP from the concurrent task remains intact.

DV Hunting 0.3.1 Derry-22 package/install includes framework 0.3.1; 20 runtime hashes verified at 01:32 UTC. Receipt `B:/GitHub repo/DV HUNTING/build/cat-alpha-031-derry22-install-receipt.json`; full prior mods backup `backups/20261102-013233-before-derry22-031`. Build zero warnings/errors; offline asset/contact checks92, compiled integration25, native cat save37 pass. No game launched. See `B:/GitHub repo/DV HUNTING/DERRY22_HANDOFF.md`. Earlier 0.3.0 notes and hashes below are historical, superseded by this checkpoint.

James directed that the D52/Sidelever rifle be removed from RailRider 0.4 and preserved under DV Hunting for later integration. RailRider 0.3+ becomes the rifle-framework dependency.

Current source is based on original 0.3 HEAD `c3ee490` (BB rifle, rack, rat gallery, props). Seven shared C# files and version/readme metadata were restored from that baseline after preserving the entire current source and diff. The proven optional `ContactCallbacks.cs` and callback-enabled `Ballistics.cs` are now in this ordinary source project so a normal build retains hunting support. `GltfLoader.cs` and original framework assets remain. Unrelated Nexus description/permissions edits were not reset. Git history/index were not rewritten.

Required compatibility contract, in addition to UMM version >=0.3.0:

`RailRider.ContactCallbacks.Register(Action<Vector3> discharged, Func<Collider, Vector3, Vector3, bool> impact)` returns an IDisposable registration. Native shot discharge calls `NotifyDischarged`; a contact is offered before ordinary impact handling. No registration leaves stock behaviour unchanged. A handled contact retains the existing one-consumption behaviour and skips native duplicate impact processing.

The installed DLL is the previously verified callback-enabled 0.3 binary, SHA256 `614134BAB3F79EDBA001A957655360C1D51DAC109DC5C0A91BF091CA9D1A225C`. It is **not** the original unpatched 0.3 release ZIP DLL. A version number alone is not sufficient: future builds must preserve the callback API. Do not install the removed 0.4 DLL.

D52 content/source/authoring now lives at `B:/GitHub repo/DV HUNTING/parts/d52-sidelever`; see its README and migration manifests. D52 is not registered by this framework or current DV Hunting. Existing D52 saved items were not edited; later DV Hunting integration must review the original item identity deliberately.

The source project compiles successfully with zero warnings/errors (`B:/GitHub repo/DV HUNTING/build/railrider-framework-source-check.log`). That source-check DLL was not substituted for the established installed binary. Normal `build.ps1` remains the packaging entrypoint; it never installs. The staged `build_out/RailRider` package has also been restored to the verified framework binary/metadata and has no D52 assets. Generated old `bin/obj` files are not authoritative packages; build before using generated outputs.

DV Hunting's integration project now compiles these normal framework sources directly rather than injecting duplicate Ballistics/ContactCallbacks files. Its legacy Build.ps1 guard expects the promoted callback Ballistics hash and still must be reviewed for future framework changes. Do not rebuild unchanged rabbit assets merely to update this handover.

Backups of installed RailRider 0.4, cat 0.2.1 and the prior staged framework package: `B:/GitHub repo/DV HUNTING/backups/20261102-002845-railrider-framework-split`. James owns gameplay testing; no DV launch or save editing was performed.
