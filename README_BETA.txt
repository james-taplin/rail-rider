Rail-Rider plinking rifle - 0.4.0 BETA (UMM)

A lever-action BB rifle for plinking, plus a cab rifle rack, six generic cans and a breakable green glass bottle.
Beta: expect rough edges. Hand-built props and no hand model. Includes the adult rifle model and 40 firing, cocking, shake and impact sound clips.

WHAT IS NEW IN 0.4.0
- Shoot the upper direction plates of stock switch signs to change the points, like the shootable switches in Half-Life's On A Rail. The shot must reach the plate; posts, nearby empty space and shots blocked by nearer solid scenery do not count.
- Uses DV's normal switching operation, permission checks, animation, sound and junction save handling. There is no added occupied-track interlock.
- Rail-Rider owns switch shooting and works without DV Hunting. Other rifles using Rail-Rider's projectile framework can use it too. Disable it with "Shoot upper switch signs to change the points" in the UMM panel.
- Offline build, native-scene calibration and isolated Unity physics checks passed. Actual gameplay, Mapify/DV Signals coexistence and save/reload acceptance await James's testing.

WHAT WAS NEW IN 0.3.1
- Rat gallery: the rats drop, the reset disc swings and the rats pop back up noticeably faster (1.8x). Adjustable in the mod panel (Rat gallery animation speed).

WHAT WAS NEW IN 0.3.0
- New shop item: the Rail-Rider Rat Gallery. Four steel rats and a round reset disc in a steel housing. Shoot a rat and it drops and stays down; shoot the disc and every fallen rat stands back up. Sold in the shops alongside the rifle and rack. Ctrl+F8 (debug) puts one on the floor in front of you.

WHAT WAS NEW IN 0.2.1
- Hold Shift while aiming for a subtle zoom (half of the normal right-click zoom). The camera near plane is pulled in while aiming so the rifle no longer clips.
- An empty rack can be taken off the wall again (it stays fixed while it holds a rifle).
- Rear sight is now level with the front blade and sits flush on the receiver.
- Wooden surfaces get their own impact sounds; the cocking stroke is back to the original ratchet.

WHAT WAS NEW IN 0.2.0
- New rack model: pine backing board with two steel hooks and leather linings. The rifle hangs muzzle-left with the carved stock side facing the cab.
- New rifle model and engraving (relief-lit wood, lever-action detail), new inventory art and icons for the rack, cans and bottle.
- Sampled sounds: cock, shot, shake rattles, and impact sounds that depend on what you hit (can, glass, locomotive, brick, ground, other).
- Cans and bottles are now litter near stations (not sold), can be binned in skips, and are never saved.
- Mod panel: Scatter toggle and "Clear all loose Rail-Rider items".

REQUIRES
- Unity Mod Manager
- Custom Item Mod 0.2.0 (id: custom_item_mod)

INSTALL
Drop the zip into Unity Mod Manager (or unzip the RailRider folder into <Derail Valley>\Mods). Start the game.
The rifle, the rifle rack and the rat gallery are sold in the normal shops. The six cans and the green glass bottle are NOT sold: they turn up as litter on the ground and around bins near stations (and you can bin them in a dumpster like any other junk).

CONTROLS (rebindable in the mod's UMM panel; defaults are guesses that may clash with your bindings)
- Pick the rifle up as normal.
- Hold Shift while raised: subtle zoom
- Y  raise / lower the rifle (sights only, no hip fire)
- U  cock the lever (one stroke per shot; lowers the rifle first and returns to aim afterwards)
- Left click while raised and cocked: fire. Raised but uncocked gives a dry click.
- Shake / turn your view quickly and the rifle rattles. Drop or knock it and it rattles.
- Rack: place it on a cab surface with the normal gadget placement; with the rifle held and lowered, click the rack to hang it. Take it out by grabbing it.
- Debug spawn (can be switched off in the panel): F8 rifle at your feet plus a plinking line-up (6 random cans and 2 bottles) in front of you, Shift+F8 rack, Ctrl+F8 rat gallery, F7 one of every can and a bottle in a row.

SAVES / CLEAN-UP
- Litter cans and bottles are never written to your save and are removed again when you walk away from them (unless you moved or shot them).
- Mod panel: "Scatter" toggle, and "Clear all loose Rail-Rider items" which deletes every loose rifle, rack, can and bottle. Racked rifles, attached racks, held items and inventory are not touched.

BEHAVIOUR
- 4.5 mm steel BB, 90 m/s, real air drag and gravity, zeroed for 15 m. It takes real time to arrive (about 0.18 s to 15 m).
- Hits push small props at the contact point (boosted well beyond real BB force for gameplay). Locos, heavy things and scenery stop the shot. Upper switch-sign plates request normal native switching when the feature is enabled.
- The glass bottle shatters when hit or knocked hard.

KNOWN ISSUES / PLEASE REPORT
- Rack: placement, rifle docking and save/load of a racked rifle are untested in the wild.
- Key defaults, aim pose and sight alignment may need tuning on other setups (FOV, resolution).
- Shop shelf and shop icons for the rifle are placeholders (inventory icon is final art).
- Please send Player.log (Derail Valley data folder) with any report. Turn on "Verbose log" in the mod panel first to get hit and shot details.

CREDITS
Code and integration: James / Claude. Rifle model and art: Codex. Item framework: Custom Item Mod by Tostiman.
