# DioramaModule — a television with a toy world inside

Read the [root AGENTS.md](../../../../AGENTS.md) first (game, rules, module map). Change this module's description
here, not in the root file.

Prototype since 2026-12-25: only the camera and the way in, to judge the feel. The plan is a puzzle inside (turning a box
with a toy or a crewmate in it); nothing of it is built.

## What is there without a cartridge
Only the console's television, black, with its console and two pads. The rest are tests in the debug window (section Flight), the
host's checkboxes for the whole crew; a build without the debug window (not a development one) never shows them:
- **"Television with the toy ship"**: the first television, to look into (`DioramaStandsModel.IsOn`).
- **"Mini-game: claw / cube / maze"** (since 2026-12-28, was one "Mini-game televisions" for all): that game on the console's
  television without its cartridge, one at a time (`DioramaStandsModel.Game`). Won like this it gives no blueprint; a cartridge in the console goes first.
- `DioramaStand` on every prefab's root switches all its children (`_parts`: a new child has to be listed, a test checks it)
  and, on the first television, the collider and the visit of the root itself. The root stays on: it is the network object.
  The server syncs `_isShown`, late joiners included.
- Whoever is inside a level is put out in front of its television first; who looks in gets their view back.

## The cartridge and the console (2026-12-27, `Scripts/Cartridge`)
**Three cartridges, three games, one television, one after the other (since 2026-12-28, was: only the moat):** the claw (the moat,
its watcher drops the fridge), the cube, the maze, in the order of `DioramaConsole._games` (an override in `DiveScene`: cartridge, stand, goal).
- **One cartridge at a time.** While one is in the console no other fits. `_throwOutSeconds` (8) after its game is won it is gone for good
  (`DioramaCartridge.ServerSpend`), the television goes black and the next one can go in.
- A cartridge does not exist until it is offered (`ServerOffer`, by PlaneModule's `YellowPlaneCalls`): not seen, not marked.
- `DioramaMoat` has the television, the console, the pads and their labels. `DioramaCube` and `DioramaMaze` stand at the very same place
  in `DiveScene` with their own television's look switched off (`Body`, `Glass`): in the scene their seam and screen are given the moat's glass, their
  watch and door lie over the pads P1 and P2 and light up those pads' outlines. The moat's own pads are off while its level is (`_levelColliders`).
  **Moving the television means moving all three stands and putting their `Level` back**; a stand comes on only when the others are off.
- All three cartridges look alike (ORBIT).
- `DioramaCartridge` (`DioramaCartridge.prefab`, a scene object of `DiveScene`): it flies by itself
  onto the back of a living player who comes within `_pullDistance` (8 m, the server picks the nearest; `_pullSeconds`
  0.5); no key, no hint. The drill never leaves the hand, so it hangs on the back: fixed to the chest bone (`Spine2`) in
  place and turn, on every peer, a synced carrier. The model's root does not turn with the ragdoll, so never take the turn from it. A
  carrier who dies or leaves loses it. Its place is the middle of `CartridgeIsland` (DiveModule), where the
  yellow plane takes the crew (PlaneModule); once it was taken (`_wasTaken`, synced) and lost, its place is `CartridgeShopPlace` in `DiveScene`, over the
  moat's television by the shop, so nobody has to fly for it twice (since 2026-12-28, was: back on the island, where no plane came for it).
- While the cartridge waits at its place it is marked with the dive's green ring and edge arrow (`_markedWithin` 60 m in `DiveScene`, so that it is not seen from the shop; not
  while a window is open or the player is dead): it sets `DiveWantedItemModel`, DiveTutorialModule draws the mark.
- `DioramaConsole` (child `Console` of `DioramaMoat.prefab`): only the carrier can use it. A cartridge in it
  (`_game`, synced) switches its game's level on (`DioramaStand.IsLevelOn`: the parts not in `_standingParts` appear, the
  screen paints, the watch and the door open).
- The level won (`DioramaGoal.ServerReached`) gives the crew one blueprint (`DiveProgress.ServerAddBlueprint`), once a cartridge. A
  player who is alone, from the start or after the other one left, gets it for the cartridge itself. The level won with
  a checkbox only gives nothing.
