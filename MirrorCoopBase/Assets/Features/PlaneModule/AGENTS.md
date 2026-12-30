# PlaneModule

The player's plane, a prototype since 2026-12-27: **C** (`Ability3`) calls a plane
that flies up from behind and pulls the player in by a rope, **C** or **Q** (`Release`) lets them jump out; in it the **left mouse button** (`Fire`) is the machine gun and
the **right one** (`HandHold`), held, the rockets, **Shift** (`Sprint`), held, the boost. There are three planes, bought in the shop
one after the other (see "The planes"), and upgrades for them (see "The skill and its upgrades"). No tutorial step yet.

## The planes (since 2026-12-28)
`PlaneConfiguration.Models`, from the worst to the best (`PlaneModel`: the upgrade that buys it, the vehicle prefab, its flight, its
wing health, whether rockets hang under it, its ram). The best one the player has bought comes for them (`PlaneModelChoice`); the ride's
one is synced in `PlaneRide.Model`, so every peer builds the same. Bought upgrades go for every plane.

| Plane | Opens with | Price | Speed / boost, m/s | Turn, degrees a second | Wing health | Rockets |
|---|---|---|---|---|---|---|
| Junk (`JunkPlane.prefab`, `PlaneJunkUpgrade`) | blueprint 1 | 150 | 30 / 40 | 60 | 45 | none |
| Emerald (`EmeraldZeroPlane.prefab`, `PlaneEmeraldUpgrade`) | blueprint 2, after the junk one | 350 | 40 / 60 | 75 | 100 | as many as bought |
| Space ship (`SpaceShip.prefab`, `PlaneSpaceShipUpgrade`) | blueprint 3, after the emerald one | 800 | 50 / 80 | 85 | armoured, wings do not wear | as many as bought |

- `JunkPlane` and `JunkPlaneWreck` are prefab variants of the emerald ones: rusty, patched materials (`JunkPlaneSurface`; the left wing and
  the rudder wear `JunkPlaneWing`, as if from another plane) and `EngineSmoke`, always on. A new material needs its pair in `Dissolve`.
- The pieces a plane leaves when it blows up are its own (`PlaneVehicle._wreck`).
- A new plane: a prefab, an upgrade with the values 0 / 1 (in the upgrade catalog and in `Not Counted` of the yellow plane's calls),
  an entry in `Models`, a node in `ShopTree_Plane`.
- **The space ship is the artist's Sparrow IV** (`Assets/Global/Packages/PLX/SparrowIV`: prefab, meshes, textures and shaders; the
  prefab and `ReadyMesh` are only the source, the game uses the textures). Its 40-odd parts are combined into `Models/SpaceShip`: a body, a canopy
  (its origin is the hinge), two wings with the engine pods, four wreck pieces. UV2 and UV3 hold the colours and the surface's
  number: never regenerate them. A changed pack: combine the same parts again. `SpaceShip.prefab` is a variant of the emerald one with `Look/Ship`
  replaced; no propeller and no flaps, four exhausts.
  `SpaceShipHull.shader` / `SpaceShipGlass.shader` are the pack's look with the dissolve, so each material is its own pair; the
  hull also writes the depth and casts a shadow. The pack's own shader does not: the haze was drawn over the hull and it looked see-through.

## The skill and its upgrades
- A ride lasts as long as `PlaneTimeUpgrade` says, counted from the cabin; then the server ends it like the leave key
  (`PlaneRideRule`). However it ended, the next call waits `Cooldown Seconds` (30 s). Both are in the synced `PlaneRide`.
