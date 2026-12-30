# DiveModule — the space dive's asteroids

Read the [root AGENTS.md](../../../../AGENTS.md) first (game, rules, module map). Change this module's description
here, not in the root file.

## The idea
The space-dive prototype (2026-12-13): loose physical rocks floating all around `DiveScene`'s platform, to be
pulled with the rope ([GrappleModule](../GrappleModule/AGENTS.md)). The plain rocks break into nothing; the crystal
rocks fall apart into smaller ones and crystals that fly into the player. The crystals are the crew's money (sold at the trader); no respawn.

## Status
Prototype. Checked on the host in Play mode: 25 asteroids spawn in `DiveScene`, the server simulates them, the rope
moves them, one put over the platform falls and lies on it. **Not checked with two players.**

## Assembly
`Features.DiveModule` (layer 5 since 2026-12-15, was 3; references Mirror, Zenject, CharacterMovableModule and FloatingControllerModule for the player's body, WeaponModule.Contracts, NetworkModelModule, FlightFieldModule for the rock break effect, ShipModule for `OverboardDriftBody`, AudioModule and FMODUnity for the break sound, PlayerLifeModule (same layer, it does not know this one) for deaths and the respawn place, CameraModule, Game.Connection and GameCoreModule.Contracts for the opening shot).
- `DiveAsteroidField` (NetworkBehaviour on the `DiveAsteroidField` scene object in `DiveScene`; refs: the
  `DiveAsteroidSpawner` next to it, which holds the shape prefabs and spawns): on the first frame the server side and the injection are both there, the server lays the field out around
  the object (`DiveAsteroidLayout`) and puts every asteroid into the list of far rocks (see "Far rocks are data"); those
  near a player become objects in the field's scene from there (the lobby can still be the active scene). Not in `OnStartServer` / `Start`: Mirror starts a scene object before the scene context injects
  it, and `Start` runs before Mirror spawns it.
- **The field is separate places with empty space between them (since 2026-12-25, `Places` > `Is On` in the field configuration;
  off gives the spirals below back).** Why: in the playtest nobody left the platform, about a whole run's crystals lay within 140 m, and
  small-to-big belts looked like a pattern. `DivePlacesLayout` (pure, `Scripts/Places`):
  - A **place kind** is data (`DivePlaceKind`): a shape (`Heap`, `Bow` ending at the big rock, `Ring`, `Spiral` round it), one big rock and
    other rocks of **mixed sizes**, the gap. How many there are and how far out is up to the sectors since 2026-12-29 ("Sectors" below); the counts and distances named here are the ones from before.
    12 kinds, 70 places for two players, 80 for four, about 1 320 / 1 440 rocks with the greys (and 641 props): **as many of every
    size as the spirals had** (about T0 60, T1 70, T2 110, T3 95, T4 55, T5 25, seeds 330, grey 438) plus the `First crumbs` below, only mixed and moved apart. A first try with
    870 rocks and few big ones looked bare: the big ones fill the space. Rocks of a place are never sorted by size.
  - Places go in from the nearest out, each `Empty Space` 14 to 40 m from one already there, on the emptiest side: from every place the
    next one is in sight. Space is measured between rocks (`DivePlaceGroup`), not between the balls round the places.
  - `Spread` (`DivePlaceSpread`): the shape's line bends in long waves and every rock lies up to so many metres beside it, 4 to 18 m by kind; with none the
    bridges looked drawn with a ruler.
  - `Near Rocks` / `Near Distance`: 190 props more (was 260), only 26-120 m from the platform, 16 m from one to the
    next: the unbreakable anchors to fly along once the small rocks there are gone.
  - `Strewn Rocks` (a sector's since 2026-12-29): single crystal rocks anywhere between the places. `DiveFieldGrid` finds the near rocks, a field is laid out in 0.06 to 0.1 s.
  - **`First crumbs`** (9 heaps at 36-68 m, 2 more per further player): small rocks and T1 with a T2 now and then, for the first upgrades. The crew may
    not buy rope or air first, so what a basic tank and rope reach has to be enough: within 70 m about 110 rocks worth 800, for four 155 worth 1 150.
  - What lies near is worth little on purpose (a rock with all its pieces, two players): under 110 m about 1 750, 110-180 m about 1 900,
    180-260 m about 12 000, farther some 73 000 (the spirals: 3 900 under 110 m, 7 700 at 110-180 m). A broken big rock leaves small ones, so far places hold small rocks too.
  - **Props (since 2026-12-25, `Prefabs/Props`, models in `Global/Packages/PLX/Props01`):** two fridges, two rails, a trestle, a cone, four signs hang among
    the rocks, 900 (130 and 390 were met too seldom), to hook and fly along; the greys stay. A prop is a grey rock with another look: an unbreakable size
    class of its own at the end of `Size Classes` (count, length, mass) and its prefab in the spawner's `Shape Sets`, so the rope, the
    sync, the rest and the far drawing are the rocks'. Prefabs are 1 m on their longest side, so the class's size is
    the real length: the artist's metres times 1.76, as the hero is scaled (was 1.5 until 2026-12-26), one share for all, never one prop alone. `Keeps Colours` on its `DiveAsteroidDamageTint` keeps the grey off.
    Their materials are on `GiveMeTheMoon/View Fade Lit` (since 2026-12-26), so a prop in the camera's way breaks into dots like a rock.
    A new prop: prefab, class, shape set, `spawnPrefabs` in `GlobalScene`; `DivePropPrefabTests` holds the rules.
  - **Big props (since 2026-12-26, models in `Global/Packages/PLX/Props02`):** a school bus, an ice cream van, a camper, a speedboat, a tugboat, a
    submarine (6.8 to 14.5 m), three armchairs and three televisions. Fewer props in all, 900 -> 641: the ten first kinds 900 -> 307, the new ones 334.
    Meshes are baked for the game (`Meshes/Props`): 1 m long, centred, one part per material (`Body`, `Decals` cut out, `Glass` transparent), and a hull
    of its own (two for the van and the tugboat). Far models: the boats' are the artist's (4 LODs), the others' are the near one with its points
    pulled together (about a quarter of the triangles, under a tenth of the screen's height). The boats' one texture is put together from the pack's
    maps; the shared palette they need was not in the pack, so its colours were rebuilt from the pack's own list (`Preflight.json`).
  - **The fridges' doors dangle (`DivePropDoor`), on every peer by itself, not synced:** an unseen body on a `HingeJoint` (0-125 degrees)
    swings outside the prop's hierarchy, the seen door copies its angle, so it stays on its hinges on a client too. The door has no collider: the fridge is
    one box, an open door goes through a player. Farther than `Swing Distance` (50 m) from the camera, and as a far rock, the doors are shut: 122 of them swinging took 1.3 ms a frame.
  - Grey unbreakable rocks (`Grey Share` 1: all of their counts) hang in the empty space for the rope.
  - `Is New Every Run`: another field each run; the seed is in the run log (`field_laid_out`). Off: always the field's `Seed`.
  - **Islands with air (a trial, may go again):** `Island Count` 4 at 140-380 m, `DiveAirIsland.prefab` (the start platform's island, an overboard
    area with no return point, a 22 m air bubble), spawned by `DiveAirIslands`. Checked on the host: gravity holds, the tank refills.
  - **The cartridge's island** (`CartridgeIsland`, since 2026-12-28) is a scene instance of `DiveAirIsland.prefab` at (260, -42, -219), 340 m from the
    shop, behind the planet's remains: it must not be seen from there (100 of 100 sight lines from the platform to it and its bubble end on the remains; was (140, 30, 0), in plain
    sight). Scale 1.7 (0.65 for the others: a player who ropes onto it from the yellow plane comes in fast and slid off a small one), its `AirBubble` 23.5 so that the bubble (20 m) stays hidden. Its `ZenAutoInjecter` is removed there: on
    an object of the scene it breaks the scene's injection. `DiveClearSpace` (46 m, a scene object at the same place) keeps the field's rocks away; the
    field asks every one in `_clearSpaces`; two more keep the yellow plane's way back free before the shop (PlaneModule). Moving the island: move both and the cartridge, clear of the planet's remains but behind them.
  - Not checked: a client, the feel of the distances, the crystals' value against the prices.
- **Before that, and with the places off, the field is four spirals of rocks (since 2026-12-20; before that day's change ten straight chains, whose far rocks
  hid behind the near ones seen from the station, and first an even ball, which looked like noise).**
  `DiveAsteroidChains` (pure) gives the axes: `Chain Count` directions out of the platform, each next one turned by the
  golden angle and at another height, up to `Chain Max Height` (about 49 degrees) up and down. `DiveAsteroidSpiral`
  (pure) winds each chain round its axis: seen from the platform it opens to `Chain Spiral Angle` (60 degrees off
  the axis from 2026-12-21, was 36; the numbers of now are below), so every turn lies outside the one before it, while it leads
  from the inner to the outer radius. `Chain Spiral Opening` (0.5; 1 = evenly, as before) opens it wide right by the platform: opened evenly,
  the first turns lay in one heap there, where most rocks are. Angle 0 gives straight lines back.
- A size class with `Is In Chains` is dealt out to the chains in turn and spread evenly over its own `Distance Share`
  (since 2026-12-20; before that the share gave only the order and `Chain Step Growth`, now gone, the places), so a kind
  lies where its numbers say. `Chain Spread` (2 m by the platform, 8 m at the
  end, was 3 and 13) moves each one off its place: with 0.5 and 1.5 m the row looked drawn with a ruler.
- The field drops every rock into the weightless drift as it spawns it (`ILooseBodyDrift`, since 2026-12-21): left to the overboard
  check, all of them fell about 3 m off their places first, some 15 m, into their neighbours.
- **Between the spirals** lie the plain Small rocks and `Chain Stray Share` (0.2; at 0.3 the spirals dissolve) of every chain kind's rocks: to all sides
  of a ball, each rock at its own kind's `Distance Share` of the way from the inner to the outer radius (most in the
  middle of the range), on the emptiest of 24 random sides, largest first. Share 0 puts them all back into the chains.
- **Since 2026-12-24 a spiral is a road**: a player goes along it from rock to rock, the next one always near, out to the biggest ones (rocks
  thrown about are hard to find). A chain's rocks stand one after another, each a step from the last (`Chain Gap`: 5 m plus 0.6
  of the rocks' width, edge to edge: 7 m at T0, 10 at T2, 20 at T4, 30 at T5; `DiveAsteroidSpiral.NextTurn`), and the spiral winds as far as that needs
  (about 5.5 turns; `Chain Spiral Turns` is gone). A rock with no room (the remains, the shop's way) moves on along the
  spiral. `Chain Spiral Angle` 65, `Chain Spiral Opening` 0.25 (the first turns far enough apart to tell them), `Chain Spread` 1.5-4 m,
  `Chain Stray Share` 0: no crystal rock of a chain kind lies off the roads. Tried the same day and refused: no spirals at all (stray share 1).
  Measured in the game's own layout: all rocks placed, the next rock is among the two nearest for 81-100 % of each tier. Known limit: where a
  road runs into the planet's remains it goes on behind them, 3 to 5 holes of 60-150 m in each one.
- **`Is Even Fill`** (field configuration, since 2026-12-22, for tests) turns the chains off: every kind is scattered at
  random, evenly by volume, through its own `Distance Share`, so tiers still lie farther out the bigger they are.
- `DiveAsteroidLayout` (pure) puts it all together: a gap kept between sizes' spheres, a spot that does not fit after a
  number of tries is skipped, the same seed gives the same field.
- **Size classes (2026-12-15)**: every rock belongs to one of the configuration's size classes (Small, Medium, Large),
  so how the rope pulls it is tuned per class: the class's `Mass` (the same for every rock of the class, whatever its
  width; was `Density` 30 × size³, a 0.8 m rock 7 times lighter than a 1.5 m one) and its `Drift Linear / Angular
  Damping` off the platforms (angular 5 for every class since 2026-12-17, was 0.4: spin dies down in a fraction of a
  second, against motion sickness). The size within a class stays random (the look, the health). The layout gives each
  placement its class index; the field sets it on the rock (`DiveAsteroid.ServerSetSizeClass`, a SyncVar) before the
  spawn, which carries it to every peer.
- `DiveAsteroid` (on each prefab; refs: the rigidbody, the `OverboardDriftBody`): the class's mass on every peer (a
  rope's pull uses it on the puller's peer too); on the server it gives the drift body the class's damping
  (`OverboardDriftBody.SetDriftDamping`, which `ShipOverboardItemSystem` uses instead of the items' 1.2 / 0.4).
  Weightlessness is not its own: the drift body puts it under `ShipOverboardItemSystem` like an item, so it drifts off
  the platform, falls with gravity on it, and is removed past 900 m from every area.
- **Crystal rocks (2026-12-18)**: five more size classes, `Crystal T0` to `Crystal T4` (two steps
  bigger than first made, the small ones were unpleasant to break (sizes of now in "Geology rocks"): T0 2.5-3 m (was 1.1-1.5), T1 4-4.6 (was 2.5-3, then 3-3.5: it broke into
  two rocks that looked the same as itself), T2 6-7.2 (was 3-3.5, 5-7), T3 9-10.5 (was 5-7, 8-10), T4 13.5-15.5 (was 8-10,
  12-15); masses go with the size, 800 / 800 / 6500 / 20000 / 65000 kg (was
  45 / 800 / 800 / 6500 / 20000); the
  pack's own sizes are 0.58-3 m; 26 / 22 / 18 / 14 / 10 in the field; health 15 / 25 / 35 / 50 / 75), each with
  its own prefab `DiveCrystalRock_Seed`, `_T0..T5` through the spawner's `Shape Sets` (by the class's name; a class with no set
  gets a common shape). A size class can **fall apart** when it breaks (`Shard Class Name`, `Shard Count`, `Crystal
  Count`, `Crystal Length`): T4 → 2 × T3 → 2 × T2 → 2 × T1 → 2 × T0, and 6 / 5 / 4 / 3 / 2 crystals from T4 down to T0
  (T0 leaves crystals only). Health from T0 to T4: 15 / 200 / 450 / 1200 / 3000 (since 2026-12-20, was 15 / 25 / 35 / 50 / 75), so
  big rocks can be drilled from the start but pay badly until the drill is upgraded. `DiveAsteroidHealth.ServerBroken` → `DiveAsteroidBreakup` (server, next to the spawner):
  the smaller rocks start a little inside each other (`Shard Overlap` 0.3, since 2026-12-19; before, just clear of each
  other), are pushed apart (`Shard Speed` 3 m/s, was 1.5; the physics pushes what overlaps at most `Shard Push Apart
  Speed` 4 m/s) to opposite sides (`DiveAsteroidBreakupLayout`) with the rock's own speed added and weightless at
  once (ShipModule's `ILooseBodyDrift`); speed in the configuration's "Falling apart" block, with `Max
  Shard Share` 0.7: a smaller rock is never wider than that share of the one it came out of. **Crystals (since 2026-12-18,
  were loose network bodies)** are only a picture, every peer's own: `DiveCrystalBurst` (in `DiveScene` next to the
  spawner) hears the break from `DiveRockBreakModel`, throws `DiveCrystal_C3..C6` (1 m long, scaled, 0.45-1.75 m by tier)
  out in a ring and each flies into the player nearest to the rock (`DiveCrystalFlight`, the way is `DiveCrystalPath`):
  the throw dies down while the crystal **bounces** like a spring and its emission pulses with it (`DiveCrystalBeat`,
  shown by `DiveCrystalLook`), then it backs off a little and the player draws it in ever faster, with a trail, burning up to the peak. The trail rides with the player (since 2026-12-19: its points move by the player's own move every frame and it fades on the crystal's own object after the crystal is gone; before, it stayed in the world, and behind a crystal chasing a player who flew off it was a long cut-off streak).
  The crystals of a rock come one after another (`Crystal Gap Seconds` 0.13), each a little stronger. **Going in**
  (`DiveCrystalCollect`, next to the burst) shows a faint puff in the middle of the player on every peer
  (`DiveCrystalCollectPuff`, one per player), can flash the whole body with the crystal's glow (`Is Collect Flash On`,
  off; `IBodyFlash`, PlayerBodyModule's `PlayerBodyFlash`) and jolts the player's own view (the configuration's "A crystal
  going into a player" block); a light on the body and brighter, bigger particles were tried and were too much. No collider, so the rope cannot
  hook them. Numbers in the configuration's "Crystals out of a broken rock" block. **What they are worth (since 2026-12-19)**: the server pays for a broken rock at once:
  `DiveAsteroidHealth` picks the player nearest to it (`DiveCrystalCollector`) and sends the pick with the break, so every
  peer flies the crystals into the same player, and `DiveCrystalReward` (next to the spawner) adds `Crystal Count` x
  `Crystal Price` of the size class (1 / 2 / 3 / 5 / 8 from T0 to T4) to that player's pocket: `PlayerCrystals` (on
  `DummyPlayer`), the per-player synced model (`Count` crystals, `Worth`), kept over a rejoin, emptied when a run starts (`DiveOpening`). The
  pocket holds a limited number of crystals, whatever each is worth: the player's pocket upgrade (20 / 50 / 120, [UpgradeModule](../UpgradeModule/AGENTS.md),
  the field configuration's `Pocket Upgrade`). The server counts what fits at the break (`CrystalPocketRule`) and sends
  the number with it: the crystals over it are not paid to anybody but hang at the rock until someone with room comes (`DiveDroppedCrystals`, see "Death"; since 2026-12-20, before that they went out and were lost). A sale takes
  crystals out by their share of the worth. E on the receiver by the shop sells it (see the sale below). Every crystal
  that goes into the local player makes the HUD number grow (`DiveCrystalCountModel`, plain, bound in `DataInstaller`: it follows the
  arriving crystals and ends at the synced pocket; shown since 2026-12-27 as a white gem and "12 / 20" over a thin line of how full the pocket is, orange while full, and since 2026-12-29 it then beats every 1.6 s, `Full Beat Seconds` on the view), and that player alone hears the configuration's `Collect Sound`
  (`event:/Gameplay/Sfx/Gems/green_gem_earn`, 2D), always at its own pitch; it can climb with every crystal in a row (`DiveCrystalPitchClimb`), **off for now**: `Collect
  Pitch Step Semitones` 0 (1 is a semitone a crystal), up to `Max` 12, over after `Reset Seconds` 2 without a crystal. Crystals that come within `Collect Sound Gap Seconds` 0.04 share one sound (`DiveCrystalChime`, the sale too, since 2026-12-30). The HUD shows it top right: `UI/DiveCrystalCounterView` on the
  `CrystalCounter` object of `GameHudWindow.prefab` (LobbyModule) with `DiveCrystalCounterPresenter`, hidden at none,
  swelling and turning green for a moment at every crystal (`Pulse Size` 0.35, `Max Pulse Size` 0.8, `Settle Seconds`
  0.25 on the view). Checked on the host, not with two players. The rocks' look and glow: see "Geology rocks" below.
  No crack strips on these rocks. The break flash, sparks and
  feel are the common ones. Art: `Assets/Global/Packages/PLX/` (`LivingR40`, `LivingCrystal01`; the crystals, on the
  rocks and loose, use our copy of its material, `Materials/DiveCrystal`, with the pack's emission (2.4, 2.16, 2)
  (2026-12-18: (18, 30, 8) was tried and taken back as too bright); the
  models are set readable for the scaled colliders); each rock's crystals are combined into one mesh
  (`GameResources/Meshes/CrystalRock_T*_Crystals`, 27-134 objects in the pack's prefab), so rebuild it if the pack changes.
- **Idle spin (2026-12-17):** a free rock turns slowly around a random axis at a random speed of `Idle Spin Degrees Per
  Second` (4-12 since 2026-12-17, was 2-6) in the field configuration: the server picks it at the spawn and `DiveAsteroid` steers the body's spin
  back to it each physics step at `Idle Spin Recovery` (80 deg/s², was 30; above the drift's spin damping, 60 at 12 deg/s, so it runs at about
  90 % of the picked speed). A rope on the rock stops it (GrappleModule's `GrapplePull` calls `ServerHoldSpin` when it
  takes the rock, `ServerReleaseSpin` when it leaves it), and the drift's spin damping (5) calms the rock.
- **How the clients see the rocks (2026-12-22, `Sync/`):** a rock is not sent all the time. `DiveRockMotion` is a pose,
  a speed and a spin at one moment of the server's time; every peer carries it on by itself, and `DiveRockSync` sends a
  new one (reliable) only when the real rock's surface is more than `Tolerance` (0.03 m) from it. A client shows it at
  the network timeline and slides over the step between two motions (`Smooth Seconds` 0.08). A late joiner gets the
  motion with the spawn. Why: Mirror's network body on 605 rocks took over half of the editor's frame (its `OnGUI`,
  only in the editor and development builds, about 15 ms, and its `LateUpdate`, 2.4 ms in any build) and sent every
  turning rock 60 times a second. Measured on the host in the editor: main thread 24.4 -> 10.4 ms, about 380 sends a
  second for the whole field instead of up to 36 000; a field of 1 194 rocks takes 15.7 ms.
- **Far rocks are data (2026-12-22, `FarRocks/`):** an untouched rock farther from every player than the rest distance
  below has no object, body or network identity: it is a `DiveFarRock` (place, turn, size, kind, shape, vein layout) in a
  slot of `DiveFarRockModel` (bound in `DataInstaller`), the same slot on every peer.
  - `DiveFarRocks` (on the `DiveAsteroidField` scene object) is the only one that writes the model: `ServerStore` makes
    data of a rock, `ServerWake` an object of a slot, each told to everyone at once. A peer that comes asks for the list and
    gets it 100 slots a frame (23 bytes a rock).
  - `DiveFarRockSystem` wakes the rocks a player comes near to, `DiveRockRestSystem` stores the ones left behind, at most
    `Far Rock Changes Per Frame` (4) of each. A rock that was hit, held, moved or frozen, or that `DiveRockPath` keeps
    (`ServerKeepAsObject`), stays an object and only rests.
  - **Whatever acts on rocks away from the players must call `DiveFarRockWaker` first**, or it finds none in
    `DiveRockRegistry`: `ServerKeepAwake(center, radius, seconds)` (the binding bomb, the black hole, the laser's hops) or
    `ServerWakeNearest` (the drill drones).
  - The rope reaches farther (300 m) than rocks are objects, and it needs a collider: `DiveFarRockAim` on each peer asks
    for the 3 nearest far rocks along the view, 10 times a second; they stay objects for 10 s.
  - `DiveFarRockDrawer` draws them by GPU instancing, a draw per kind, shape, vein layout and LOD, with the prefabs' own
    LODs. Which rocks are in view, and their groups, `DiveFarRockSorter` finds each frame in Burst jobs on all cores
    (`DiveFarRockSortJob`, `DiveFarRockGatherJob`, since 2026-12-30); the drawer waits for them. In the editor, by the shop: 0.5 ->
    0.29 ms with 1 200 far rocks, 3.1 -> 0.57 ms with 11 000. `DiveFarRockSorterTests` compares it with looking at the rocks
    one by one. `DiveFarRockLookBuilder` reads the look off the prefab, so what changes an untouched rock's look must answer
    `UntouchedMaterialOf` (`DiveRockGlow`, `DiveAsteroidDamageTint`) too, and a rock's material needs `Enable GPU Instancing`.
    Far rocks cast no shadows. Veins lie in one of `DiveRockVeins.VARIANT_COUNT` (4) layouts for this.
  - Measured on the host in the editor with 5 011 rocks at the station: 4 481 are data, 530 objects; median frame 15.0 and
    16.5 ms in two runs (17.6 to 21 ms in earlier runs with every rock an object, so not side by side); the drawer takes
    1.25 ms, Mirror 0.3 (was 2). The start still has one frame of 2.9 s. Checked on the host: a rock aimed at 250 m
    off, the binding bomb on a far rock, a hit rock staying an object. Not checked: a second player, the drones and the
    black hole on far rocks, a build.
- **Far rocks rest (2026-12-22, `Rest/`; since the far rocks are data only those that must stay objects do):** a rock farther than `Rest Distance` (120 m; a big one than its size × 8.5 m)
  from every player, not held by a rope and slower than `Rest Speed`, stands still: its body sleeps in the physics and
  its scripts are off (`DiveRockRest`, on each prefab). It stays an ordinary loose body, so a push wakes it in the
  physics; `DiveRockRestSystem` (server, bound in `DiveModuleInstaller`) looks at every rock once in 0.25 s and wakes its
  scripts then or when a player comes near. Keep the distance over what a player's things reach (a bomb 100 m).
  The glow, the veins' light and the shine sound of any rock run only while there is something to change. Whatever is
  added to a rock should not have an `Update` that runs on an untouched one. Measured on the host in the editor, 1 194
  rocks, 919 of them at rest: main thread 15.7 -> 9.2 ms.
- **Bodies sleep from 60 m (2026-12-30):** `Sleep Distance` (60 m, a big one its size × 4) is apart from `Rest Distance` now
  (120 m, × 8.5: past it an untouched rock is data). In between a rock or prop keeps its object and collider, so it can be
  hooked and hit, but its body, spin and sync sleep. `DiveRockRest.ServerKeepAwake` wakes it at once; the rope calls it as it
  takes hold (`GrapplePull`).
- **"A lot of rocks"** (debug window, host, since 2026-12-30; `DiveManyRocksDebugSystem`, `DiveExtraRocks`): 10 000 more rocks
  (`Extra Rocks`) of the field's own kinds, evenly through its ball, for everyone; off takes them out. Each has a size of its
  own (`DiveExtraRocksModel`), by which it is known as data and as an object and left out of a saved run; the pieces of a
  broken one are not. Measured on the host in the editor, by the shop, High: main thread 11.5 -> 16.3 ms, GPU 5.5 -> 6.6,
  batches 1 462 -> 1 684, triangles 1.25 -> 3.6 M, objects 437 -> 595; Potato with them 13.4 ms, GPU 4.0. Putting them in
  takes one 140 ms frame. Not checked: a second player, the middle of the field.
- **Far models of what stands in many pieces (2026-12-30):** the islands (52 pieces), the shop's van (129) and the two fridges
  have a `LODGroup` whose last LOD, past 50 to 65 m, is the same model in one baked mesh (`FarModel` child, `Meshes/Far`), with no shadows.
  Merging its points to save triangles was tried and smeared the textures. Both together, switched back and forth on the host in the
  editor: main thread 12.8 -> 11.7 ms, the slowest tenth of the frames 14.5 -> 13.0, batches 1 625 -> 1 505, 270 of 440 bodies
  asleep. Not checked: a second player, a build. The menu Tools/Dive/Bake
  far models (`DiveFarModelBaker`) makes them anew: run it after changing one of these models. It saves `DiveScene` and the
  prefabs. Without a LOD on purpose: the signs, the cone, the rails and the trestle (82 to 428 triangles), the air bubbles.
- **Untouched rocks share materials (2026-12-22):** a colour many rocks wear (the anchor's grey, the crystals' and veins'
  resting glow) is a shared copy of the material from `DiveRockMaterials`, not a property block, which would keep the
  rock out of the SRP batcher; only a rock that glows or is damaged gets a block. The cracks and light shafts still use
  blocks. The GPU Resident Drawer was tried with it and is off: with 1 194 rocks, on the host in the editor, switched
  back and forth in one run, it made fewer draw calls (2 173 -> 1 306) but the frame was slower (median 18.9 -> 20.7 to
  21.9 ms). Not measured in a build; it also needs `BatchRendererGroup Variants` = Keep All there.
- **Simple models far away (2026-12-22; the numbers of T0 to T4 are the old models', see "Geology rocks"):** each rock prefab has a `LODGroup` on its root. `Far` (36 triangles on A/B/C, 292 to
  1 224 on T0 to T4, was 2 062 to 11 276 with the crystals) and, on T0 to T4, `Farthest` (98 to 220) are one renderer
  each in the rock's own material: the crystals are spikes in the rock's mesh, their UVs on a lit spot of the emission
  map. Past 300 m only the light shafts of T1 to T4 are left (the fog hides the rock), A/B/C and T0 go at 300 / 350 m.
  At a vertical field of view of 110 degrees `Far` starts at 55 m (A/B/C), 60, 70, 80, 100 and 130 m (T0 to T4) and
  `Farthest` at 110, 120, 135, 160 and 190 m, for a rock of its class's usual size (`lodBias` 2); a narrower view moves
  them out. At first they started at 20 to 60 m and 45 to 120 m: the change was seen right in front of the player. They cast shadows: without them a rock in another's shadow lit up. Whatever changes a rock's look must reach them
  too (`_farRenderers` of `DiveAsteroidDamageTint`, the crystal rocks: `DiveGeologyRockSkin`). The meshes
  (`GameResources/Meshes/*_Far`, `*_Farthest`) were made in Blender from the rock's mesh; a new rock model needs its own.
  Measured on the host in the editor with 5 011 rocks, switched back and forth in one run, at the first distances and
  without the far models' shadows: triangles 7.1 -> 0.95 million, batches 5 830 -> 2 700, GPU 10.2 -> 5.9 ms, median frame 37 -> 28 to 31 ms
  (the open Scene tab is in it). The shadows bring it to 1.06 million and 3 370 batches; their time was not measured
  cleanly. At the distances of now it is 1.5 million triangles and 3 460 batches. Not measured in a build.
- **What 5 000 rocks cost as objects (2026-12-22, before the far ones became data; host in the editor, a frame of 16.7 ms):** the game takes 12.6 ms of it:
  drawing 3.2, physics about 3, Mirror 2.3 (it walks every networked object of a connection each frame), scripts about 3.
  With the rocks' objects off the frame was about half as long, with only their drawing off it hardly changed: the cost
  is that each rock is a networked object with a body, not its picture.
- **"Rocks have physics" in the debug window** (section Flight, host, since 2026-12-22; `DiveRockPhysicsDebugSystem`): off,
  every rock there is stands frozen where it is, does not turn, cannot be pushed, and its scripts are off
  (`DiveRockRest.ServerSetFrozen`); rocks that come later, far ones that become objects too, move until it is used again. Measured with 5 000 rocks, switched back and forth
  in one run on the host in the editor: median frame 21.0 -> 15.3 ms.
- **Health (2026-12-13):** `DiveAsteroidHealth` (on each prefab) is a weapon target (`IWeaponTarget`, id range
  `0xD1A0…` + netId): the hammer, the drill and every gun damage it on the server; health = the size class's `Health`
  (since 2026-12-17: Small 15, Medium 30, Large 45, so 1.5, 3 and 4.5 s of drilling at the basic drill's 10 a second, a third of that at its top upgrade; it reads
  the class from its `DiveAsteroid`), or, for a class with none, `Health Per Meter` (30) × size
  (`DiveAsteroidHealthRule`; was the only rule: a 0.9 m rock took 3 hammer blows of 10 and a 6 m one 18); at no health the server
  destroys it. Just before, the rock **bursts** on every peer with the field rocks' break effect (FlightFieldModule's `IFieldRockBreakEffectPool`: chunks in the rock's own material, without its dust since 2026-12-18 (`withDust: false`; flight rocks and meteors keep it), sized by the rock's bounds, at the scene root): the host plays it at once (it shares the object with its server, so a call would arrive after the removal), the others through `RpcBreak`, sent before the removal message. Checked on the host: one burst per broken rock. The health is
  a SyncVar; every peer darkens the rock by the damage (`DiveAsteroidDamageTint` on the `Rock` child: the material's
  base colour × white → `Broken Tint`, through a property block; `Broken Tint` is white since 2026-12-17, was 0.3 grey:
  a damaged rock no longer darkens, the cracks show the damage). `DiveAsteroidHitbox` on the `Rock`
  collider gives a ray the target id. The rocks are on layer Default, which the hammer and the pistol strike.
- **Cracks** (2026-12-14): every hit of a weapon opens a crack where it lands, or deepens the crack whose start is
  nearer than `Crack Merge Share` (0.3) of the rock's size; at most `Max Cracks` (6), past that a hit deepens the
  nearest one. The server keeps them in `DiveAsteroidHealth`'s synced list (`DiveAsteroidCrack`: the start in the
  rock's own space and the damage that went into it), so every peer, a late one too, draws the same cracks.
  `DiveAsteroidCracks` (on the `Rock/Cracks` child, material `GameResources/Materials/AsteroidCrack`, near-black
  unlit, no shadows) lays each crack out once, when it first shows, from a seed of the rock's net id and the crack's
  index (`DiveAsteroidCrackPattern`: 2-3 zigzag arms, some with a side branch, each point put back on the rock's
  collider by a ray toward its middle) and draws them as one mesh of thin strips lifted 1 cm off the surface
  (`DiveAsteroidCrackMesh`), each up to its growth (`DiveAsteroidCrackRule.Growth`: a quarter from the first hit,
  full once 80 % of the rock's health went into it), narrowing toward the tip. Numbers are in the field
  configuration's Cracks block (arm 1.2 and step 0.06 of the size, width 0.03 m per metre of size; since 2026-12-17
  the arms wrap over the whole rock and keep growing until it nearly breaks, were arm 0.45 and full at 35 %). Checked on the
  host by rendering a hit rock; not checked by eye in play nor with two players.
- **Glow from inside** (2026-12-17): past `Glow Start Damage` (15 %) a rock glows as it nears breaking
  (`DiveAsteroidGlow` on the root, driven from `DiveAsteroidHealth` with the synced health, so every peer shows it):
  the cracks turn from dark to `Crack Glow Color` (HDR) through a property block (green since 2026-12-17, was orange:
  cracks (0.5, 4, 0.9), shaft material (0.4, 2, 0.7), `Inner Light Color` (0.35, 1, 0.5)); light shafts come out of them
  (`Rock/Cracks/Shafts`, mesh by `DiveAsteroidShaftMesh` built with the cracks: a four-sided box every `Shaft Spacing
  Share` along a grown line, from `Shaft Sink Share` under the surface out along its normal, `Shaft Length Share` long
  at full growth, widening toward its tip; shader `GameResources/Shaders/AsteroidLightShaft`, material
  `AsteroidLightShaft`: added, no depth write, bright at the crack, fading to its tip, its side edges and faces seen
  edge-on, so the boxes read as a soft volume of light; brightness `Shaft Intensity` (0.55, was 1.5) times the glow;
  a shaft flies out of the rock over `Shaft Fly Seconds` (0.35, easing out) instead of popping up: every vertex
  carries its box's base and when its length last changed, the shader grows the box from its base, and the builder
  keeps each shaft's key (crack, line, place) so only a new or longer one flies out again); a point light
  inside (`InnerLight`, off until the rock glows, `Inner Light Intensity` 6, range 3 m per metre of size; 0 keeps it
  off). Past `Glow Flicker Damage` (75 %) it all flickers. Numbers in the configuration's "Glow from inside" block.
  Checked on the host by rendering a hit Large rock at about 85 %; not checked by eye in play nor with two players.
- **Break feel** (2026-12-17): a rock that bursts reports itself on every peer through `DiveRockBreakModel` (local,
  bound in `DataInstaller`; the middle of its rock and its widest size). The player feels it through GrappleModule's
  `GrappleRockBreakReaction`; its numbers are the configuration's "Break feel" block (reach 3 m per metre of size,
  reference size 2 m, recoil 4 m/s, view kick 2.5° over 0.35 s, hit stop 0.3 s, was 0.07 s), and since 2026-12-17 a
  screen shake `Break Shake` (`CameraShake_RockBreak`: 3°, 0.03 m, 14 swings a second over 0.4 s) at the burst's
  strength. No debris pieces by choice.
- **Knocked away** (2026-12-28, `DiveAsteroid.ServerPush`): something fast throws a rock or a prop off; from then on it slows down by `Pushed Drift Damping` 1.2, also a
  grey anchor rock (5 on its own, it stopped after a few metres). A client that pushed it sees it at once (`DiveRockSync.ShowPushed`).
- **Break warm-up** (2026-12-28, `DiveRockBreakWarmUp`): the flash and the sparks are made at the start of the game, not at the first broken rock.
- **Break flash** (2026-12-17): `DiveAsteroidHealth.Burst` plays the configuration's `Break Flash` (VfxModule's
  `GameResources/Effects/RockBreakFlashVfx`, prefab `RockBreakFlash`: the explosion pack's small 360 v2 with only its
  `FlashCenter` and two flares on, moved down to the root (the pack's sits 3 m up) and tinted green
(0.4, 1, 0.55), plus `FlashLight`: a one-particle emitter whose Lights module lights a green point light (template
`FlashLightTemplate`, intensity 25 (was 8) rising in 0.06 s and fading over 0.7 s, range 20 m (was 12))) at the rock's middle on every peer, scaled by `Break Flash Scale Per Meter` 0.3 (was 0.2) per
  metre of the rock's size.
- **Shine sound** (2026-12-19): while a rock glows (past `Glow Start Damage`) `DiveAsteroidHealth` plays the
  configuration's `Shine Sound` (`event:/Gameplay/Sfx/Rock/rock_shine`, looped, 3D up to 70 m) at the rock on every peer
  until it breaks (`DiveRockShineSound`), as loud as the rock is bright (`DiveAsteroidHealthRule.Glow`, the light's own
  curve, reached over `Shaft Fly Seconds`) and quieter the smaller the rock (`DiveRockGlowSize.LoudestShine`: full from
  `Shine Full Volume Size` 13.5 m, the T4 rocks, down toward `Shine Least Volume` 0.25).
- **Break sound** (2026-12-19): `Burst` plays the configuration's `Break Sound` (`event:/Gameplay/Sfx/Rock/rock_break`)
  once at the rock's middle on every peer. It is a 3D event, heard up to 20 m (its spatializer in FMOD Studio).
- **Break sparks** (2026-12-17): with the flash, `Burst` plays `Break Sparks` once at the rock's middle on every peer,
  scaled by `Break Sparks Scale Per Meter` 1.6 (was 1) per metre of the rock's size (`GameResources/Effects/RockBreakSparksVfx`, prefab `RockBreakSparks`: a copy of
  WeaponModule's `PistolImpact`, the drill's hit, with only its streaks `StretchedParticlesImpact` (9, speed 1-2, life
  0.1-0.25 s, size 0.03-0.06) and dots `ParticlesFloating01` (3-5, speed 0.4-0.8, size 0.015-0.075) on, green (0.4, 1,
  0.55), flying out of a 0.25 sphere in local space scaled with the hierarchy, authored for a 1 m rock, so at scale 1
  they end just past its surface).
- Prefabs `GameResources/Prefabs/DiveAsteroid_A/B/C` (PolyOne `SM_Rocks_02/09/05`, normalised to 1 m, convex mesh
  collider): `NetworkIdentity`, `Rigidbody` (gravity on), `OverboardDriftBody`, `DiveRockSync` (since 2026-12-22, was
  `NetworkRigidbodyUnreliable`), `DiveAsteroid`, `ZenAutoInjecter`. Registered in the network manager's
  spawn prefabs (`GlobalScene`).
- **1 194 rocks (2026-12-22, was 605; 11 of them are the path):** counts now Small 90, Medium 90, T0 60, T1 70, T2 110, T3 95,
  T4 55, T5 25, Seed 330, Anchor 258 (was 40 / 40 / 60 / 50 / 55 / 45 / 24 / 10 / 160 / 110): the belt at the platform stays,
  the far ones are about twice as dense. The crystals of a belt grew with it; the prices did not change.
- `DiveAsteroidFieldConfiguration` (Addressables `DiveAsteroidFieldConfiguration_Default`): seed 171 (since 2026-12-18, was 1: as many rocks above as below), ball 20–140 m (since 2026-12-20, was 180) from the platform's
  centre (since 2026-12-18, was a ring 15–80 m, height ±15 m; the inner radius counts to a rock's edge and keeps the
  rocks out of the platform's gravity, 8 m over its floor; keep the outer one under the overboard limits, 900 m since 2026-12-19, was 220, past which rocks are removed and players put back); distance
  shares T0 0–0.2, T1 0.07–0.4, T2 0.25–0.55, T3 0.5–0.75, T4 0.8–1 (counts 60 / 50 / 45 / 24 / 8; since 2026-12-20, was
  0–0.35, 0.1–0.5, 0.28–0.7, 0.52–0.85, 0.82–1 with 30 / 20 / 20 / 10 / 10),
  Small 0–1 (40, was 20, scattered), Medium 0.05–0.95 (40, was 20, in the chains), both there to hook on.
  **Belts for a crew of four:** each belt pays for the upgrades the next one needs. All the crystals within a distance
  against what four players pay for every upgrade up to a level: 45 m 286 / 260 (level 1), 75 m 1733 / 1420 (level 2),
  110 m 4107 / 3620 (level 3), the whole field 6004 / 4660 (the whole shop). Keep it so when a price, a rope or a count changes; gap 5 m (since 2026-12-21, was 1: rocks grew together into heaps of up to 31); size classes (the player's body weighs 305 kg; since 2026-12-18 the plain rocks only fill the picture next to 90 crystal rocks: Small 35, Medium 20, Large 0, were 70 / 40 / 12): Small 35 × 1.5–2.5 m, 240 kg (was 0.8–1.5 m, 45 kg); Medium
  20 × 2.5–3.5 m, 800 kg; Large 0 × 5–7 m, 6500 kg (health 15 / 30 / 45) (since 2026-12-15, was 14 / 8 / 3) (about what density 30 gave a mid-sized rock); all with drift
  damping 1.2 / 5 (linear the items' value; angular 5 since 2026-12-17, was the items' 0.4).

## Many rocks breaking at once (since 2026-12-30, `Scripts/Pooling`)
The laser, bombs, the black hole and above all the ramming space ship break dozens of rocks within a second; one T5 is 63 breaks and
about 580 crystals. The look is the same as before, only the cost went:
- **Rocks are pooled** (`DiveRockPool`, every peer its own). Make a rock only by `DiveAsteroidSpawner.ServerSpawn` and take one away only by
  `DiveAsteroidSpawner.ServerRemove` / `DiveRockPool.ServerRemove`, never `NetworkServer.Destroy`. On a client `DiveRockClientSpawns` gives Mirror
  the pool's spawn and unspawn handlers. The pieces of `Prepared Rock Falls` 2 of the biggest rocks are made ahead (`DiveRockStockRule`). Props
  with a dangling door (`DivePropDoor`) are not pooled.
- **A rock out of the pool is a new rock:** a component on a rock prefab that remembers something implements `IDiveRockPart.ResetToNew`;
  `DiveRockPoolTests` fails for one that neither does nor is listed there as needing none.
- **Whoever holds a rock longer than a frame** keeps a `DiveRockTicket` (rock + net id) and asks `IsThere`: a gone rock is not null, it is
  switched off and later is another one. It waits `Rock Reuse Seconds` 1 before that, so per-frame holders need only see that it is off.
- **`Physics.IgnoreCollision` outlives switching a collider off:** whoever ignores a rock's colliders puts them back when the rock is gone
  (`DiveRockGroup.Forget`, `PlanePassedRocks`). Otherwise the plane flew through reused rocks.
- **Waiting rocks have `HideFlags.NotEditable`** and lose their scene id when taken: else the map change (`ConnectionSceneObjectIds`,
  Mirror's `SpawnObjects`) takes them for objects of the scene and spawns them.
- **At most `Most Breaks Per Frame` 2** (`DiveRockBreakQueue`): the others wait for the next frames, already dead (`IsAlive` false).
- **Flying crystals** are pooled (`DiveCrystalFlightPool`, `Prepared Crystals` 400) and drawn with the hanging ones by `DiveCrystalDrawer` in
  batches by prefab and 16 steps of glow; `DiveDroppedCrystalsView` draws them all at the end of the frame.
- **The collect sound was the biggest cause of the jerks:** up to 398 of them at once took the whole FMOD mixer and the main thread waited for it.

Measured in the editor on the host, pocket 9000 (2 T5 by simulated laser hits, 6 T5 rammed): frames over 33 ms 155 -> 12 (laser) and
162 -> 1 (ram), the ten worst on average 65-89 -> 33-36 ms and 37-47 -> 23-29 ms. Not checked: a second player, a build.

## Death (2026-12-19, `Scripts/Death`)
All on the scene object `DiveDeath` (with its own `NetworkIdentity`):
- `DiveRespawnPlace` gives PlayerLifeModule the respawn place, `DiveShopPlaces` in front of the trader: a dead player is back
  there after `Respawn Delay` 3 s, with full health and air (one who dies on the first flight, before ever getting to the
  shop, is back on the start platform with the first flight's air again, since 2026-12-20), and a dead crew does not go to the lobby.
- `DiveDroppedCrystals` (server, a `SyncList` of `DiveCrystalDrop`): the pocket of the dead falls out where they died, what of
  a broken rock did not fit in the pocket stays at the rock (`DiveCrystalReward`), and both hang there for the rest of the
  run: crystals are never lost. Any living player within 12 m (of the rock's edge; 6 until 2026-12-29: with nothing to hook nearby they were out of reach) takes as many as fit, each worth its share
  (`CrystalPocketRule.WorthOf`); the rest stays. `DiveDroppedCrystalsView` shows them on every peer, late ones included. Since 2026-12-30 a
  hanging crystal is data, not an object (`DiveHangingCrystal`, a drop's in `DiveHangingDrop`), drawn in batches by
  `DiveCrystalDrawer` (the flying ones are drawn in the same batches, see "Many rocks breaking at once"); it becomes a `DiveCrystalFlight` only when its turn to fly to its taker comes. A crystal 1 m long
  is seen from 150 m (`Sight Meters Per Meter`; was any distance) and shrinks over the last fifth (`DiveCrystalSightRule`). Why: a crew
  with full pockets left 2 800 of them in a run, each turning and drawn by itself. Host in the editor, main thread, 2 820
  crystals: 49 ms as objects; now 13 ms spread over 80 to 400 m, 15 ms all in sight at 40 to 100 m, 13 ms with none.
  Carried items fall out by the inventory's own drop and hang as any loose item.
- `DiveFirstFlight`: who is on the way from the start to the shop (`DiveFirstFlightModel`, server), ended within 40 m of the
  shop; OxygenModule gives them a bigger supply. Not begun with `Starts At Shop`.
Crystals of a broken rock go to the nearest **living** player. Checked on the host: suffocated 90 m off with 12 crystals and
a drill, back at the shop, returned and took all 12. **Not checked with two players.**

## Selling the crystals (2026-12-19, `Scripts/Sale`)
Since 2026-12-29 nothing is sold by coming near (was: within 8 m of the shop): the player presses E on the `CrystalReceiver`, a machine with a
funnel right of the van (`DivePlatform/CrystalReceiver`; model in `ShopModule/GameResources/CrystalReceiver`, a first one). ShopModule's
`CrystalTrader` (on `ShopKiosk`) moves the worth to the crew wallet as each crystal leaves and tells every peer to show it, and one press sells the whole pocket,
wherever the seller then looks or goes (a hold until later that day: it broke off whenever the aim slipped, half of the pocket stayed); a death stops it. The receiver flies in with the van (a rider of `DiveShopCraft`). The collector drones sell as before. `CrystalSaleSplit`: at most `Max Crystals` 14 flights a pocket, one every 0.1 s, each of whole crystals (a sale that a death stops keeps a true count), each worth more when the pocket is
rich. `CrystalSaleFlights` is the look: a crystal pops out of the player, flies into the receiver's `Mouth` (the `DiveCrystalFlight`
of the broken rocks, its target is any point now), bursts there with the rocks' sparks, the seller hears the climbing
collect sound, and `CrystalShopPulse` makes the receiver swell low and spring back
(`CrystalPulseSpring`), the last crystal the hardest. All numbers are in `CrystalSaleConfiguration_Default`; tests:
`CrystalSaleTests`. Checked on the host, not with two players.

## Blueprints (2026-12-27)
`DiveProgress.Blueprints`: how many the crew has found in the run (synced, 0 at its start). `ServerAddBlueprint(from)` adds
one, writes `blueprint_found` to the run log and flies the light to the shop; `DiveStockNoticePresenter` names what it opened
(not to a player who joins later). Given by DioramaModule's console, read by the shop's stock.

## The layout of the run's start (2026-12-19, being built)
The planet is the centre of `DiveScene` (the origin): `DivePlatform` with the shop and the asteroid field (up to 180 m)
are inside it, hidden until it blows up. The players start on `DiveStartPlatform` (a 0.65 copy of the island, no network
identity) at (0, -333, -1565), looking at the planet; `SpawnPoint` is there.
- **Starting at the shop (2026-12-19, for testing)**: with `Starts At Shop` on in `DiveStartConfiguration_Default` (the host's
  copy decides) the crew starts on `DiveShopPlaces` in front of the trader with no opening shot, the planet already blown
  up and the path's rocks flying in. `Starts At Cartridge Island` (since 2026-12-29) does the same on the cartridge's island
  (`DiveCartridgeIslandPlaces`), the first cartridge already there. Turn both off for a build given to players.
- **Joining a running dive** (since 2026-12-28): the dive takes players at any moment. `DiveJoinPlace` (on `DiveDeath`) is the
  map's `IMapJoinPlace` in `MapJoinModel`: a newcomer appears at the trader's (`DiveShopPlaces`); while nobody has got to the
  shop yet (`DiveFirstFlightModel.IsCrewOnWay`) they start the first flight like the crew did, with its bigger air supply.
  One who comes back gets their record: upgrades, crystals and the drill (ShopModule's `RejoinToolSystem`).
- **The opening shot** (`Scripts/Opening`): when every peer has loaded the scene (`ConnectionNetworkEvents.MapReady` on the
  server) `DiveOpening` (on `DiveAsteroidField`, which has the network object) lines the crew up on `DiveOpeningPlaces`
  (4 places on the start platform, facing the planet) and syncs the opening's start in network time. Every peer runs it by
  that clock: the black screen goes (1.5 s hold, 1.5 s fade), the first nuke at `Blast Seconds` 4.5, the planet gone at
  about 9 s, at 14 s (`Watch Seconds` 5 after it is gone) the camera glides for 3 s to the player's own view and the
  controls come back, about 17 s in all. The blast's seed is the start time, so it is the same on every peer.
  `DiveOpeningShot` puts the one take into CameraModule's `CinematicCameraModel` (`DiveOpeningShotShape`, pure: 26 m
  behind the crew creeping in to 18 m, 0.9 m over their feet, 10 degrees up, 40 degrees wide), blocks the controls,
  turns the player to the planet and lifts their head (`CharacterMovableBase.SetOwnerLook`, since 2026-12-28 the pitch too: blocked controls freeze both) and hides the HUD. A player who comes after the blast began gets no shot: the planet is gone and the remains stand in place
  (`ShowBlownUp`). No skip yet; other players' name plates stay. Checked on the host from the lobby's start, not with two
  players.
- **The field is out of sight during the shot** (2026-12-28, `Opening/DiveFieldReveal` on `DiveAsteroidField`): the blast passed the
  field's rocks and they stood still. `DiveFarRockDrawer` draws none until the shot is over, then they grow in over `Grow Seconds`
  (3 s). With no shot (start at the shop, a late player) they are there at once. A look only, each peer by itself. The path's rocks
  fly out of the blast and stay in the shot, and so do the air islands. Checked on the host by frames of the shot.
- **The shop flies in** (2026-12-20, `Scripts/ShopArrival`): until the crew has gathered on `DivePlatform` (DiveTutorialModule's
  `DiveGathering` starts it) there is no shop. Then the cutscene `DiveShopArrival` (on `DivePlatform`, a CutsceneModule
  `NetworkCutscene`): the crew is put in a row on `DiveShopPlaces`, the trader's van flies in on one curve right onto its
  place (`DiveShopFlight`, pure, from the numbers of `DiveShopFlightShape`), and the camera glides back to the player; about 13 s.
  It looks heavy because nothing of the landing is drawn by hand: the body hangs on soft springs (`DiveShopSway`), its
  own braking throws the nose down (about 3.6 degrees), the end of the fall presses it into its cushion (about 0.2 m),
  turns lean it, and it sways calm within 3 s of standing. Its way is clear: the curve is chosen to pass the planet's
  remains, and `DiveAsteroidField` puts no rock nearer to it than `_wayRadius` (change the curve: check the remains again;
  a rock the players pull into it is not handled). All numbers are on the component. `DiveShopCraft`
  (on `ShopKiosk`) hides the van, the seller and the counter, flies them, and opens the shop (colliders, `CrystalTrader`)
  when it stands. The place is where the scene has the van. The smoke behind it is `GameResources/ShopArrival/ShopVanTrail`, the smoke of
  the debris in `ExplosionBurstFiery` (`SmokeOutside02`), in world space, by the metre flown. A run that starts at the
  shop has it there at once. `DiveShopSound` (on `ShopKiosk`): the engines (`seller_spaceship_movement`, loop, from the van,
  quiet while it settles) and one honk (`seller_spaceship_horn`) `_hornSeconds` after the start; both are heard within 85 m.
- **The path of rocks** (`DiveRockPath`, next to `DiveAsteroidField`, which has it pick the places with the field:
  `DiveRockPathLayout`, pure): 11 crystal rocks from the spawn point to `End Distance` 205 m from the centre, 100-140 m apart
  along the straight line since 2026-12-19 (was 50-70, 23 rocks; 106-146 m really: the path winds 45 m to the sides and 20 m up and down). T3 (20 t), every fifth a
  T4 as a landmark: lighter rocks would be pulled out of the path by the ropes. The rope hooks at any distance on the first flight, so the
  scene's fog sets the step: a rock is lost past about 200 m. They are the field's ordinary rocks: they can be broken.
  Never put into the planet's remains. **They fly out of the blast:** none is there until the planet blows up, then
  `DivePlanetBlastStage` has the server spawn them, one a physics step, 230 m from the centre (outside the field, inside
  the planet) and fly each to its place over 9-13 s, ever slower and tumbling (`DiveRockFlight`; kinematic on the way, then
  loose). A rope hooks one on the way too. Networked, so a late joiner sees them. Bringing the planet back removes them
  (not the pieces of broken ones). Only a blast started on the host makes the path. Checked on the host: all rocks in place;
  with the 23 rocks the whole way on the rope took 65 s; not with two players.
- **What is left of the planet** (`DivePlanetRemains`, prefab `GameResources/Planet/DivePlanetRemains`, at the origin, scale 1):
  18 of the 22 huge still rocks of `Assets/Global/Packages/PLX/BlueDriftMacro01` with mesh colliders of ours, some over 2 km
  away (`Understrike` and `Lower rim` are off, behind the players' start; so are `West crescent` and `Eastern strata`, too big beside the centre). Hidden until the planet blows up, then each flies out of it to its place over 14 s. It starts
  wholly inside `Start Radius` (430 m, a little under the planet's 450), a too big one smaller than it is, so nothing shows up beside
  the planet; ever slower (`DivePlanetRemainsPath`, the same on every peer), and only then is solid: a
  rope hooks it as a fixed point, and players land and walk on it like on a rock (GrappleModule, since 2026-12-26; the meshes must stay readable). Their shader has its own light and haze, not the scene's fog, so they are seen from the start.
  The server lays the asteroid field out around them (`RunAtRest` + `IsClear`, `DiveSolidProbe`). Not synced
  themselves: every peer flies them apart with the blast, a late one shows them at rest at once (`DiveOpening`).
- Each platform has its own `OverboardArea` and `ReturnPoint`. `AreaMaxDistanceMeters` is 900 (was 220), or the middle of the
  way (800 m from both) would put players back.
- **The rocks, their crystals and the van break into dots in front of the camera** (2026-12-21, CameraModule's view fade):
  the rocks through `Materials/DiveRock` (our copy of the pack's rock material), the van through `Shaders/ShopVan` and
  `Materials/ShopVan{Hull,Graphics,Twilight}`, set on the van's renderers in `DiveScene` over the pack's materials. A new
  van part or rock needs these materials, not the pack's.
- The shop kiosk's body is the van `GemDealer` (`Assets/Global/Packages/PLX/GemDealer`), its counter toward the start, at scale 1.6: it is
  modelled for a 1.8 m person and our hero is about 3 m tall (the seller is 1.6 too, the island 1.3);
  `ShopKiosk` keeps its network object, interaction box and delivery pad. Its `Outline` is on a thin box hidden in the
  van's counter: QuickOutline writes into UV3, which the van's shader reads.
- **Small parts of the station cast no shadows (2026-12-22):** the 92 parts of the van and the radio tower under 1.5 m, set on
  their renderers in `DiveScene`; a new small part should be set the same. Shadow casters in a view of the shop 923 -> 745;
  the frame time did not change measurably on a strong PC (10.97 against 10.95 ms).
  What the station costs, in the editor, camera only: 11.7 ms and about 1 800 batches there, 9.0 ms and about 200 at 150 m
  looking out. All shadows are about a third of that difference; the air bubble is about 0.15 ms of GPU time. The rocks'
  shadows stay: without them a rock in another's shadow lights up.

## Geology rocks: the crystal rocks' models, cracks and veins (2026-12-24)
Every crystal class has a model of its own instead of one scaled up: Seed, T0, ... T5 wear the pack's T1 ... T7
(`Assets/Global/Packages/PLX/Geology01`, prefabs `DiveCrystalRock_Seed`, `_T0` ... `_T5`). The pack is made for a 1.7 m hero and
ours stands about 3 m tall (its model is scaled 1.76), so the sizes are the pack's times 1.76: Seed 1.65-1.87 m (was
1.6-2.2), T0 2.8-3.15 (2.5-3), T1 4.75-5.3 (4-4.6), T2 8-9 (6-7.2), T3 13.6-15.2 (9-10.5), T4 23-25.6 (13.5-15.5), T5 39-43 (20-23).
- **Shaders** (`GameResources/Shaders/Geology*`): `GeologyRock` runs the pack's own surface code (`Surface.cginc`,
  `Impact.cginc`, not edited; the pack was for the built-in pipeline) in the scene's light; `GeologyGem` the crystals; `GeologyFar` the
  simple model. `GeologyLighting`, `GeologyVeins` and `GeologyDepthPasses.hlsl` are shared. A material per tier
  (`Materials/Geology/GeologyStone_T*`: the tier's index map and frames). The index maps must stay uncompressed, without mips, point filtered.
- **Damage:** the stone's own cracks open with the health lost, more where it was hit (`Max Cracks` 6, was 8: the shader's
  room), with green light in them; near the break they, the crystals and the inner light burn brighter and flicker
  (`DiveGeologyRockGlow`; `Vein Emission`, `Crystal Emission`: y over x is how much).
- **Light shafts** (`Shafts` on each prefab, off until the rock glows): they rise out of the cracks, those that open first before
  the others. `DiveCrystalRockShaftBaker` (menu **Tools/Dive/Bake crystal rock shafts**) finds the cracks on the stone the way
  `CrackDepthAt` of `GeologyRock` does and bakes `Meshes/Geology/Geology_*_Shafts` (32 to 283 shafts); run it after a change of a model or of
  the crack map. Length, width and how much smaller they are against a bigger rock: material `CrystalLightShaft` (`Size Falloff` there is
  the configuration's `Glow Size Falloff`, by hand).
- **Cracks open in jumps** (2026-12-24, off by default while it is compared with the smooth way: checkbox "Cracks open in jumps" in the debug window's Flight
  section, for this peer only; a rock takes it at its next hit): `DiveCrackSteps` (`Cracks Jump` in the field's configuration is
  what the game starts with) holds the cracks still while the damage builds up and then lets them jump, with a flash of the light in them and
  its shafts (`DiveGeologyRockSkin.Flash`). The plain rocks' cracks (`DiveAsteroidCracks`, `DiveAsteroidGlow.Flash`) do the same. The cracks
  all over a rock and around its hits take the same jumps, so drilled in one place they jump together (6 on a 3 m rock, about 19 on
  a T5); each vein has its own (5, about 16). They are uneven and faster toward the break (`DiveCrackStepRule`, seeded by the rock's size, so
  every peer sees the same; nothing is sent). The glow by damage stays smooth. Tests: `DiveCrackStepRuleTests`.
- The cracks' relief is taken from the crack map (`CrackSlope`), not from neighbouring screen pixels as the pack does: that gave
  them ragged edges two pixels wide.
- **Veins:** a vein is one of the pack's hits the rock came with (`VeinDepth` in `GeologyRock`): the rock's own cracks open around the
  point and run out from it, hot orange inside; it opens wider and burns brighter as it is drilled, an open one is dark. Light shafts
  rise out of it all the time, on the far rocks too, so the crew sees from afar where to drill: 2 m on a T1 to about 10 m on a T5,
  up to 1.6 times longer when about to open. Look: `Vein Color` and `Vein Halo` in the GeologyStone and GeologyFar materials; `Vein Color`,
  `Vein Length`, `Vein Size Falloff`, `Vein Fan` in `CrystalLightShaft`. `GeologyFar` has no such cracks and lays the crack map around the
  point (`Vein Frequency`). `Vein Reach` is the hit reach by hand. Where veins can lie is baked into the prefab (`_stoneSpots`, 36 to 51 on
  a rock): bare stone, moved by a one-time script (2026-12-24, not kept) to where most cracks meet.
- `DiveGeologyRockSkin` is the only one that writes these materials: an untouched rock wears a copy shared by all with the same vein
  layout (`DiveRockMaterials.WithVeins`), so do the far rocks; a hit one has a property block.
- **LODs:** the full stone with full crystals, the full stone with crystals of 30 % of the triangles, then `Far` (140 to 2 970
  triangles, colours in the vertices), gone at 320 m (Seed, T0) / 380 m (T1, T2),
  550 m (T3), 750 m (T4) and 1 000 m (T5; at first all at 380 m, the big ones popped up in sight). It does not vanish at once: it dissolves in dots
  before (`GeologyFarView.hlsl`; `Far Rock Vanish Start` in the field's configuration, `Least Height` of `GeologyFar_*`, which must be the
  last LOD's height), and the fog covers at most `Far Rock Most Fog` of a crystal rock, so it keeps its shape. The `LODGroup`'s size
  must be 1, as the far rock drawer counts (it was 2.5: a rock changed its model when it turned into an object). Both: `DiveCrystalRockLodTests`. The collider is a hull of at most 220 triangles. Meshes in
  `Meshes/Geology`: the first two from the pack's data, the simple ones, the hulls and the vein spots made in Blender from them;
  a new model needs its own.
- `Rest Distance Per Meter` 15 -> 8.5: the rocks are bigger, the metres stay (otherwise every T5 was an object from anywhere).
- The old art (`LivingR40`, `CrystalRock_T1..T4_Crystals`) is still used by the menu's asteroids.
- Checked on the host: the looks, damage, a vein opening, a rock breaking by its veins; 1 194 rocks, at the station, editor: frame 11 to 14
  ms, 1.4 million triangles, 253 crystal rocks objects, no overlaps among them. Not checked: a second player, a build, the start
  platform's rock path with the bigger T3 and T4.

## Veins of the big rocks (2026-12-20, branch `feature/dive-veins`)
Hot orange cracks show the places to drill on a big crystal rock from the start: T1 one vein (since 2026-12-20, with health 150 → 200), T2 two, T3 three, T4 four, T5 five (`Vein Count`
of the size class, at most 5, `DiveGeologyRockSkin.MAX_VEINS`). A vein has a health of its own (`Vein Health`
of the size class). **Every hit on a closed vein damages the rock at once (since 2026-12-29, was one blow when it opened)**: `Vein Damage` / `Vein Health`
times the hit (`DiveRockVeinRule.Strike`), so a whole vein does `Vein Damage`; its light grows as it is drilled. Used up, it bursts, goes dark and
does no blow of its own; hits there are plain ones from then on, and what the last hit had beyond the vein falls on the stone. The rock breaks at no health, open veins or not; if all of them do less than `Health`, the rest is broken on the plain stone. The glowing orange marks of the first version are gone (2026-12-20).
- `DiveRockVeins` (on the T1-T5 prefabs, synced list of `DiveRockVein`): at the spawn the server picks spots (one of 4 layouts) among
  those baked into the prefab, far from each other (`DiveRockVeinRule.PickSpots`); a hit within `Hit Reach Share` (0.25) is the vein's.
- **Only a whole rock of the field has veins (since 2026-12-29):** what a broken rock falls apart into has none, whatever its tier (`DiveAsteroidPlacement.NO_VEINS`, given by
  `DiveAsteroidBreakup`; kept when the piece turns into a far rock and in a save). Such a piece has a health of its own, `Health Without Veins` of its size class (T1 50, T2 112, T3 300, T4 750, T5 1750:
  a quarter of `Health`, about what opening its veins took; 0 = the same `Health`), takes the laser's full damage and breaks whole on a fast landing with the impact upgrade. A drill drone
  picks rocks by health, so it takes on pieces a tier higher than before. The numbers are for the game designer to set.
- `DiveRockVeinLight`: follows the veins' health and gives them to `DiveGeologyRockSkin`; `Light` 1 untouched to 2 about to open.
- **The drill's upgrades**: the laser reaches 25 m and does 0.35 of the damage to plain stone (`WeaponDefinition` `Beam Plain
  Damage Share`, every rock); a fast landing with the impact upgrade opens the nearest vein instead of the whole rock, a rock without veins
  breaks whole as before; the crusher breaks any rock in 2 s as before.
- **A hit on a vein shows it (2026-12-29):** `DiveAsteroidHitbox` is an `IWeaponImpactFeedback` and an `IWeaponHitKindSource`: a strike on a closed vein
  throws thin hot sparks on every peer (`Hit Effect` of the vein configuration, `VeinHitSparks`), over the weapon's own impact, and the shooter's
  crosshair turns hot (WeaponModule, "The hit mark"). An open vein is plain stone, a grey anchor rock gives no mark.
- Run log: `vein_opened` (who, tool, how many open), `veins` count, `veins=open/all` in `rock_broken`.
- Checked on the host with damage 4: a T3's vein opens in 2.6 s with the drill and with the laser from 18 m; 3 s on its stone take
  116 of 1200 with the drill and 41 with the laser. An opening sounds like a rock breaking, at 0.4 of its
  volume (`Open Sound`, `Open Sound Volume`, since 2026-12-21; one that breaks the rock is silent, the rock's own break sounds then). Two players unchecked.
Tests: `DiveRockVeinRuleTests`, `DiveRockWithoutVeinsTests`.

## The planet stage (2026-12-19, a test stand)
`DivePlanet` (`GameResources/Planet`, the ocean planet, 900 m across in the scene) stands in the middle of `DiveScene`, 1.6 km
from the spawn point. The debug window's "Explode: Huge" (host) blows it up on every peer: 7 nukes at random places of the side
that faces the platform (within 60 degrees of its middle, at least 14 apart; every peer rolls its own), at random pauses
of 0.25 to 0.7 s, 1.4 s of quiet, then the whole planet; the next press brings it back, the one after blows it up again. The numbers are in
`DivePlanetBlastSequence_Default`, the looks in ExplosionModule's presets.
- The planet's own blast is a mix, not one big effect: `Bursts` in the sequence asset, each a kind of explosion with a
  count, size, depth and delay (now one fiery burst from the centre, 6 nukes
  outward bigger than the surface ones, 5 smaller bursts inside), rolled by `DivePlanetShotRoll`. `ExplosionPlanet` gives only the impact frame, dark, shakes and
  sound. `ExplosionNukeSpace` is the nuke without its ground marks and with fewer clouds;
  the debris and sparks of the bursts fly straight, without gravity. The smoke tails of the pack's `360` effects emit per
  metre flown, so a scaled-up one emits that many times more (2 000 clouds, 60 to 25 FPS): `ExplosionBurstFiery` and
  `ExplosionBurstSmoky` have `Rate over Distance` divided by their scale. No effect here collides, and
  `PrepareEffects` fills their pools when the scene starts (each effect definition's `Prewarm Count`).
- The surface nukes still playing go together with the planet (`IVfxService.StopAll`): their marks would hang in space.
- `DivePlanetBlastStage`: the order of it, local on every peer; `DivePlanetBlastLayout`: where the blasts go off.
- `DivePlanetView` / `DivePlanetRenderPass`: the scene's fog would hide the planet, so game cameras draw it once more
  without fog, picked by its rendering layer (bit 128). The scene view shows it fogged.
- Its material is our own copy of the ocean planet's without gloss (`Smoothness Smoothstep` 10, 11, past what the mask
  reaches, so smoothness is 0). The child `Atmosphere` (1.08 of its size, `PlanetAtmosphere.shader`) is a transparent
  shell of light along the edge, on the sun's side only; `Planet Share` is 1 / its scale.
- A player who joins during it sees the planet whole. Sounds (since 2026-12-20): every blast on the
  surface plays `event:/Weapon/nuke_planet_explosion` (`ExplosionPlanetNuke`), the whole planet `event:/Weapon/planet_explosion`
  (`ExplosionPlanet`). The events end at 100 m and the planet is much farther, so both presets have `Max Sound Distance` 1:
  heard from the planet's side at full volume. The session's music starts only after the opening, when the player gets the
  controls (`DiveOpeningMusic`, at once in a run that starts at the shop).

## Continuing a saved run (since 2026-12-28, `Scripts/Continuation`)
`DiveContinuationModel.Field` set before the field is laid out (by [RunSaveModule](../RunSaveModule/AGENTS.md)): the field and the
air islands stand as saved instead of being generated, and `DiveOpening` is skipped, everybody starts at the shop.
`DiveFieldCapture` reads the field for a save: near rocks from their objects with the health left, far ones from
`DiveFarRocks`.

## Tests
`DiveFarRockTests`: slots are used again and counted, taken in any order; which far rocks a view points at; the LOD by height.
`DivePlanetRemainsTests`: a rock ends at its place, ever slower, a far huge one starts wholly inside the planet; a ball in or on a mesh counts as touching.
`DivePlanetBlastLayoutTests`: every planet blast on the seen side, no two nearer than the gap. `DivePlanetShotRollTests`: the mix in order of time, inside the planet.

`Features.DiveModule.Editor.Tests`: `DiveRockPathLayoutTests` (the next rock never far, the sway, an unset shape ends), `DiveRockFlightTests` (from the blast to its place, slowing down), `DiveOpeningShotShapeTests` (behind the crew, creeping in, looking up), `DiveAsteroidLayoutTests` (all in the ball, as many above and below as beside, a class in its distance range and mostly in its
middle, the gap kept, a roomy field gets every
asteroid, same seed same field, the shape index in range), `DiveAsteroidHealthRuleTests` (a bigger rock has more health,
a hit never goes below zero or heals, the tint goes from white to the broken tint), `DiveAsteroidBreakupLayoutTests`
(the smaller rocks start clear of each other with no overlap and inside each other with one, and are never wider than their share of the rock, the crystals leave across
their line), `DiveCrystalPathTests` (the throw
slows down, the crystal backs off first and ends in the player, ever faster), `CrystalPocketRuleTests` (what fits, what is left after a sale), `DiveCrystalCountModelTests` (the counter grows with the arriving crystals and ends at the pocket), `DiveCrystalPitchClimbTests` (each crystal higher up to the limit, over after a pause), `DiveCrystalBeatTests` (the bounce swings both ways, dies
down and keeps the volume, the glow is full on the break and at the player).

## Sectors: the balance as belts round the platform (since 2026-12-29, branch `feature/dive-balance`, `Scripts/Sectors`)
The field is cut into belts from the platform outward, a tool of the balance only: nothing in the game shows a sector, closes it or asks to clear it.
All of it is in one asset, `DiveSectorsConfiguration_Default`, set for a crew of one:
- **A sector** (`DiveSector`): from where to where it reaches, `Money Per Player`, its strewn rocks, its kinds of places, its stock steps.
- **Money, not counts:** `DiveSectorFill` (pure) takes the strewn rocks, then adds the kinds of places in turn until the rocks are worth the
  sector's money (`DiveRockWorth`: a rock with every piece it falls apart into). A place that overshoots by more than half of itself is left out.
  Rule for the numbers: the price of the sector's goods and a quarter more, so nobody has to look for the last rock.
- **Crew:** every player after the first adds `Share Per Extra Player` (1) of the rocks and of the experience the goods need (`CrewFactor`). It is the crew the
  field was laid out for (`DiveProgress.Crew`, synced, in the saves); **a player who joins later adds neither rocks nor experience yet.**
  A sector too full for the empty space puts its places closer, at last a little farther out (`DivePlacesLayout`).
- **A calm start (2026-12-29):** in the first run every rock broken lay 37-69 m away and the 25 s tank ran out twice. The first sector strews 28 small rocks for
  every player at 22-32 m (`Strewn Distance`), its heaps begin at 28 m (was 26-55 m for all), and nothing of it lies more than 20 degrees below the
  platform (`Elevation`): what is under the deck is not seen from it. The air bubble ends at 16.4 m, the first rope reaches 40.
- **Stock steps** (`DiveStockStep`): each is the shop's next tier with the experience since the run began that opens it. What it opens is the shop
  trees' nodes with that `Tier`; the step's note is only for the reader.
- **The balance on the inspector** (ShopModule's `DiveSectorsConfigurationEditor`): Count lays the field out three times and shows for 1-4 players each
  sector's money, rocks, the price of its goods, the spare, and what is earned by each step. Goods for one crew (drones, radio) are counted once;
  the planes and their upgrades are counted too: a plane to the sector of the first upgrade with its blueprint, the space ship to the last. Yellow: under 10 % or over 50 % spare, or a step the field's experience does not reach.
- Five sectors now, with the designer's prices and formations of 2026-12-29; not played through yet. Minutes are the plan for one player:

  | Sector | Metres | Minutes | Money | Goods | What is new |
  |---|---|---|---|---|---|
  | 1 | 22-48 | 8 | 280 | 195 | laser |
  | 2 | 52-115 | 12 | 740 | 590 | spider bomb; the yellow plane leaves its note |
  | 3 | 120-195 | 18 | 1 775 | 1 270 | black hole; the first cartridge at its end |
  | 4 | 200-295 | 20 | 3 890 | 3 260 | junk plane, collector and drill drone, ricochet |
  | 5 | 305-430 | 22 | 10 825 | 8 660 | emerald plane, roped hole, laser burst, space ship |

  **Steps open earlier since 2026-12-29:** in a run of 27 minutes new goods came when one or none of the wanted ones was left, worst from 15:19 to 18:56.
  Now 40, 55 | 70, 125, 160, 220 | 285, 480, 680 | 1000, 1300, 1500, 1800, 2050 | 2700, 4200, 5400, 7000 experience for one player (was 50, 65 | 90, 160, 195, 285 |
  385, 650, 875 | 1325, 1600, 1775, 2100, 2350 | 3225, 5050, 6425, 8250). Air 3 went from sector 3 to the first step of sector 4, air 4 to its third. Crystal rocks in all: about 510 for one player, 2 000 for four; no place without room.
- T5 pays 80 itself (6 / 15 / 30 / 50 / 80 by tier; was 8, less than a T2).
- The run log's `field_laid_out` has the money and the experience of each sector.
- **For testing (`Scripts/Debug`, editor / development builds, only the host; since 2026-12-29):**
  - A small box over the DEBUG button says that a sector is cleared, how long it took and the experience, once `Cleared Share` (0.7, on the sectors' asset) of
    what its rocks pay is gone; the run log gets `sector_cleared`. Its goods cost about that much. `DiveSectorClearedDebugSystem` counts once a second by
    where the rocks lie now (`DiveSectorRocks`, `SectorAt`: a sector begins at its own distance). A saved run is held against the sector's `Money Per Player`.
  - Debug window, "Sectors": a button per sector from the second on (ShopModule's `ShopDebugSectorSystem`). Everybody gets for nothing all that the sectors before
    it open, blueprints and planes too, the experience is set (`DiveProgress.ServerReachSector`), and the crystal rocks of those sectors are gone
    (`DiveSectorJump`, run log `debug_sector`); props and grey rocks stay. Money in the wallet stays, there is no way back.

## Progress: experience opens the shop, the ship's bar (since 2026-12-22, experience since 2026-12-25)
The crew's way through a dive, one shared atomic model `DiveProgress` (`OpenTier`, `Earned`, `Experience`; definition
`NetworkModelModule/GameResources/Definitions/DiveProgress.asset`, code in `Scripts/Progress`), its bridge `DiveProgress` on
the `CrewWallet` object of `DiveScene`; numbers in `DiveProgressConfiguration_Default`.
- **Experience, not rock tiers, opens the shop (since 2026-12-25; until then the first broken rock of a tier did, but a
  playtest showed nobody goes for bigger rocks while small ones are left).** Every broken rock, a drone's too, gives the
  crew its size class's `Experience` (`DiveCrystalReward` → `ServerAddExperience`): T0 and Seed 1, T1 4, T2 10, T3 30, T4 80,
  T5 200, grey ones 0. A run begins at `Start Tier` (1); the experience that opens each next tier is in the
  sectors since 2026-12-29 (first at 40 for one player, was 18: new stock came before the first goods were bought), times the crew. The rule is `DiveExperienceRule`. A new tier writes `tier_opened` to the run log,
  and a purple light (`DiveStockTrail`, prefab `DiveStockTrail`, an arc of
  `Trail Seconds` 1.6) flies from the rock to the `ShopKiosk` on every peer: a smoky wisp and a bright wavy core (two
  trails on Vefects' trail textures 04 and 03), a round head and sparks. Since 2026-12-27 it is as big as its way is long
  (`Trail Full Size Distance` 40 m, `Trail Least Size` 0.22; from the console to the shop, 7 m, the full one was a stump), its
  arc rises at least `Trail Least Rise` 1.6 m, it ends in the shop's window (`_targetOffset`; was the ground under it) and thins
  out there (`DiveStockTrailLook`).
- `DiveStockNotice` in `GameHudWindow`: a banner "NEW STOCK" / the names of what this level brought (`IDiveStockNews`, answered by ShopModule's `ShopStockNews`; at most `Notice Most Names` 3, "and N more") / "at the gem dealer" above the middle of the screen (Poppins of the menu with a purple glow, materials `DiveStockNoticeTitle` / `Subtitle`; it rises into place from below, the subtitle follows the title, then it rises on and fades),
  for `Notice Seconds` 3.5 (a text the user asked for until there are effects); not for the tier a run starts with or a late joiner's.
- `DiveShipBar` in `GameHudWindow`: at the top of the screen in the banner's style ("SHIP" with the purple glow, a thin violet line that fills, the sums under it), all money earned in the run (`CrewWallet.ServerEarn`
  adds it, sales and debug money alike; purchases do not take it back) against `Ship Goal` (6 000, a guess for about an
  hour). The trader promised the crew a ship once the bar is full; nothing happens yet when it is.
  Hidden while the player can only move (`PlayerActionLockModel`: inside a mini-game's level).
- **Big rocks pay more (since 2026-12-25):** a crystal of T2 6 (was 3), T3 15 (was 5), T4 32 (was 8), T5 60 (was 12); T0 1
  and T1 2 as before. For the same drilling a big rock paid 5 to 10 times less than T0, so nobody drilled them.
- `DiveExperienceBar` in `GameHudWindow` (the level and the experience to the next one) is switched off since 2026-12-25: the players
  do not see experience, on the user's word; the object is kept.
- ShopModule hides tree nodes of tiers not open yet and lets new ones blink (see its file).
- Checked on the host 2026-12-25: rocks broken by code open tiers 2 and 3, the notice shows. Two players not checked.

## The long field (since 2026-12-22)
`DiveAsteroidFieldConfiguration_Default` reaches 450 m (was 140) and is played outward, a tier per belt (distance share of
20..450 m): T0 0-0.07, T1 0.02-0.15, T2 0.09-0.28 (to about 140 m), T3 0.28-0.53 (140-250 m), T4 0.53-0.77 (250-350 m),
T5 0.77-1 (350-450 m: 10 rocks of 20-23 m, health 7 000, 8 crystals of 12, 5 veins, breaks into T4, shop tier 5; T4's
prefabs scaled up until there is art). Counts: T2 55, T3 45, T4 24 (were 45 / 24 / 8). Chain spread 3-16 m (was 2-8).
- `Crystal Seed`: 160 small crystal rocks (1.6-2.2 m, health 15, 2 crystals of 2) all over 0.1-1, not in chains, T0's
  prefab: the far belts are mixed with rocks that break at once, so a strong drill feels strong.
- `Anchor`: 110 grey rocks (3.5-6 m, mass 200 000) all over 0.08-1, `Is Unbreakable`: hits, landings and damage do
  nothing to them (`DiveAsteroidHealth`), they are painted `Unbreakable Color` (`DiveAsteroidDamageTint.Replace`); they are
  only there to hook the rope on and walk on on the way out. Since 2026-12-24 the plain grey `Small` and `Medium` rocks (no
  crystals in them) are unbreakable too: they looked like anchors but broke, so nobody could tell what an anchor is.
- About 600 rocks in all (was about 270); in the editor the host ran at about 40 frames a second with them.
- The scene's fog (exponential squared, 0.008) hides most of what is past 200 m.
- The rope's 200 m / 300 m levels, the tank's 90 s / 120 s and the backpack's 48 come with tiers 3 and 4 (UpgradeModule,
  ShopModule).

## The laser's ricochet (since 2026-12-22)
The drill's upgrade `drill-ricochet` (1 / 2 / 3 hops, [UpgradeModule](../UpgradeModule/AGENTS.md)) puts the hops into a beam
hit (`WeaponHit.Ricochets`). `DiveAsteroidHealth` passes such a hit to `Ricochet/DiveLaserRicochet` (server, bound in
`DataInstaller`; it takes the rocks from `DiveRockRegistry`, which every rock joins on the server): every `Ricochet Seconds Between` (0.3 s) per player the damage the beam did since
hops on, from rock to the nearest live breakable one within `Ricochet Reach` (30 m) it has not hopped on yet
(`DiveRicochetRule`), each taking `Ricochet Damage Share` (0.7) of it as a plain hit (numbers in
`DiveAsteroidFieldConfiguration_Default`). Small rocks pop at once. `DiveRicochetTrail` (on the `CrewWallet` object) sends the
points to every peer and a `DiveRicochetBolt` (prefab, two trails on Vefects' trail texture, pink) runs along them at 140 m/s.
Since 2026-12-24 the beam is on and hops at any distance once it is bought (was: only past 4.5 m, where the drill's bit does not
reach). Nearer than that the bit bites too, so plain stone still takes all of the damage there and 0.35 of it farther.
The last upgrade `drill-ricochet-split` ("Laser burst", 1 / 4 beams, `WeaponHit.RicochetBeams`) sends the hops from the burned
rock to that many rocks at once, and each goes on by the hops bought: up to 12 rocks, none twice, every one takes the same share.
The bolt runs over the rocks' surfaces (`DiveRockSurface`, since 2026-12-24, was from centre to centre): where it leaves a rock and
where it strikes the next one it plays `Effects/DiveRicochetBurst` (flash, arcs, ring and sparks from `Global/Sources/Sprites/Particles`,
materials `RicochetBurst*`, pooled through `DiveRicochetBurstVfx`), sizes `Strike Scale` / `Leave Scale` on the bolt's prefab.
Checked on the host by a reported hit (two rocks hopped on and broken); not checked by firing the laser by hand, nor with two
players. The bolt is instantiated, not pooled.

## The binding bomb (since 2026-12-22)
An orb wound with rope, an ability on its own key since 2026-12-25 (was thrown by hand; [AbilityModule](../AbilityModule/AGENTS.md);
`BindingBombHandWeapon`, 300, Tools tab; weapon `BindingBomb`: one throw every 10 s). No muzzle flash, shot sound, blast effect, shake or sound (2026-12-22, was the grenade
launcher's). The projectile `BindingBombOrb` flies straight, with no gravity, and goes off where it hits or after 1.5 s,
27 m. What it sets off is `BindingPullExplosion` (DiveModule `Configurations`): a preset with `Pulls In` on
(ExplosionModule) and no look of its own, radius 14 m (this one never grows): its wave drags items and crewmates in to the centre (they lie limp
1.5 s and keep what they hold). `Binding/DiveBindingGrip` (on the `CrewWallet` object in `DiveScene`) listens to
`IExplosionService.ServerExploded`: for that preset it picks every live breakable rock within the thrower's `binding-radius` (14 / 18 / 23 m)
(`DiveBindingRule`) and slams them together (reworked 2026-12-23, numbers in its `Slam` block, `DiveBindingSlamShape`):
- **On the server** (`DiveBindingSlam`): the rocks stop while the ropes fly out (`Reach Seconds` 0.14) and go taut
  (`Taut Seconds` 0.1), then are jerked in within `Tug Seconds` (0.2, was 0.4), faster and faster, at most 260 m/s (was
  70, then 160: too slow for the longer reach), so all of them strike at one moment at full speed (`DiveBindingTug`). They stop touching each other and the orb,
  not inside each other (`DiveBindingHuddle`, rocks as balls). After `Squeeze Seconds` (0.05) each takes the
  thrower's `binding-damage` (200 / 450 / 1200 since 2026-12-25: a level breaks T1, T2, T3 at one blow; was 80 / 160 / 320; a vein under the blow does not swallow it); one that is still whole flies back the way it came at `Bounce Speed` (26 m/s, big ones slower), tumbling, braked
  over `Bounce Seconds`. Until 0.3 s after the blow the rocks pass through each other and the bomb's own wave does not
  throw them (`Leading/DiveRockGroup`, shared with the black hole).
- **On every peer** (`DiveBindingOrb`, prefab `DiveBindingOrb`): the orb stays where it went off, swells, throws the
  ropes (`DiveBindingRope`, material `BindingRope`: amber, the `spark_06_rotated` picture running along it, not the
  player's blue rope), shows the blow (flash, sparks, a shake that fades with distance) and shrinks away once the ropes
  are back in it.
- **No rock in reach**: seven ropes fly 6 to 10 m out into the empty, bend, hang and are reeled into the orb
  (each slides in along its own bend, pulled straighter, its loose end whipping), the same on every
  peer (the rpc sends a seed). Looks only.

Tests: `DiveBindingTests`. Checked on the host 2026-12-23: 11 rocks at 50 to 90 m/s together 0.45 s after it goes off, 7 broke, the other 4 bounced
off at 19 m/s and stopped about 5 m out. Not checked: two players, a crewmate pulled in, a throw by hand. 
**Presets are compared with `ExplosionPreset.IsSameAs`, never by reference (since 2026-12-24)**: the scenes and the
configurations are separate Addressables bundles, so a build has two copies of a preset; compared by reference, the ropes, the
black hole and the roped hole never started in a build (only the bomb's own wave pulled), while the editor was fine.
**Its and the black hole's upgrades (since 2026-12-23)** are the thrower's own, two levels of radius and two of damage
each (200 / 400, tiers 3 / 4). An explosion carries the net id of whoever fired it (`IExplosionService.ServerExploded`),
`Leading/DiveThrowerUpgrades` reads that player's `PlayerUpgrades`; with nobody (the debug window) the first level counts.

## The black hole (since 2026-12-22)
A dark ringed orb launched the same way (`BlackHoleHandWeapon`, 400, was 600; Tools tab, tier 3, was 4; a branch of its own beside the binding bomb; weapon
`BlackHoleBomb`: one throw every 15 s, projectile `BlackHoleOrb`). Its `BlackHoleOpenExplosion` (no look of its own) opens
a hole: `BlackHole/DiveBlackHole` (on the `CrewWallet` object in `DiveScene`) shows `DiveBlackHoleView` on every peer
(see "Its look" below), and for `Open Seconds` (4) on the
server every `Tick Seconds` (0.35) sets off `BlackHolePullExplosion` (a quiet pulling preset, `Swirl Share` 0.5:
crewmates and items are dragged in and round on every peer) and grinds each rock within `Core Radius` (5 m) for
the thrower's `black-hole-damage` (35 / 60 / 100). The rocks come from within their `black-hole-radius` (18 / 22 / 27 m);
the look and the core grow by the same share, the wave for crewmates and items stays at 18 m. Not checked: two players,
a crewmate inside.

**How the rocks move (since 2026-12-23, was a velocity nudged at the centre plus the waves' kicks, which jerked them):** the
server's `DiveBlackHoleCatch` takes every breakable rock its reach touches and `DiveHeldRock` sets its velocity and
spin each physics step by `DiveBlackHoleSwirl` (numbers on `DiveBlackHole` in the scene): eased in over 0.8 s from the
rock's own motion, each on a tilted orbit of its own, winding in to a small circle inside the core, faster and tumbling
faster near the middle. Held rocks pass through each other, and the hole is their explosion receiver, so no wave (the
hole's own or another's) throws them. When it closes the rocks collide again (overlapping ones part softly) and the
tumbling dies down over 1.8 s. Pieces of a ground rock are caught too. Tests: `DiveRockPullTests`.

**Its look (since 2026-12-23, was the Solodream effect, which popped in and out):** `DiveBlackHoleView` on the prefab,
local on each peer. It opens over 1.2 s (space caves in and a light ring runs inward, the black middle pops out of a
flash, the disc of gas spreads), stays whole, and when the pull ends closes over 1.1 s (the disc is swallowed, turning
faster, the hole falls in, a flash and a ring run out), then removes itself. Both stages are `DiveBlackHoleStage` curves
on the prefab. The hole is one sphere with `BlackHole.shader`: each pixel's ray is bent round the hole (up to 80 steps),
so the sky and rocks behind are bent; it needs the pipeline's opaque and depth textures, and transparent things behind
are not bent. `Infall` sparks and the `Glow` light are children. A player inside the middle sees through it. `Open` scales
the root by the hole's size (1 for the first level). Tests: `DiveBlackHoleLookTests`.
**Its wave (since 2026-12-27, was an even ring of light):** `WaveAt` in the shader: rays with bright tips and pieces of a
thin front, streaks drawn out behind them, and the picture behind is pushed aside where it passes; it falls into an
opening hole and runs out of a closing one (`DiveBlackHoleView.IsClosing`). Its numbers are the material's `Wave` ones; the stages' `Ring` and `Ring
Light` curves move it. A bright arc in another colour is not it but a bright thing right behind the hole, bent.
**Holes one behind another (since 2026-12-27; the front one hid the others completely):** a transparent hole is not in the
scene's picture the shader bends, so each hole's ray goes through every open hole (`DiveBlackHoleShaderFeed` passes up to
8 of them as shader globals); a pixel under several is drawn once, by the nearest. Exactly behind another, a hole shows as
rings of light round it. A hole's prefab seen outside the game draws nothing.

## The roped hole (since 2026-12-23)
The binding bomb and the black hole in one (`RopedHoleHandWeapon`, 1200, Tools tab, tier 5, opens after both branches
are bought to the end; it takes the place of the two, see `Replaces` in
[ShopModule](../ShopModule/AGENTS.md); weapon `RopedHoleBomb`: one throw every 20 s, projectile `RopedHoleOrb`). Its
`RopedHoleOpenExplosion` (no look of its own) is heard by `RopedHole/DiveRopedHole` (on `CrewWallet` in `DiveScene`, all
numbers there):
- **The ropes** (`DiveBindingOrb` prefab `DiveRopedHoleOrb`, violet) fly to every breakable rock within 40 m while the hole
  opens; with no rock around they come back empty, like the binding bomb's.
- **The haul** (`DiveRopeHaul`, server): 0.32 s after it goes off the ropes jerk the rocks in for 0.45 s. Each goes its own bent
  way (`DiveHaulPath`) and arrives 4 to 9 m from the centre with its orbit's velocity, so they do not strike each other.
- **The hole** (`DiveBlackHole.ServerShow`, then `ServerPull`): 27 m and 100 damage a tick for 4 s, the last levels of the
  black hole's upgrades whatever the thrower has.
- **The burst:** 0.6 s after it began to close, at its flash, the rocks left fly out and are braked (`Leading/DiveRockBounce`,
  shared with the binding bomb's bounce). The plain black hole only lets them go.

Tests: `DiveHaulPathTests`. Checked on the host 2026-12-23, set off from code among 40 rocks: up to 111 m/s in, the
ones left thrown out at 18 m/s and still after about 1 s. Not checked: a throw by hand, two players, a build.

## The light in the background (since 2026-12-24)
One huge light far behind the rocks, only to be looked at: it glows where the scene's sun is and spreads softly through all the
distance; the rocks and the planet's remains cut long shadows into it, away from its middle. A thing takes the more of it the farther it is: a rock being drilled stays clear. It is drawn after the black holes and added over them, so it leaves an open hole alone (`PastHoles`, since 2026-12-27; `HOLE_REACH` there is `_Reach` of `BlackHole.mat`): before, the hole's shadow was blue-grey and its disc pale. The object `BackdropSunRays`
in `DiveScene`: a full-screen mesh (`Meshes/BackdropScreen`) with the material and shader of the same name, it follows the scene's sun.
Since 2026-12-27 `MenuScene` and `LobbyScene` have the same object with the same material, so a change on the material shows in all three.
**On by default** since 2026-12-25 (was off): checkbox "Light behind the rocks" in the debug window's Flight section, for this peer only
(`DiveBackdropLightModel`, shown by `DiveBackdropLight` on the object); a build without the debug window always has it.
Tuning, on the material: `Strength`, `Color`, `Core Color`, `Core Size`; `Spread` (how far it goes from the middle, degrees), `Ambient` (the light in all
directions, away from the sun too); `Ray Count`, `Ray Contrast`, `Ray Drift` (rays beside the shadows, kept soft); `Shadow Contrast` (the rocks' shadows in it), `Least Shadow`
(what is smaller on the screen cuts none, 2.5 % of its height, since 2026-12-25); `Start` and `Full` (metres where things begin to sink in the light).
**While the planet is whole** (2026-12-28, `DivePlanetView` gives its place as `_DivePlanetSphere`) the light keeps off its disc, where it lay as a veil. **During the opening shot** it has no shadows and rays: the planet and its flying remains drew lines across the sky; they come in with the field's rocks (`DiveFieldReveal` sets `_DiveStreaksHidden`).
`Shadow Reach` is the shadows' length on the screen. Rays and shadows melt between `Melt From` and `Melt Full` degrees from the light:
straight away from it they would meet in a point, like a second light.
The shadows are read off the screen, so a rock outside the picture casts none. The shadows are read in 80 steps (was 24, which left a
grain that made them look smeared). Cost: about 1 ms
a frame at 1080p on the editor PC. Tried and refused: fog in all of space, clouds at some rocks, parallel shafts in the distance, sharp narrow rays, light that goes when looked into,
blurred or weaker shadows.

**An opaque shader needs a `DepthNormals` pass**, or its things are missing from the depth texture (the ambient occlusion makes it from
that pass) and the rocks behind them show through in the light. The van's shader got one, and the planet's remains wear
`Shaders/DivePlanetRemains` (the pack's passes and this one) with materials of ours in `Planet/Remains`. Things that write
no depth (light shafts of the veins, trails, the laser) do not hide the light.