- The look (since 2026-12-27, was primitives): the console, its two pads and the cartridge ORBIT are the pack Moonlight Play
  (`Assets/Global/Packages/PLX/Props02/Console/MoonlightPlay`; its television, CRT shader, editor check and the cartridges
  SHIFT and FUSE were left out). The console stands at scale 1.5, and `_carriedScale` brings the cartridge (3.2 at its place)
  to the same, so it fits `Slot`. The television is MenuSkitModule's `MenuTelevision`, scaled 3.3, with a material of its own
  (`TelevisionTube`: the menu's old tube). `DioramaScreen` drives the tube's `_Power`: off without a cartridge, opening in
  `_switchSeconds`. The other televisions are still primitives.
  The menu's prefab casts no shadows; here the `Cabinet` does (an override), the pads' and the console's buttons do not.
- **The moat is used at the pads:** P1 (`PadP1_Look`, `DioramaLevelWatch`) looks into the level and moves things there, P2
  (`PadP2_JumpIn`, `DioramaDoor`) jumps in; the television itself is not used and the button beside it is gone. The pads'
  and the console's colliders are triggers, taller than what is seen, because of the next point.
- `PadLabels` (child of the console, there while a game is on): "1P" in red and "2P" in blue with an arrow over the pads,
  turned to the player's view by `DioramaFacingLabel`. They do not tell whether a pad is taken.
- **The flat pad of `DivePlatform` is an invisible collider (y -0.09), the visible rock under it lies 0.05-0.35 m lower.** What
  only stands there is put on the visible rock (raycast the rocks' mesh colliders), or it hangs in the air. The moat stands on
  the flattest rock left of the shop; after moving it, set the heights of the console and the pads again. `Level` keeps
  its own place and turn as an override in `DiveScene`, so the level's light does not depend on how the television stands.
- `OutSpot` lies behind the pads, clear of the van.
- The console's reference to `DiveProgress` is an override in `DiveScene`.
- Checked on the host alone: the three cartridges one after the other (taking, inserting, blueprint, thrown out), each game looked into and
  jumped into from the pads and won. Not checked: two players, the blueprint for a won level.

## How it works
- `DioramaTelevision` (an interactable, hint `LookThrough`, "Look [E]"): the use stays on the player's own peer
  (`OwnerUse` sends nothing), everybody looks on their own. It is closed until the cutscene in `Open After` is over.
- **The rule for every television and mini-game (since 2026-12-25): a black screen hides every transition.** It starts with
  the press, never after a flight (`ILoadingScreenService.CoverBriefly`, 0.35 s to dark, 0.6 s to open), and opens when the
  new view with its look (the tilt-shift) is already there. The same on the way out.
- `DioramaVisit`: the look into the first television through CutsceneModule's `CutsceneStage` (no controls, no HUD, quiet
  music). The camera starts for the `Viewpoint` while the screen goes dark and is there in the dark; the interact button
  leads back to the view the player had.
- `DioramaMiniature`: the toy look (tilt-shift). Two global volumes on the prefab, off outside a visit, priority 120; both
  profiles are shared by every diorama, so a new one gets the same look:
  - `DioramaMiniature.asset`, the blur: URP's Bokeh depth of field, sharp at the `Focus` point, which does not move. How
    strong it is in a scene: `World Scale` on the component (a bigger number = a stronger blur; 1 for the first television,
    5 for the moat). What the players act on must stay sharp; the blur is for what is far behind and in front of it, so a
    scene needs surroundings there.
  - `DioramaGrade.asset`, the colours: warm light, lifted mauve shadows, soft saturation.
- `DioramaTurntable` turns the little ship round. The scene is real geometry in the box, so it is seen from outside too.
- `DioramaTelevision.prefab` stands in `DiveScene` on the trader's platform, left of the shop. It is made of primitives,
  the artist's props and the hero with a dance clip: placeholder art.

## The moat: a level for two (test, 2026-12-25)
`DioramaMoat.prefab`, the second television in `DiveScene`; code in `Scripts/Level`. One player looks into the television
and drops a fridge into a moat, the other runs inside over it; nobody can jump across without it.
- **The level is full size and far away** (`Level`, 1500 m from the television), so the player's own body, walk and
  camera work in it unchanged; the props are giant. The glass shows it live: `DioramaScreen` paints it with the level's
  own camera while the local view is within `Seen Distance` 25 m.
- `DioramaTravel` takes the local player along a `DioramaRoute` behind the black screen: a watcher's camera starts for the
  glass while the screen closes and it opens in the level's view; a runner (in and out) keeps their own view, which just
  closes and opens at the new place. `DioramaSeam` has the two views: right before the glass and the level's `Viewpoint`.
- **The runner falls in from above**: `Start` is 16 m up. The server puts the body there in the dark, it lands about 0.9 s
  later, just as the screen is open. It falls again after the water.
- `DioramaLevelWatch` (the television, in the moat its pad P1, "Look [E]"): the look and `DioramaHand`, the free mouse that takes, carries and
  drops the crate (left button held). E leaves.
- `DioramaDoor`: the button beside the television, in the moat the pad P2 ("Jump in [E]") and the small television inside ("Jump out [E]"). The
  server moves the body (`DioramaPlacement`, `IPlayerBodyPlacement`) in the dark.
- `DioramaCrate`: moved by code, not by forces. The server keeps who holds it and its spot (`DioramaCrateState`), every
  peer moves its own copy in the physics steps. `DioramaGround` lets it down whole in the moat or whole on the far bank and
  lifts it over the bank's edge before it goes across. Refused while another player holds it.
- **The crate carries whoever stands on it** (since 2026-12-25, `DioramaPlatform`, an `ICarrier` like the ship's deck):
  with a rider it moves softly (`DioramaCrateCarry`: at most 6 m/s, hardly a swing, no squash on landing), without one
  quick and swinging. Moving, it is solid only while somebody is on it or right above it, so it pushes nobody around.
- `DioramaWater`: who falls in splashes and is at `Start` again after 0.55 s, and so is who leaves over the outer edge.
  `DioramaGoal`: the crystal; who reaches it is cheered and leaves through the glass, and the fridge goes home.
- The surroundings (since 2026-12-25) are under `Style`: the land and the village (`LevelGround`, `LevelVillage`,
  `LevelTufts` in `GameResources/Meshes`, generated), the river, one warm `KeyLight`. They have no colliders; `Walls` keep
  the players on the two banks. The picture has no sky in it: the land fills the frame.
- **Everything the watcher sees must be opaque, write depth and have a `DepthNormals` pass** (the ambient occlusion makes
  the renderer take the depth from it). Else the depth of field takes it for what is behind it and blurs it wrongly: so
  `ToyWater` is opaque and the fridge's outline is an opaque shell (`ToyOutline`, `FridgeOutline` mesh), not QuickOutline.
- `DioramaRunnerMode` (on `Level`, since 2026-12-25): whoever is inside only walks, runs and jumps, in first
  person only (`IGameCameraService.SetFirstPersonLock`: no hands, no own body, the camera key does nothing; the view from
  before comes back outside). The server keeps the hand
  empty (`ServerPutAway`, so every peer sees it) and gives the item back outside; the player's own peer locks the rope,
  attacks, abilities, grips and emotes and hides their tiles (`PlayerActionLockModel` in CharacterMovableModule, for any
  such place). The interact button works: the way out needs it.
- `RopeProof` (GrappleModule) on `Level`: the rope does not hook there. `OverboardArea` gives it gravity and air, at **every**
  point of the level: `Gravity Space` is a box round all of it (the floors alone reach only 8 m up and 2.5 m aside, so a jump
  off the far bank ended in weightlessness). A new level needs such a box too, unless it is meant to be weightless.
- Sizes: near bank 0 m, far bank 3 m, moat 9 m wide with its floor at -4.2 m, fridge 4.7 m high. When a size changes,
  change `Ground` of `DioramaCrate` too.

## The cube: a small puzzle for two (test, 2026-12-25)
Prefab `DioramaCube`, on the console's television (its own primitive one is switched off). Kept small on purpose: a cube with **3x3 cells on each
face**. A free cell is a plate of a station, a taken one a rock with crystals (nobody gets over it). The crystal to reach
is on one face, at least 3 rolls away (`DioramaCubeBaker.ROLLS`; now south, east, east).
- **The cube rolls, the runner stays upright**: the upper face is always the one walked on, so walking and gravity are the
  ordinary ones. A raft (`DioramaPlatform`, it carries bodies like the moat's crate) stands at one of the four sides.
- **The watcher** clicks a side (`DioramaCubeHand`; marks and arrows only they see, no text). Another side: the raft goes
  there, **only empty**, or the runner would be driven past the maze. The raft's own side: the cube rolls 90 degrees and
  the raft carries whoever is on it over to the face that comes up; refused while somebody stands on the cube. A sign
  that is refused is small.
- **The camera shows the prize first (since 2026-12-26, `DioramaPrizeTour`)**, only to who looks into the television and
  every time they do: 1.1 s of the whole cube, 1.8 s round it to the crystal wherever it is by then, 1.3 s there, 1.8 s
  back. The mouse and its signs come on after it; E leaves at any time. Any level can have one (`Tour` of
  `DioramaTravel`; the moat has none).
- **Only the prize is golden**: big, glowing, with its own light. The small green crystals on the rocks are decoration, the
  signs are pale blue. Asteroids stay 29 m away from the middle, or they stand before the camera on its way.
- **The runner** walks from the raft over the free cells to another side and waits there for the raft. Who falls begins
  again on the raft at the side where the last roll put them down (`LandingSide`).
- `DioramaCube` on `Level`: the server keeps `DioramaCubeState` (turn, side), every peer plays the move by itself in its
  physics steps (`DioramaCubePath`: 4 s a roll, 1 s a slide). Who joins sees it where it lies. Only the upper face's
  walls are on, none during a roll.
- **Baked by `Tools/Diorama/Bake cube maze`** (`Scripts/Editor/Cube`, assembly `Features.DioramaModule.Editor`) into
  `GameResources/Cube`: `DioramaCubeMaze` lays the rocks by `SEED`, `DioramaCubePlates` makes the plates and the raft,
  `DioramaCubeRocks` takes the rocks and crystals the game has. Bake again after a change; the crystal in the level's
  prefab hangs on the baked `GoalSpot`, so check it is still there when the seed or the rolls change.
- The look is our space as a toy (blue and pale plates, copper edges, violet rocks, green crystals), with the same blur
  and grade as the other televisions.

## The maze: talk the runner through (test, 2026-12-26)
Prefab `DioramaMaze`, on the console's television too. 15x15 cells seen from above. In the three tests the watcher
turns (cube), moves (moat) and **only talks** (maze): `DioramaMazeGuide` gives them no mouse, just arrows over the runners
that point where they look.
- **The runner** sees only walls (3.8 m, their colliders 12 m, so nobody jumps over) and has to reach the golden crystal in
  the far corner. Nothing chases them: finding the way is the whole game (a wind-up beetle was tried and removed).
- **A new maze after every win.** `DioramaMaze` syncs only the seed; every peer makes the same `DioramaMazeLayout` from it:
  a carved maze with 8 walls more taken away, so that keeping to one wall does not lead to the prize. It is kept only when
  the shortest way is at least 55 cells (about 75 on average; 100 cells are a bit over a minute without one wrong turn).
- **Baked by `Tools/Diorama/Bake maze`** (`Scripts/Editor/Maze`) into `GameResources/Maze`: every wall that can stand is in
  the prefab, the layout switches them. After a change of `SIZE` bake again and set the prefab's `_walls`, start, goal spot,
  way out, camera, light and water size anew. The materials are the cube's, so bake the cube first after a palette change.

## Assembly
`Features.DioramaModule` (layer 6: CameraModule, CharacterMovableModule, CutsceneModule, DiveModule, FloatingControllerModule, GameCoreModule.Contracts, GrabModule, LoadingScreenModule.Contracts, PlayerBodyModule, PlayerLifeModule, NetworkModelModule, InputModule, Mirror, Zenject, URP). No installer: what it
needs is injected into the scene's components.

## Known limits
- Esc opens the pause menu over the scene; only the interact button leaves.
- The player stands outside meanwhile, and a drifting or dying player is not taken out of the view.
- Not checked with two players.
- The moat was checked by one host only (jumps included), not by two players. The cube and the maze too.

## Tests
`Features.DioramaModule.Editor.Tests`: the glide in, the prefab (the toy look is off, it can be aimed at).
The moat: the seam's two views match, where the crate fits and how it falls, no empty fields, the rope is refused.
The cube: the crystal takes exactly the rolls asked for, a roll ends at the gate across the edge, the cube passes under the
raft. `DioramaLevelGuardTests` runs for the moat, the cube and the maze.
The maze: every cell can be reached, the same seed gives the same maze.