- Upgrades (UpgradeModule, each player's own; the shop's Plane tab, hidden until the crew finds the first blueprint, see DioramaModule; the levels open with the crew's experience, the shop levels in brackets; prices are placeholders):
  | Upgrade | Values by level, the first one is free |
  |---|---|
  | `PlaneTimeUpgrade` | 20 / 30 / 45 / 60 s in the cabin (6, 9, 12) |
  | `PlaneRocketsUpgrade` | 0 / 2 / 4 / 6 rockets under the wings (8, 11, 14; the rockets wait for the emerald plane) |
  | `PlaneRocketPowerUpgrade` | 300 / 600 / 1000 / 1600 damage to a rock (9, 11, 13) |
  | `PlaneRocketReloadUpgrade` | 4 / 2.5 / 1.5 s until another rocket hangs in the place of a launched one (10, 12) |
  | `PlaneBoostUpgrade` | 1.5 / 3 / 5 / 8 s of boost (7, 10, 13); was 0 / 2 / 4 / 7: every plane boosts from the start, the junk one weaker |
- `PlaneBoostTank` (the pilot's peer only): held, the boost runs down; let go, it stays 0.6 s and comes back at 0.35 s a second;
  run dry, it has to be let go first. Every ride starts with a full one.
- `LocalPlaneSkill` feeds `LocalPlaneSkillModel` (the HUD) and `PlaneHints` (the keys of what the plane has, instead of the drift's).
- HUD: `PlaneSkillView` in `GameHudWindow.prefab` is an `AbilitySlotView` last in the row of the abilities (`Abilities/Content`), shown once a plane is bought, with a `HudLine` of the boost
  above it: the time left in the plane, then the cooldown. It stays while the ride locks the actions; the abilities leave the row then, so it moves to its left end.

## How it works
| Part | What it does |
|---|---|
| `LocalPlaneInput` | the keys; ignored while the controls or actions are blocked, seated or knocked down |
| `PlayerPlane` | the network path, on `DummyPlayer`: `CmdBoard` / `CmdLeave`, the synced `PlaneRide`, the pose stream |
| `PlaneApproach` | the plane's way to the player by time alone, the same on every peer; `PlanePassage` picks where it meets them |
| `PlanePilot` | the player on one ride: pulled in, sitting, jumping out |
| `PlanePilotFigure` | the hero seen meanwhile: a bare model with whole clips (`PlanePilotAnimator`), dressed and posed like the body, both arms stretched to the rope |
| `PlaneBoardingRope` | the drawn rope of the pull; it holds nothing |
| `PlaneControlLock` | movement, look and actions off from the key to the cabin and in the jump |
| `PlaneSeat` | holds the player's own body, asleep and hidden, where the figure is |
| `PlaneVehicle` | the plane's prefab: rigidbody, seat, view anchor, propellers |
| `PlaneFlight` | the turning alone, no scene: the nose goes after the view, the plane banks into the turn |
| `PlaneCopyMotion` | another player's plane, shown from the poses its pilot sends |
| `PlaneArms` | the plane's machine gun as an `IWeapon` and its rocket rack; both aim at the crosshair's point |
| `PlaneRockets` | the rockets' own network path, on `DummyPlayer` |
| `PlaneRocketRack` | the rockets hanging under the wings, launched in turn left and right |
| `PlaneRocketBlast` | the server's damage of a rocket to the dive's rocks |
| `LocalPlaneView` | the pilot's camera (CameraModule's ship view with the plane's own distance) and the action lock |

- The plane always flies forward at `Speed` (40 m/s); the mouse turns the view and the plane turns after it.
- The pilot's peer flies the plane. Every peer makes its own plane from `PlaneRide`; it is not a network object.
- **A / D** (`Movement`, left / right) held: a barrel roll that side (`PlaneRoll`, 400 degrees a second) on top of the bank; the
  course stays. The spin builds up along a curve over 0.9 s (`Roll Speed Up`). Let go in a fast spin, the plane finishes the
  round and eases out upright; after a short press it eases back.
- The view takes its pitch and yaw from the mouse and leans a little into the turn (`PlaneViewLean`: 19 degrees to the side of a
  held roll, 35 % of the bank in a turn, 25 degrees at most); it never goes round with the plane. It goes over the top (`OverTheTopLook` in
  CameraModule): pull the mouse on and the plane flies a loop, upside down with the view (`PlaneFlight` carries its up along
  with the nose). A view pulled over half a turn ahead does not turn the plane back (`PlaneLoopLead`). Half a loop leaves
  both upside down; nothing rights them but the mouse.
- **Getting in** (3.25 s, `Boarding` in the configuration, `PlaneBoardingMotion`): the controls go off with the key (back after
  1.5 s if the server refuses). The plane always comes from below along the camera's direction (`PlanePassage`): right under a
  floating player; with a floor under them it climbs out ahead, at the nearest free place. No nearer than `Climb Nearest` 15 m
  (was 6): the tail reaches 10 m back from the plane's middle and went through the player at 6 to 12 m. The player keeps their pose and
  turn until the rope pulls (the figure begins with the body's own hips, `RotationWithHips`); then they fly stretched along it,
  swing the feet forward, land on the plane's back at the edge of the cabin (`StandPoint`), stand there for 0.5 s and hop in.
  The view stays still on the key: the capsule takes over the shift the flying eye had (`RagdollEyeSteadier.Shift`; without it the
  camera jumped up by 0.9 m in space) and loses it during the pull; a walking player slides to a stop over 0.12 s.
  Every clip eases out of the pose last shown (`PlanePilotFigure.KeepShown`): the animator writes over the bones before each step, so
  a blend that read them back began in the wrong pose and snapped.
  The figure takes over all of the body it replaces: the turns and the places of the bones (the physical head sits up to 0.15 m off
  the model's neck) and how fast they turn (`ShownBodyMotion`, `BoneTurn`), so nothing jumps or freezes on the key. On the rope it
  turns after the rope from where it is turned now; a blend from the start turned it by 54-86 degrees in one frame.
  At the take-off `PlaneTakeOffEase` hides the frame or two in which the interpolated body stands still.
  The camera stays with the player until the hop. On its way in the plane goes through things.
- **Jumping out** (2.05 s, `PlaneJumpMotion`): the whole clip, which holds a rail and climbs over it, is played on the plane:
  `Climb Out Offset` puts the clip's rail on the edge of the cabin (measured: the hands are 0.4 m left of and 0.22 m above the
  hips). A change of the plane's size or `Seat` needs a new offset. The player leaves the plane only at 1.5 s, past its side, and
  loses its speed over 0.8 s. Something in the way ends the jump early, but only then: before that the player goes
  through things (the plane does not, see "What it flies into"). The body wakes in the figure's last pose (`AnimatedPoseSampler.TakeOver`), but from a standstill: for 0.3 s the
  figure stays in sight and eases into it (`PlaneBodyReturn`), and the view flies on with it (`RagdollEyeSteadier.GlideOn`).
- The camera only moves over on the exit and does not turn: the player's own look follows the plane's view
  (`CameraLookDriver`), and `ShipCamera` blends with `IgnoreTarget`; without it Cinemachine turned the view by 50 degrees and back.
- **The canopy** (`PlaneCanopy`, only the space ship has one; `PlaneVehicle.Canopy` is null for the others): it swings up on its front
  hinge from `Canopy Lead Seconds` 0.3 s before the rope pulls, closes over 0.45 s once the player sits, and is thrown open in 0.2 s
  as they climb out; the empty ship flies on with it open. Every peer moves it by itself from the ride's phase, nothing is sent.
  The emerald plane's `EZ_Canopy` is off: the hero's head does not fit under it.
- On leaving, the player keeps `Exit Speed Share` of its speed.
- A death, a faint or a move of the player by the server (respawn, map change) ends the ride.
- A player who joins gets `PlaneRide` and sees the plane jump to its pilot's next pose. A ride is not restored after a reconnect.
- A seated player counts as held, so there is air in the plane.
- **Towing**: the other players' ropes hook the plane anywhere and hold its tail (`RopeHandle` of GrappleModule: a rope reels in to
  10 m at 8 m/s). Any number of them; they do not slow it down. A player stuck behind a rock tears the rope off
  once it stretches 25 m. Once the pilot leaves, the ropes let go and the towed fly on by
  their speed.
## The yellow plane (`Scripts/Yellow`, since 2026-12-28)
It flies past the shop, takes whoever rides it to the island with the cartridge, circles there until they are ready and flies them back.
- **The first time it is only seen (`YellowPlaneIntro`, since 2026-12-29):** 50 m/s, straight, 75 m from the middle of the platform and 15 m or more above it, along the free line of 12 headings
  by 3 heights. Its colliders are off, so no rope hooks it. It brings nothing but the note (below). It comes at 30 % (`Yellow Calls` → `Intro Share`), long before the first cartridge, as a promise (since 2026-12-29; was: 25 s before it); the flight for the crew is never sooner than 25 s after it (`After Intro Seconds`).
- **The island is not there before that second flight (`YellowPlaneIsland`, on `CartridgeIsland`; since 2026-12-29, was: from the start):** synced `_isThere`. Its plain parts are switched off,
  of its network objects (television, telescopes) only renderers, colliders and lights. The flight waits until no living player is within 200 m of the island (`Island Clear Within`), so
  nobody sees it appear; the debug button does not wait. It stays for the rest of the run and is there in a continued one. A new part of the island goes into its lists.
- **It comes by itself (`YellowPlaneCalls`, server, on the prefab; since 2026-12-28, was: the debug button only):** by how far the most upgraded player online is
  (`UpgradeProgress.ShareOf`, UpgradeModule: bought levels out of all levels of their own upgrades, every level the same). At 50 %, 70 % and 90 %
  (since 2026-12-29, was 30 / 55 / 80 %: the junk plane is for the dive's fourth sector, the emerald one for the fifth, the space ship for the end)
  (`Yellow Calls` → `Shares`) it brings the next of three cartridges (DioramaModule: a game each) to the island and flies past. Not counted: what the crew
  buys together, and the plane's own upgrades (`Not Counted`; they wait for a blueprint). 34 levels count now. In the runs up to 2026-12-24 (24-50 min) 30 % came after 12-34 min,
  the best player ended at 34-53 %: 80 % has never been reached.
- While the cartridge is still on the island it comes again 60 s (was 120) after it was gone (`Again Seconds`). The next cartridge waits until the one before has been
  taken from the island. It comes only while a living player is within 60 m of the shop (`Seen Within`), so that somebody sees it.
- The debug window's Flight → "Yellow plane: fly past" (host) does the same at once, whatever is bought: first the flight with the note, pressed again the one for the crew.
- Blueprint 3 opens the space ship.
- `YellowPlane` is a network object in `DiveScene`, standing on the shop's platform; only its child `Plane` moves. The one synced
  value is `YellowPlanePass` (start time, its pace, the points its way bends after, how many of the last ones are a circle flown on and on), every peer builds the same `YellowPlaneRoute` and puts its own plane where the time says, so a late joiner sees it too.
- **It is a carrier the players stand on (`ICarrier`):** moved each physics step by a smoothed server clock. The rope takes whoever
  hooks it onto its top (`RopeTop` on `Plane`: the wing, the back up to the tail, the nose up to the propeller; see
  [GrappleModule](../GrappleModule/AGENTS.md)). `Holds` is false: only the rope keeps a player on it. It leans at most 12 degrees and
  sways 3 (was 45 and 7), so that one can stand. Gone, it gives its riders its speed.
- Numbers: `Yellow` in the configuration (`YellowPlaneSettings`): 13 m/s, 24 m from the middle of the platform, 10 m above it (4 m
  is among props and the platform's rocks), 160 m before.
- **With somebody on it it hurries (`YellowPlanePace`, `YellowPlaneBoarding`, since 2026-12-29):** once somebody has hooked it and it is 30 m past the platform (until then the others can hook it too)
  it goes up to 40 m/s at 7 m/s², and is slow again 30 m before the circle; the same on the way back. With nobody on it it dissolves 90 m past the platform and comes again.
- **It flies around things (`YellowPlaneCourse`, server, when the flight begins):** a grid of places across the straight line, slice
  after slice, the cheapest way through it: free first (12.5 m to its middle), then with room (16 m), then near the clear line; near the platform (30 m to
  either side) and on the last 20 m it is held to its place, so the ropes reach. About 30 ms a way (a frame each). The way does not change in flight: a rock moved into it later is flown through.
  What is in the way comes from `YellowPlaneObstacles`: colliders and **the far rocks, which are only data (`DiveFarRockModel`)**;
  asking the physics alone it flew through nearly all of them. Its own colliders do not count: it looks for the way back while it circles.
- **It circles the cartridge's island (`YellowPlaneCircle`; since 2026-12-28, was: gone there, a new flight came for the players):** `CartridgeIsland` in
  `DiveScene`, `_island` on `YellowPlane`; 31 m from its middle (`Arrive Distance`), 3 m under it (`Circle Height`), a round in 15 s. The way in ends on the circle
  (`YellowPlaneLine`: straight past the platform, 30 m on, then one bend). The same plane then leaves it: the new pass begins with the round it flies, so it goes on
  where it is on every peer, and 3 to 4 points of 16 further on (about 1 s each; was 5 to 21) it turns off to the shop, from nearly anywhere on the circle: before, it
  flew on until it headed for the shop anyway, up to 19 s with everybody already on it, which looked as if it did not leave.
- **When it leaves (`YellowPlaneStay`, server, on the prefab; the rule is `YellowPlaneStayRule`):** it waits until the cartridge is taken (`YellowPlaneCalls.IsCartridgeOnIsland`), then
  until all living players within 45 m of the island (`Crew Distance`) stand on it; with some of them still on the island it leaves 10 s after (`Others Wait Seconds`). With nobody
  there it leaves after 5 s (`Empty Wait Seconds`). Whoever is left on the island with no plane in the air is fetched: 5 s later (`Come Back Seconds`) it comes straight
  to the island, some 12 s, and circles again.
- **It ends beside the shop's platform:** 31 m from its middle, 8 m under it (`Arrive Height`), 10 m past that (`Gone After`), and dissolves: the platform's edge is in the
  rope's reach for some 2.5 s before.
- **Which way (`YellowPlaneCourse.Search`):** its starts (`YellowPlaneStart`: 12 headings past the shop, `Pass Side` 180 +- 65 degrees; 12 straight to the island; or the circle's
  points, the soonest first, but not where it flies straight away from the shop, over 150 degrees off) times 6 places round the goal, those with the fewest things in the way at both ends first (off the circle: the soonest point before that); one way is laid a frame, up to
  12, until a good one. So it sets off, or leaves its circle, some frames after it is sent.
- **The shop is crowded:** round its platform hardly a place is free for the wings, so two `DiveClearSpace`s of `DiveScene` (`YellowPlaneArrivalClearSpace`, `...End`,
  17 m each) keep the field off the end of the way back, before the shop. Without them it ended 39-55 m away, out of the first rope's reach (35 m).
- **It must fly lower than the floor of the island and the shop.** From there the rope brings the player round the edge (`GrappleVault`), which brakes them, and they
  stop some 8 m from the middle. From 5 m above, the rope swung them over the floor at 28 m/s and off the far side.
- The ropes hold it by a `RopeHandle` on its own network object, which is its own rider while it flies (GrappleModule). At the end it
  dissolves and the ropes let go.
- There is air on it and around it (`Air`, OxygenModule's `AirZone`). The island has air too; the way back to the shop is 340 m, too far for the first tank (20 s): the plane takes the players back.
- **It leaves a note on its first flight (`Scripts/Yellow/Note`, since 2026-12-28):** an airmail envelope flies off the plane as it moves away from the platform
  (`YellowPlanePassWatch`) and hangs in space at the place of `YellowPlaneNote` in `DiveScene`, (2.8, 2.2, -16), some 6 m off the edge, so it can be taken from the platform
  too. The green ring marks it within 60 m. It flies to a player within 8 m by itself and opens `YellowPlaneNoteWindow`: a drawing, no words (rope on the plane, it takes
  you to the cartridge); a click, the cross or Esc closes it. **Every player reads their own:** the others still see it and take it themselves; only the drop is
  synced (`YellowPlaneNoteDrop`), so who joins later finds it hanging, and who rejoins takes it again. One drop a run.
  Read and closed, it hangs under the shop's counter for that player (`Hung`, since 2026-12-29); E opens it again (`YellowPlaneHungNote`, hint `ReadNote`), nothing is sent.
  Not in a save: in a run continued after the first cartridge was offered there is no note.
  The pictures are in `GameResources/Textures`; the window opens through `YellowPlaneNoteWindowModel` and `YellowPlaneNoteWindowSystem` (bound in `PlaneModuleInstaller`).
- Look: "North Mail" of the AircraftRetro01 pack (`Global/Packages/PLX/AircraftRetro01`: the model and its textures; the pack's own
  installer is not used), 1.6 times larger like the other props, with the shader `RetroAircraft` (palette and prints, dissolves by
  itself; it needs its own `DepthNormals` and `DepthOnly` passes, without them the haze is drawn over the plane and it looks see-through: in the configuration's dissolve list its materials are paired with themselves).
- Trails off the wing tips all the way (`YellowPlaneTrails`, as on the emerald plane); its smoke is gone (2026-12-29).
- Sound: `passing_ship`, a stand-in until the motor has one of its own.
- Checked on the host: passed, hooked from the platform at 20-30 m, landed on, walked to every edge, jumped off, hooked again in the air, ridden to the end; 12 ways measured: one came within 10 m of something, the others did not. Not checked: a client.

## What it flies into
The pilot's peer finds the hits (`PlaneVehicle.Touched`), `PlaneDamage` (on `DummyPlayer`) sorts them by `PlaneHitRule` and tells the
server. Numbers: `Damage` in the configuration (`PlaneDamageSettings`).
- **A small rock** (up to 6 m; an unbreakable rock or prop up to 3.5 m): the plane goes on through it at full speed. The rock breaks
  whole (`DiveAsteroidHealth.ServerDamage`), an unbreakable one is shoved aside. The wing on that side loses 9 of its health (100, the junk plane's 45) a
  metre of the rock (`PlaneWingHealth`, server only; the share that is gone is synced in `PlaneWingLoss` and shown only as smoke: from 35 % on the wing
  smokes, thicker the more it is worn); the pieces do no more damage for 0.3 s.
- **Something big** (a bigger rock or prop, the planet's remains, a platform) flown straight into (12 m/s or more toward the surface):
  hit with the fuselage, the plane blows up and the pilot dies (`DamageType.Crash`); hit with a wing, that wing comes off at
  once. Slower than that the plane scrapes along. Players, items and other planes are only bumped into.
- **An armoured plane rams (`PlaneRam` on `DummyPlayer`, `PlaneRamRule`, `Ram` of its `PlaneModel`; only the space ship, since 2026-12-28).** Its wings do not wear and
  nothing it flies into kills the pilot. A hit takes 600 off a rock at the usual speed and 7500 at the full speed of a boost, in between by the speed. A rock with no more
  health than that breaks and the ship flies on through it; any other one keeps the damage and a crack, and the ship slides along it.
  Unbreakable rocks and props up to 16 m are knocked away (below), platforms and the planet's remains are slid along; slower than 12 m/s toward the surface a touch does no damage. A small rock always breaks. The pilot's peer decides by the
  rock's synced health, the server takes the health off. Left empty, the ship follows the usual rules and blows up on something big.
- **The slide (`PlaneSlide`, `Slide` in the ram's settings; was a bounce back, in which a ship held against a rock stuck to it and did no damage).** The ship goes along the
  surface, to the side it was already going to and a little off it, while it touches and 0.5 s after; the nose swings there at 360 degrees a second, the view leads it along
  the surface only at 90, then the usual turn starts anew. A graze keeps the speed, a hit straight on leaves 0.6 of it, never less than 30 m/s. Held at the middle of a rock the
  ship goes round and comes back for the next hit by itself. `PlaneContact.IsNew` is false while it keeps touching: only the slide listens to those.
- **It knocks loose things out of its way (`PlaneKnock`, `Knock` in the ram's settings, 2026-12-28; before, it slid along them):** every grey rock and prop (submarine, bus,
  fridge). The thing flies ahead at 1.25 of the plane's speed and to its side at 0.5, tumbling, with sparks and the break's shake; the plane keeps its speed and does not touch
  it for 1 s (`PlaneVehicle.SetTouches`). The pilot's peer decides; on a client it shows the push at once (`DiveRockSync.ShowPushed`) and the server starts the thing as far on
  as the message was late (`DiveAsteroid.ServerPush`). Two players not checked.
- **Rocks it went through are solid to it again once they are gone** (`PlanePassedRocks`, since 2026-12-30): their colliders come back with other rocks (DiveModule, "Many rocks breaking at once").
- **Rocks it breaks do not hold it up:** `PlaneRam` sweeps two physics steps ahead and breaks them before the touch (touched first, the physics stopped the ship for a frame).
  A big rock falls apart into more rocks in its way, up to 15 breaks a second: the screen shakes once, and not again until nothing broke for 0.6 s; small rocks do not shake it.
- **A pilot who pressed the leave key in time lives.** From the key on nobody steers the plane, but it stays a physical body
  (`EmptyPlane`, on `DummyPlayer`): the server flies it and sorts its hits by the same rules. Flown straight into something big it blows
  up, having hit nothing it blows up by itself `Fly Away Seconds` (4 s) after the key; its wings fly off. A pilot still climbing
  out then is thrown back with `Blown Off Share` of its speed and lives. The other peers fly their own planes without
  collisions; after a bump they follow the server's poses. A new call blows up the player's last plane if it still flies.
- **Without a wing** (`PlaneWingLoss`, synced for the ride) the plane rolls over to the lost side while its nose pulls up
  (`PlaneSpiral`): a corkscrew nobody steers. The view gets behind the plane and turns with it, the mouse is locked
  (`LocalPlaneView.FixTo`, `PlaneViewHold`), so on the screen the plane is still and the world goes round. The guns still work;
  the rocket went with its wing. It does not last: `Wing Loss Burst Seconds` (6 s) after the first wing came off it blows up by
  itself with three pops as a warning, and a pilot still in it dies (`PlaneWingLoss.BurstTime`, server; once the pilot has pressed the
  leave key the empty plane's own 4 s count). On the jump the plane spins on with the pilot climbing out of it, and the
  camera glides in to the left of the cabin and stays there, fixed to the plane (`PlaneExitShot`; its place is each plane's own `Exit Shot`).
  The space ship shows this shot on every exit (`Is Always Shown`, 2026-12-28): its hull is so big that the player's own camera lay on it and hid the pilot.
  From the push-off it flies on beside the player and comes level while the plane passes it (`PlaneJumpShot`, 1.2 s, a little
  longer than the jump); then it goes over to the player's own view.
- After an explosion the wings keep the whole speed of the plane and lose only a tenth of it a second (`Burst Speed Share`,
  `Burst Slow Down`); a wing lost in flight slows down faster and falls behind. A wing bounces off what is in its way
  (`PlaneDebrisMotion`).
- **Blowing up** (`PlaneVehicle.ShowBurst`, every peer; numbers: `Burst` in the configuration, `PlaneBurstSettings`): the fuselage comes
  apart into four pieces (`PlaneWreck`, `EmeraldZeroWreck.fbx`, cut in Blender) that fly on with the wings, and the fire (`PlaneBlast`)
  flies on slower among them, with burning shards. For the first 0.35 s all of it runs slowed down (`PlaneBurstPace`): only the
  picture, the game's time is never touched. The explosion itself (`PlaneCrashExplosion`: wave, shake, sound) has no look of its own.
  An empty plane whose time runs out gives three small pops along the fuselage first (`PlanePops`, `PlanePop.prefab`).
- **Shake:** the far view's camera has no noise, so `PlaneViewShake` shows the common screen shake there (roll and jolts, the
  player's shake setting counts). A lost wing shakes its pilot's view (`Wing Loss Shake`).
- A lost wing leaves smoke (`PlaneSmoke`, `GameResources/Prefabs/PlaneSmoke.prefab`, the explosion's blobs): out of the stub on the
  plane until it blows up; what is in the air then thins out by itself. The torn off wing itself does not smoke.
- A torn off piece (`PlaneDebris`, on the wings and on the pieces of the fuselage) is only seen, each peer has its own: it tumbles away weightless and dissolves, gone after 5 s (was 8). It has no
  collider, so it is not one of the ship's overboard items.
- The wings are pieces of their own: `GameResources/Models/EmeraldZeroParts.fbx`, cut in Blender from the pack's model 1.3 m from the
  middle along a torn line; the stubs stay on the fuselage. The torn faces are the second material, `PlaneTorn`.

## How the flight feels
- **Boost:** `Sprint` (Shift) held: 40 -> 60 m/s in 0.7 s, back in 1.1 s, turns at 80 % of the usual rate, no limit; not in
  the corkscrew. The pilot's peer flies it, every peer reads `PlaneFlightSettings.BoostShareAt` from the speed, nothing
  more is sent. The view widens by 18 degrees (was 12; `CameraFieldOfViewModel.VehicleWidening`), stands 4 m farther back and
  shakes all the while (`Boost Shake` 2.2, `PlaneViewShake.Hold`; the player's shake setting counts, the aim is not moved by it).
- **Camera with a weight** (`PlaneViewFollow`, `View Follow` numbers): left behind the plane's changes of course and speed, so
  the plane goes to the side it turns to; off while the view is fixed.
- **No steps in the view:** the flight goes in physics steps (50 a second), the picture does not. What the camera goes by takes
  `PlaneVehicle.ShownVelocity` and `Bank`, which are between the last two steps, not the body's own velocity.
- **The turn has a weight:** the nose's turn goes over to another side at `_turnChangePerSecond` (600 degrees a second per
  second), was at once; the bank starts and ends softly.
- `PlaneFlightLook` on the plane, every peer, from the plane's own rotation (`PlaneTurnRate`): **flaps** (`PlaneFlap`:
  ailerons, elevators, rudder, each on a hinge object; the ailerons are children of their wings and leave with them),
  **wing tip trails** (`PlaneTrail`) from the very tips in hard turns, rolls and a boost. Only for the pilot:
  fine dust hanging in space. **Exhaust flames** in a boost, on every peer. No streaks around the view (the user took them out).
- **Close pass** (`PlaneNearMiss`, the pilot's peer, `Near Miss` numbers): solid things within 7 m of the hull shake the
  view a little and give off dust.
- `EmeraldZeroParts.fbx` is cut from the pack's model. After another cut compare it with the pack's: faces turned inside out
  are not drawn and look like holes, and the colours and normals at the cuts have to be taken from the pack's model.

- **Engine sound** (`PlaneEngineSound` on each plane's prefab, every peer, since 2026-12-28): its loop sounds from the plane from the call
  until it blows up, at half of its event's volume (`Volume` 0.5, was 1); at the usual speed it is 5 semitones lower than made (`Cruise Semitones` -5; x0.75), in a boost it climbs to the pitch it was made at (`Boost Semitones` 0; was 0 -> +5) over 1 s (`Pitch Seconds`) and comes back
  the same way, by `PlaneFlightLook.BoostShare`. The junk and emerald planes: `plane_loop`; the space ship: `spaceship_loop`.

## Dissolve
The called plane appears and its torn off wings go away through `PlaneDissolve`: holes with a glowing edge (`Dissolve Lit`, `Dissolve.hlsl`,
a copy of the pipeline's Lit like `ViewFadeLit`). Numbers: `Dissolve` in the configuration. It takes 0.5 s from the call, behind
the player's back: the plane comes into their view (about 0.7 s) already whole, only the crew sees it appear. The dissolving materials (`Materials/Dissolve`) are worn only meanwhile; every material
of the plane needs its own there and in the list (`PlaneDissolveTests`): change a material, change its copy too. The colour, the size
of the holes and the width of the edge are on those copies.

## Weapons
- **Machine gun**: `PlayerPlane` gives `PlaneArms` to `WeaponHolderSync` on every peer (`Equip` / `Unequip`), which fires it like any
  weapon. Two guns on the nose shoot in turn (`PlaneGunFeel` moves the minigun's muzzle between them). Catalog entry
  `plane-machine-gun`: 20 shots/s, 15 damage, 400 m, thin tracers (0.07 m). It has no sound: the game has no machine gun event yet.
- **Rockets**: the holder keeps one weapon at a time, so they have their own commands. The pilot's peer launches a copy at once,
  the server the real one; ids have the top bit set, so they never meet `WeaponHolderSync`'s. 160 m/s (the hand launcher's: 28),
  2.5 a second while loaded ones hang there (`PlaneRocketRack.IsLoaded`).
- An explosion only throws rocks, so the server listens to `ServerExploded` for the plane's own preset and damages the rocks whose
  surface is within `Rock Radius` (9 m): the bought damage at the surface, less farther off. Its look is `PlaneRocketBlast`, a smaller copy of the large air explosion without
  the screen-wide flares and with short smoke, so the pilot sees where they fly. No other weapon may use `PlaneRocketExplosion`.
- Shots go at what the crosshair is on (`PlaneCrosshairAim`), at most 25 degrees off the nose (`PlaneAimRule`).

## Data
- `PlaneConfiguration_Default`: the vehicle, the flight, the rockets, the aim, getting in and out, the view, the network.
- `GameResources/Prefabs/EmeraldZeroPlane`: the root is scaled by 1.76, like the hero's model (16 x 21 m; was 9 x 12 until later on 2026-12-27; `ViewAnchor` is scaled back, so the view's numbers stay metres), simple colliders
  (body, stubs, each wing, tail), no LODs. It replaced the first plane (NorthMail) on 2026-12-27.
- `GameResources/Materials`: URP Lit, opaque and glass. `GameResources/Weapons`: the gun, its feel, the rocket, its blast.
- The model and textures are in `Assets/Global/Packages/PLX/EmeraldZero` (the pack's editor installer is left out).

## Tests and limits
- `PlaneRamTests`: what an armoured plane does to a rock and that only the last plane is armoured; `PlaneSlideTests`: the way along a surface. Checked on the host: a 1200 rock broke at the
  second hit, a 7000 one broke in a boost, 24 rocks broke in a row with no hold-up, looking straight at a 3000 rock and at the shop's platform for 5-8 s it never went slower than 30 m/s, the pilot lived. Not checked: a client.
- `PlaneFlightTests` (`Features.PlaneModule.Editor.Tests`): the turn and the bank;
  `PlaneApproachTests`: the way in;
  `PlaneDamageTests`: what a hit does, the wings' health, the corkscrew, the view going over to the plane;
  `PlaneSkillTests`: the boost, the time and the cooldown, the hints, the planes (each better than the one before, the best bought one comes), the first levels, a place for every rocket;
  `PlaneRollTests`: the spin and the return; `PlaneViewLeanTests`: the view's lean; `PlaneArmsRuleTests`: the aim's limit and the blast's damage by distance.
- Checked in Play mode on the host only: getting in, a 90 degree turn, a crash into a rock, leaving, the gun and the rockets breaking rocks. The skill (2026-12-27, host): not callable before it is bought, buying it at the kiosk (the click sent by code), 20 s of the first level and the jump at the end, the cooldown, six rockets, the boost running down and coming back, the shop tab. The two planes (2026-12-28, host): each refused before its blueprint, bought for its price, flown at its speed and boost. Not checked with two players.
- A rejoined player can call the plane at once: the cooldown lives on the player object, not in a per-player model.
