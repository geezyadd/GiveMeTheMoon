# GiveMeTheMoon — project context

Read before any task in this repository: humans, Claude and worker agents.

**Where things are described.** This file holds what every task needs: the game, milestones, tech, rules and the module
map. Each module's details (key places, status, known limits, tests) live in its own `AGENTS.md` in the module folder
(`MirrorCoopBase/Assets/Features/<Module>/AGENTS.md`), the loop tests in
`MirrorCoopBase/Assets/Tests/PlayMode/LoopSmoke/AGENTS.md` and `MirrorCoopBase/Assets/Tests/Coop/AGENTS.md`. **Rule: a
module's description lives in its own AGENTS.md.** Change it there, not here; add a line to the module map below only
for a new module. Before working on a module, read its file.

## The game
A co-op **friendslop** in the vein of YAPYAP and Lethal Company. A crew of players flies a platform-ship from
station to station and upgrades the ship with modules along the way.

### Core loop (current focus)
1. Start at the first station with base money, enough for the simplest upgrades.
2. **Management phase.** Players buy modules at the station's shop kiosk (aim + **E**; bought items appear on its delivery pad) and install them in ship slots: engines,
   propeller, radar, more later. The helm is always on the ship (see below). The balance is shared by the crew.
3. **Flight phase.** The ship flies to the next station while players stand and walk on the deck.
4. Arrival at the next station: new purchases and upgrades, then the loop repeats.

Intent: in flight the ship stays almost still and the world moves past it, so players on deck get less jitter. This
is not final yet and needs evaluation. How the flight works in code now:
[ShipModule](MirrorCoopBase/Assets/Features/ShipModule/AGENTS.md).

## Loop status (2026-10-11)
The loop runs from start to end, but it does not match the design yet:
- a crew that does not steer to the destination can fly forever: the autopilot only keeps the heading and there is no
  timeout;
- the run has no goal: it ends only when the whole crew is dead or the hull is destroyed (`PlayerLifeSystem` →
  lobby);
- players can join or come back in the lobby, at any moment of a dive, or while the ship stands at a station (`Build`); in the ship's flight, in a wreck,
  while the map changes and with a full crew they are turned away with a reason the menu shows (see "Player data and
  rejoin");
- sound: everything from before was removed on 2026-10-27; since 2026-11-27 sound comes back through FMOD and
  [AudioModule](MirrorCoopBase/Assets/Features/AudioModule/AGENTS.md), one-shots so far (explosions, hand weapon shots and hits, picking up a hand weapon); the only VFX are the weapons', the rock break and the rock impact
  effects.

The per-module status (modules, slots, station drops, stats and hull in
[ShipModule](MirrorCoopBase/Assets/Features/ShipModule/AGENTS.md); income in
[ShopModule](MirrorCoopBase/Assets/Features/ShopModule/AGENTS.md); breakdowns and breaches in
[ShipDamageModule](MirrorCoopBase/Assets/Features/ShipDamageModule/AGENTS.md)) and the known limits are in the module
files.

M1 priorities are in `Docs/ROADMAP.md`.

### Main principle
**The game must be smooth and pleasant.** Every action should feel good and satisfying: walking on the deck, picking
up and installing a module, takeoff, landing, buying. No jitter, no jerks, no falling through. The platform underfoot
is the core mechanic and has to work perfectly.

### Upgrade logic (game design)
An upgrade should obviously answer a problem the player sees in flight:
- bugs and enemies get in the way → guns;
- unclear where to fly → a better radar;
- flights take too long → engines and rocket launchers;
- not enough fuel or cargo capacity → tanks or cargo modules.

The player sees the problem, opens the shop and knows what to buy. The shop shows module stats so the choice is
informed.

## Milestones
| Milestone | Goal |
|---|---|
| **M1. Boring but perfect loop** (now) | station → buy → install → flight → next station; everything works bug-free and feels good, in co-op too |
| M2. Economy and meaningful upgrades | income, prices, module stats really affect flight (speed, fuel, cargo, armor) |
| M3. Eventful flight | rocks to dodge, enemies, events; flights rarely repeat |
| M4. Content | more modules, stations, events, variety |

We are doing **M1** now. Do not add M3 or M4 features, but keep the architecture extensible: a new module, stat,
obstacle or event should be added through data (ScriptableObject catalogs), not through new `switch` statements on
types.

## Tech
- Unity 6 (6000.0.67f1), project in `MirrorCoopBase/`.
- Networking: **Mirror**, host and clients. The server is authoritative: money, module installation, flight.
- DI: **Zenject**. Installers are in `Assets/Features/GameCoreModule/Scripts/Installers/`, configs come from
  Addressables (`ConfigurationInstaller`).
- UI: in-house MVP (`Assets/Features/MvpModule/`): `WindowBehaviour`, `ViewBehaviour`,
  `PresenterBehaviour<TView>`, windows are registered in `WindowsModuleInstaller`; the windows' canvas and the UI event system come from the prefabs in
  `WindowsRootConfiguration` (`MvpModule/GameResources`), not from components added in code. The windows' canvas (and the loading screen's) scales with "Expand" from 1920×1080 since 2026-12-19 (was Match 0.5): it is never lower than 1080 units, so a window laid out for 16:9 fits an ultrawide screen too. A HUD window (on the screen the whole session: the game HUD with the crosshair, the contract line)
  derives from `HudWindowBehaviour` and goes off while `HudVisibilityModel` has a reason to hide the HUD (the
  telescope's view, the debug window's "Hide UI").
- Input: New Input System and the generated `IInputService` wrapper
  (`Assets/Features/InputModule/Realization/`). The code is generated; do not edit it by hand.
- **Debug actions: never add a debug hotkey.** A debug / cheat action is registered in `IDebugActionRegistry`
  (`Features.DebugModule.Contracts`) by the module that owns it, where the action lives, and shows up as a labelled
  button in the in-game debug window (see [DebugModule](MirrorCoopBase/Assets/Features/DebugModule/AGENTS.md)). One
  registration per action, no window edit.
- Feature modules live in `Assets/Features/<Module>/{Scripts,GameResources}`.

### Assemblies (asmdef)
- **A new module gets its own asmdef right away** in `Features/<Module>/Scripts/`, with name and root namespace
  `Features.<Module>`. References to other assemblies (Mirror, Zenject, Unity.InputSystem, modules) are explicit.
- An assembly with an asmdef cannot see `Assembly-CSharp`. If a module needs a module that still has no asmdef,
  convert that dependency first; if that is a lot of work, the new module stays without an asmdef for now and this
  goes into NOTES.
- Editor code and tests inside a module with an asmdef get **separate** asmdefs (`Features.<Module>.Editor`,
  Editor platform only; `Features.<Module>.Tests` as a test assembly). An `Editor/` folder inside an asmdef is not
  special: without its own asmdef its code ends up in the runtime assembly and breaks the build.
- **No cycles between modules.** If two modules need each other, the shared contract (interface, event, constants)
  moves to a lower module instead of a mutual reference.
- `GameCoreModule` is the composition root (installers); nothing references it. Types shared by everyone
  (`IGameplaySession`, `SceneNames`) must live in a separate lower assembly, not in GameCore.
- Module assemblies by layer (an assembly references only lower layers; module references in brackets for the modules
  without their own file; the references and contents of the others are in their module's file):
  1. `Features.GameCoreModule.Contracts`, `Features.AddressablesConstantGeneratorModule`, `Features.MvpModule`
     (AssetLoader), `Features.FloatingControllerModule`, `Features.MatrixModule`, `Features.PlayerProfileModule.Data`,
     `Features.CrewInviteModule.Data`, `Features.FlightFieldModule.Contracts`,
     `Features.WeaponModule.Contracts`, `Features.CameraModule.Contracts`, `Features.EffectPoolModule` (no references),
     `Features.DebugModule.Contracts`, `Features.HintModule.Contracts` (no references), `Features.SonarModule.Contracts`, `Features.SonarModule.Data`,
     `Features.PoolModule` (no references), `Features.RunLogModule.Contracts` (NetworkModel),
     `Features.SpaceHazeModule.Data`, `Features.VignetteModule` (Zenject), `Features.AttackModule.Contracts`, `Features.ExplosionModule.Contracts`,
     `Features.EmoteModule.Contracts`, `Features.EmoteModule.Data` (no references), `Features.CoroutineRunnerModule`,
     `Features.LoadingScreenModule.Contracts` (no references), `Features.SettingsModule.Data` (no references),
     `Features.UiThemeModule` (UGUI, TextMeshPro; its `.Editor` assembly is in its file),
     `Features.SavingSystemModule.Contracts`,
     `Features.ConstellationModule.Data` (NetworkModel), `Features.ConstellationSearchModule.Data` (NetworkModel), `Features.DangerModule.Data` (no references), `Features.DirectorModule.Contracts` (no references), `Features.DirectorModule.Data` (no references), `Features.ContractModule.Data` (NetworkModel), `Features.CustomizationModule.Data` (NetworkModel), `Features.HudStyleModule` (no references), `Features.FpsCounterModule` (TextMeshPro), `Features.BehaviourTreeModule` (Zenject; its `.Network`
     (Mirror) and `.Editor` assemblies are in its file); third-party
     `QuickOutline` also has its own asmdef (the unused `Mini Mapa(Radar)` pack was deleted on 2026-10-25).
  2. `Features.CharacterMovableModule` (Contracts, FloatingController, Address, Stats, Input),
     `Features.GameFlowStateMachineModule` (Contracts, SceneLoader), `Features.FlightFieldModule`,
     `Features.SpaceHazeModule`, `Features.ActiveRagdollModule` (FloatingController),
     `Features.TargetModule`, `Features.VfxModule` (PoolModule), `Features.LoadingScreenModule`,
     `Features.SavingSystemModule`, `Features.RunSaveModule.Data` (SavingSystemModule.Contracts), `Features.ScreenShakeModule` (SettingsModule.Data), `Features.AudioModule`, `Features.AutoExposureModule`, `Features.SettingsModule` (the video
     settings and the settings window; see its file), `Features.DangerModule`.
  3. `Features.CameraModule`, `Features.GrabModule`, `Features.DebugModule`, `Features.PlayerReplicaModule`,
     `Features.PlayerAnimationModule`, `Features.AmbienceModule`, `Features.ConstellationModule`,
     `Features.ConfirmDialogModule` (Mvp, SettingsModule for focus, Input).
  4. `Features.ShipModule`, `Features.MenuModule` (GameFlow, Mvp, Connection), `Features.PlayerProfileModule`,
     `Features.MovingPlatformModule`, `Features.AttackModule`, `Features.ExplosionModule`, `Features.EmoteModule`,
     `Features.InventoryModule`, `Features.ConstellationSearchModule`, `Features.PoiChallengeModule`,
     `Features.BackpackModule`, `Features.HintModule`, `Features.CutsceneModule`, `Features.UpgradeModule` (NetworkModel; it needs only layer 1).
  5. `Features.WeaponModule` (since 2026-11-26: it uses the input, the camera, the movement's control block and the
     explosions), `Features.PlayerBodyModule`, `Features.ShipImpactModule`, `Features.ShipDamageModule`, `Features.PlayerLifeModule`, `Features.TraderModule`, `Features.FlybyModule`, `Features.DiveModule`.
  6. `Features.HandWeaponModule`, `Features.OxygenModule`, `Features.TurretModule`, `Features.TelescopeModule`, `Features.PirateModule`, `Features.PoiPathModule`, `Features.VoiceModule`, `Features.HandHoldModule`, `Features.GrappleModule`, `Features.MeteorModule`, `Features.TentacleModule`, `Features.PerformanceLogModule`, `Features.LobbyModule` (Ship, Grab, GameFlow, Mvp, Connection,
     WeaponModule), `Features.CustomizationModule`, `Features.DioramaModule`, `Features.NewYearModule` (Mirror, the debug contracts).
  7. `Features.ShopModule`, `Features.CrewInviteModule`,
     `Features.SonarModule`, `Features.ContractModule`, `Features.DirectorModule`, `Features.PoiDanceModule`, `Features.PoiEyeModule`, `Features.PoiFakeCardsModule`, `Features.DiveTutorialModule`, `Features.BackpackFlightModule`, `Features.RockFocusModule`, `Features.MenuSkitModule`, `Features.CompassModule`.
  8. `Features.StarTelevisionModule`, `Features.WatcherModule` (it needs ContractModule for the parcel), `Features.RunLogModule` (it reads the shop, the oxygen and the rope), `Features.DroneModule`, `Features.AbilityModule` (it needs the shop's catalog).
  9. `Features.PlaneModule` (it needs GrappleModule for the tow and AbilityModule for its HUD tile, DioramaModule for the cartridge the yellow plane waits for).
  10. `Features.RunSaveModule` (it reads the shop, the dive, the upgrades and the plane).
  11. Composition root: `Features.GameCoreModule`, `Features.BootstrapersModule` (Contracts, GameFlow, SceneLoader).
  Every feature module's tests are a test assembly `Features.<Module>.Editor.Tests` (and `Game.Connection.Editor.Tests`,
  `NetworkModelModule.Editor.Tests`); its file says what they cover. The loop and coop tests in `Assets/Tests` have
  their own `Tests.*` assemblies (see [Tests/PlayMode/LoopSmoke](MirrorCoopBase/Assets/Tests/PlayMode/LoopSmoke/AGENTS.md)).

## Module map
| Module (details) | What it is |
|---|---|
| [ShipModule](MirrorCoopBase/Assets/Features/ShipModule/AGENTS.md) | the ship core: hull, flight, the ship as a carrier of the bodies on its deck, seats (the only binding) and the helm, slots and modules, stats, world shift, the run, deck debugging |
| [ShipImpactModule](MirrorCoopBase/Assets/Features/ShipImpactModule/AGENTS.md) | the hull's rock and balloon collisions, knockback feedback, impact shake and effects |
| [ShipDamageModule](MirrorCoopBase/Assets/Features/ShipDamageModule/AGENTS.md) | module breakdowns, hull breaches, the leak, repair with the wrench and the hammer |
| [TurretModule](MirrorCoopBase/Assets/Features/TurretModule/AGENTS.md) | the turret's seat station (`ShipTurretStation`) and the turret gun tiers |
| [FlightFieldModule](MirrorCoopBase/Assets/Features/FlightFieldModule/AGENTS.md) | the flight field: generation, breakable rocks, target balloons |
| [WeaponModule](MirrorCoopBase/Assets/Features/WeaponModule/AGENTS.md) | the weapon system (weapons with capabilities, the weapon service and system, projectiles and their pool), its one network path, the client feel |
| [HandWeaponModule](MirrorCoopBase/Assets/Features/HandWeaponModule/AGENTS.md) | weapons carried in the hand: the pistol, the knockdown gun, the grenade and rocket launchers |
| [SonarModule](MirrorCoopBase/Assets/Features/SonarModule/AGENTS.md) | the navigator's sonar console on the radar |
| [SpaceHazeModule](MirrorCoopBase/Assets/Features/SpaceHazeModule/AGENTS.md) | the dark space haze: how far the crew sees by eye |
| [ConstellationModule](MirrorCoopBase/Assets/Features/ConstellationModule/AGENTS.md) | constellations highlighted over the skybox's painted stars in the lobby (17 figures in a band around the horizon, Dec -20..+32 deg), picked by the host (debug window) and revealed star by star on every peer from a shared synced model, the constellation as data, where the painted sky lies |
| [ConstellationSearchModule](MirrorCoopBase/Assets/Features/ConstellationSearchModule/AGENTS.md) | finding a constellation on the sky: the crew-wide search service, lining the view up with it, the chart over the screen, the lobby's training stand |
| [TelescopeModule](MirrorCoopBase/Assets/Features/TelescopeModule/AGENTS.md) | telescopes the players search for constellations through: one player each, at a seat that turns with the tube, only the sky in a round view, all turn to a found constellation |
| [VignetteModule](MirrorCoopBase/Assets/Features/VignetteModule/AGENTS.md) | the screen's vignettes by `VignetteType`: the scene's own and others over it (the telescope's round one) |
| [AutoExposureModule](MirrorCoopBase/Assets/Features/AutoExposureModule/AGENTS.md) | the view gets used to the light like an eye (darker into the light, lighter in the dark); off, on a debug checkbox while it is judged |
| [RockFocusModule](MirrorCoopBase/Assets/Features/RockFocusModule/AGENTS.md) | while the player drills a rock, what is behind it is blurred (depth of field); off, on a debug checkbox while it is judged |
| [PlayerReplicaModule](MirrorCoopBase/Assets/Features/PlayerReplicaModule/AGENTS.md) | player body sync by state and input, the only one: packet stream, simulated copies with soft correction, carriers, the server's moves of a body |
| [ActiveRagdollModule](MirrorCoopBase/Assets/Features/ActiveRagdollModule/AGENTS.md) | physical bodies that follow an animation, for any creature (being built) |
| [PlayerBodyModule](MirrorCoopBase/Assets/Features/PlayerBodyModule/AGENTS.md) | the body the player walks with: the player's own body is the active ragdoll pushed by the movement (being built) |
| [PlayerAnimationModule](MirrorCoopBase/Assets/Features/PlayerAnimationModule/AGENTS.md) | the player's animator: its controller built from code, the driver that sets its parameters (`Forward`, `Fly`) and plays actions' triggers (`Slap`), and `LimbReach` (a limb pointed at something over the animation) |
| [TargetModule](MirrorCoopBase/Assets/Features/TargetModule/AGENTS.md) | targets any system can find and act on (`Hittable`, `LookAt`), their registry and the hit event reactions listen to |
| [AttackModule](MirrorCoopBase/Assets/Features/AttackModule/AGENTS.md) | attacks of any ragdoll body (the slap): the attack as data, its timing, presses, aim, the limb's reach and where it lands |
| [HandHoldModule](MirrorCoopBase/Assets/Features/HandHoldModule/AGENTS.md) | prototype: two players holding the right mouse button near each other grip; a soft joint between their chests on every peer and a line show it; either one lets go and both are free |
| [GrappleModule](MirrorCoopBase/Assets/Features/GrappleModule/AGENTS.md) | prototype: the rope on the right mouse button; a press hooks where the camera aims (over the old hook), a miss lets go; the stretched rope pulls the player and a loose rock toward each other |
| [DiveModule](MirrorCoopBase/Assets/Features/DiveModule/AGENTS.md) | the space dive's physical asteroids floating all around `DiveScene`'s platform, their health (broken by the hammer and guns, darkening as they lose it) |
| [DiveTutorialModule](MirrorCoopBase/Assets/Features/DiveTutorialModule/AGENTS.md) | the tutorial after the dive's opening: aim at a rock, click or hold to get there, stand, walk; a marker on the rock with an arrow at the screen's edge; then the crew gathers on the platform (marker, a synced count on the HUD) |
| [DroneModule](MirrorCoopBase/Assets/Features/DroneModule/AGENTS.md) | the crew's drones in the dive: drill drones break rocks, collector drones carry loose crystals to the trader, both fly round obstacles; crew-wide upgrades, behaviour-tree brains |
| [BackpackFlightModule](MirrorCoopBase/Assets/Features/BackpackFlightModule/AGENTS.md) | the backpack's bursts in open space: Space throws the player for air of the tank, an upgrade with levels |
| [PlaneModule](MirrorCoopBase/Assets/Features/PlaneModule/AGENTS.md) | prototype: a key puts the player straight into a plane that flies forward and turns after the mouse, with a machine gun and fast rockets that break rocks; small rocks wear its wings down until one breaks off and it winds down in a corkscrew, a big rock hit head on kills the pilot; the same key or Q lets them out; a skill with a flight time, a cooldown and upgrades in the shop (time, rockets, boost); three planes by blueprints: a slow junk one, the emerald one and an armoured space ship that rams rocks |
| [BackpackModule](MirrorCoopBase/Assets/Features/BackpackModule/AGENTS.md) | the player's backpack levels: bought one after another in the shop's Backpacks tab, a per-player synced level, a better one pulls the grapple rope harder |
| [UpgradeModule](MirrorCoopBase/Assets/Features/UpgradeModule/AGENTS.md) | the players' upgrades as data (drill damage, oxygen tank, rope, crystal pocket): levels with a price and a value, each player's own synced levels and bought tools, the service whoever uses a value asks |
| [RunLogModule](MirrorCoopBase/Assets/Features/RunLogModule/AGENTS.md) | the diary of a dive run, a file at every player: purchases, sales, broken rocks, trips, deaths, the numbers it was played with (host), and `problem` lines for what does not add up (a shifted body, a kept rope, a refused shop) |
| [PerformanceLogModule](MirrorCoopBase/Assets/Features/PerformanceLogModule/AGENTS.md) | a file per launch at every player: the computer, the video settings, FPS and what holds it back (video card or processor), hitches and slowdowns with their likely cause |
| [OxygenModule](MirrorCoopBase/Assets/Features/OxygenModule/AGENTS.md) | the player's air off the platforms: a per-player tank that runs down off a platform and refills on one, suffocation damage when empty, the HUD tank |
| [EmoteModule](MirrorCoopBase/Assets/Features/EmoteModule/AGENTS.md) | the emote wheel (hold G, pick with the mouse, release) and the player's emotes, played through the animator on every peer from the replica packets |
| [FpsCounterModule](MirrorCoopBase/Assets/Features/FpsCounterModule/AGENTS.md) | the FPS counter in the top left corner, in every build |
| [LoadingScreenModule](MirrorCoopBase/Assets/Features/LoadingScreenModule/AGENTS.md) | the screen that covers scene changes: fade in / fade out with an action after, on host / join, lobby ↔ game, leave to the menu |
| [SavingSystemModule](MirrorCoopBase/Assets/Features/SavingSystemModule/AGENTS.md) | local save files by ID: commit to encrypted `.sav` files per Steam user, load, delete; Steam Auto-Cloud (PC only) |
| [UiThemeModule](MirrorCoopBase/Assets/Features/UiThemeModule/AGENTS.md) | the menus' look: the purple `UiTheme` asset (colours, fonts, button colours), `ThemedGraphic` marks on prefab pieces, the editor kit that builds themed buttons / panels and the Tools/UI/Apply UI theme menu; sprites and fonts from `Assets/Global/Packages/SlimUI` |
| [ConfirmDialogModule](MirrorCoopBase/Assets/Features/ConfirmDialogModule/AGENTS.md) | the "Are you sure?" popup for any action: `IConfirmDialogService.Show(new ConfirmDialogRequest(message, onYes, onNo))`, No / Yes / Esc answer; used by the menu's Exit and the pause menu's Leave |
| [CutsceneModule](MirrorCoopBase/Assets/Features/CutsceneModule/AGENTS.md) | cutscenes: the stage (camera, no controls, no HUD) and the base of one the whole crew sees at once |
| [DioramaModule](MirrorCoopBase/Assets/Features/DioramaModule/AGENTS.md) | prototype: a television with a console by the shop and toy worlds inside, a tilt-shift look; three cartridges the yellow plane leads to start its three games for two, one after the other (the claw machine driven by who watches; a small 3x3 cube rolled by who watches; a maze who watches talks the runner through) |
| [StarTelevisionModule](MirrorCoopBase/Assets/Features/StarTelevisionModule/AGENTS.md) | the cartridge's island: the crew finds a constellation each through telescopes, then the cartridge comes out of a television's screen |
| [NewYearModule](MirrorCoopBase/Assets/Features/NewYearModule/AGENTS.md) | the New Year look on one checkbox of the debug window: a tree at the trader's, a hat in place of the cap |
| [MenuModule](MirrorCoopBase/Assets/Features/MenuModule/AGENTS.md) | the main menu window, the window of save slots, the view behind it |
| [RunSaveModule](MirrorCoopBase/Assets/Features/RunSaveModule/AGENTS.md) | saved runs on the host's computer: slots, autosave of the crew, the players and the rocks, continuing from the menu |
| [MenuSkitModule](MirrorCoopBase/Assets/Features/MenuSkitModule/AGENTS.md) | the television that stands behind the main menu in static: a click hits it and it shows one of four programmes at random; keys 1-4 in the editor |
| [SettingsModule](MirrorCoopBase/Assets/Features/SettingsModule/AGENTS.md) | the player's local settings: a definition asset per setting, their catalog, `SettingsModel` with change events, the appliers (each in the module it changes), the settings window with tabs, keyboard / gamepad navigation of windows |
| Start console (LobbyModule, `StartRunConsole`) | the run starts at a console with a red button on the lobby island, next to the crew terminal: the host aims at it and presses E (`IConnectionSessionService.StartGame`); others see "Only the host starts the run." The HUD has no start button, balance or flight time since 2026-12-05 (the balance is in the shop window) |
| Pause menu (LobbyModule, `Scripts/Pause`) | Esc in the lobby and the game: Continue, Invite friends (CrewInviteModule, since 2026-12-28), Settings, Leave (the `LeaveSessionView` moved here from the HUD; Leave asks "Leave the session?" through ConfirmDialogModule first); the game goes on, the local player's movement and look are off and the cursor is free while it is open; Esc closes an open shop / sonar / emote wheel / settings window first (`PauseMenuEscapeSystem`; windows that stay open the whole session implement `IBackgroundWindow`: the HUD, the debug overlay) |
| [CoroutineRunnerModule](MirrorCoopBase/Assets/Features/CoroutineRunnerModule/AGENTS.md) | `ICoroutineRunner`: plain classes run coroutines from one object in GlobalScene |
| [VfxModule](MirrorCoopBase/Assets/Features/VfxModule/AGENTS.md) | pooled visual effects: an effect as a `VfxDefinition`, particle systems now, VFX Graph when its package is in |
| [AudioModule](MirrorCoopBase/Assets/Features/AudioModule/AGENTS.md) | sounds through FMOD: `IAudioService`, one-shots at a point or with no position; who plays what (being built) |
| [VoiceModule](MirrorCoopBase/Assets/Features/VoiceModule/AGENTS.md) | voice chat: Dissonance's voices as streams anything can read, played through FMOD events (3D for the living, 2D among the dead), voice effects |
| [AmbienceModule](MirrorCoopBase/Assets/Features/AmbienceModule/AGENTS.md) | the session's music: idle and tension by the danger near the player, the star finding music during a constellation search |
| [DangerModule](MirrorCoopBase/Assets/Features/DangerModule/AGENTS.md) | how dangerous it is near the local player (0 to 1; always 0 for now) |
| [DirectorModule](MirrorCoopBase/Assets/Features/DirectorModule/AGENTS.md) | the server's tension director in flight: the crew's tension 0..1 and its phase (calm, build-up, peak, relief), the contract's floor and ceiling, threat cards by tension and budget, sensors |
| [MeteorModule](MirrorCoopBase/Assets/Features/MeteorModule/AGENTS.md) | the director's meteor shower: with no warning, a stream of meteors from one side in front of the ship, each aimed at its launch where the ship will be; they hit the hull (damage, breaks, push, shake) or are shot down |
| [TentacleModule](MirrorCoopBase/Assets/Features/TentacleModule/AGENTS.md) | the director's anchor tentacle (PLACEHOLDER art): with no warning it grabs the cruising ship's deck edge, stops it, drags it back with jerks; guns and slaps kill it |
| [WatcherModule](MirrorCoopBase/Assets/Features/WatcherModule/AGENTS.md) | the director's parcel thieves `ship_watcher_thieves`: a swarm of watchers flies at the cruising ship around its hull (never through it), gnaws the hull's rim and steals the contract's parcel; guns and slaps fight them; more likely while a parcel is on board (behaviour tree, ship-space sync) |
| [TraderModule](MirrorCoopBase/Assets/Features/TraderModule/AGENTS.md) | the director's positive card `rest_trader`: in flight an island with a working shop kiosk (the normal catalog), a static shopkeeper dummy and neon appears ahead of and below the ship; gone once left 300 m behind or with the flight field |
| [FlybyModule](MirrorCoopBase/Assets/Features/FlybyModule/AGENTS.md) | the director's positive card `rest_flyby`: a random neon ship (corvette, two fighters, a battleship) crosses straight above or below the cruising ship from any course, only to be looked at |
| [ScreenShakeModule](MirrorCoopBase/Assets/Features/ScreenShakeModule/AGENTS.md) | screen shake through the Cinemachine noise, the strongest shake wins; explosions only for now |
| [ExplosionModule](MirrorCoopBase/Assets/Features/ExplosionModule/AGENTS.md) | explosions as presets (small, medium, large): a wave spreading from the centre throws items and knocks ragdolls down for a while; the service, the receivers, the lobby test mine |
| [MovingPlatformModule](MirrorCoopBase/Assets/Features/MovingPlatformModule/AGENTS.md) | riding moving carriers (`CarrierRider`, used by the ship's deck too) and the lobby's test platform flying around a circle, its start / stop button |
| [DebugModule](MirrorCoopBase/Assets/Features/DebugModule/AGENTS.md) | the in-game debug window and its action registry |
| [ContractModule](MirrorCoopBase/Assets/Features/ContractModule/AGENTS.md) | the crew's contract for a flight: contract data (tiers by run, contracts, POI variants, hints, objectives, delivery targets, parcel), the synced board and active contract, the station's contract board where one contract is taken or declined before takeoff (stage 1 of the contract loop) |
| [PoiChallengeModule](MirrorCoopBase/Assets/Features/PoiChallengeModule/AGENTS.md) | the shared part of the mini-game points: the challenge a mini-game reports to (state, progress, who did it), the dome over the reward with its bulbs, the lobby's test challenge and test item |
| [PoiDanceModule](MirrorCoopBase/Assets/Features/PoiDanceModule/AGENTS.md) | the "repeat the dance" point: a dummy dances, the crew repeats it from the emote wheel, three rounds open the dome |
| [PoiPathModule](MirrorCoopBase/Assets/Features/PoiPathModule/AGENTS.md) | the walk check from the start of a point's path (strips of a bridge): which section a player stands on, the mark, the finish; what the server sees of a client's body; the measured jump |
| [PoiEyeModule](MirrorCoopBase/Assets/Features/PoiEyeModule/AGENTS.md) | the "eye" point: a bridge walked from its start under an eye's green / yellow / red signals, circles on red, the laser shot, the dome |
| [PoiFakeCardsModule](MirrorCoopBase/Assets/Features/PoiFakeCardsModule/AGENTS.md) | the "fake cards" point: a fixed telescope lights a constellation for the seated player only, six plates with charts and card stands; the right card is the point's card, a wrong one a fake that explodes |
| [ShopModule](MirrorCoopBase/Assets/Features/ShopModule/AGENTS.md) | the station shop, the crew wallet, buying back a dead crewmate |
| [GrabModule](MirrorCoopBase/Assets/Features/GrabModule/AGENTS.md) | interaction: aim, grab, use, hold to use |
| [InventoryModule](MirrorCoopBase/Assets/Features/InventoryModule/AGENTS.md) | the one tool a player carries in the hand (the drill) and its tile on the HUD; the drill stays in the hand, other items Q drops / throws; no item slots or slot keys since 2026-12-25 |
| [AbilityModule](MirrorCoopBase/Assets/Features/AbilityModule/AGENTS.md) | the bought abilities (binding bomb, black hole, roped hole) on their own keys (Z / X; C is the plane): launched at once along the view, a cooldown each, the HUD slots at the bottom left |
| [CameraModule](MirrorCoopBase/Assets/Features/CameraModule/AGENTS.md) | the camera and the camera shake |
| [PlayerLifeModule](MirrorCoopBase/Assets/Features/PlayerLifeModule/AGENTS.md) | death, damage, spectator |
| [Connection](MirrorCoopBase/Assets/Features/Connection/AGENTS.md) | connection, authentication, joining a running session |
| [CrewInviteModule](MirrorCoopBase/Assets/Features/CrewInviteModule/AGENTS.md) | the "Hire crew" terminal |
| [NetworkModelModule](MirrorCoopBase/Assets/Features/NetworkModelModule/AGENTS.md) | synced models: model + bridge + generator |
| [PlayerProfileModule](MirrorCoopBase/Assets/Features/PlayerProfileModule/AGENTS.md) | player names and nameplates |
| [HudStyleModule](MirrorCoopBase/Assets/Features/HudStyleModule/AGENTS.md) | the shared look of the HUD (air, crystals, abilities, the drill): white icons over thin lines, like the ship's bar; `HudLine` |
| [CompassModule](MirrorCoopBase/Assets/Features/CompassModule/AGENTS.md) | the compass line at the top of the HUD in the dive: the shop, crewmates and the marked island with metres and an up / down arrow |
| [HintModule](MirrorCoopBase/Assets/Features/HintModule/AGENTS.md) | short hints of what is under the crosshair ("Grab [E]"), in the bottom right corner: a component with a list of `HintType`s on any object, texts and buttons in one catalog |
| [CustomizationModule](MirrorCoopBase/Assets/Features/CustomizationModule/AGENTS.md) | the hero's skin and suit colours: the lobby mirror and its window (palette + custom colour), the per-player synced `PlayerAppearance` model, the local save of the pick |
| [GameCoreModule](MirrorCoopBase/Assets/Features/GameCoreModule/AGENTS.md) | composition root (installers), shared contracts, scenes |
| [BehaviourTreeModule](MirrorCoopBase/Assets/Features/BehaviourTreeModule/AGENTS.md) | code-built behaviour trees for future enemies: the tree, its nodes and fluent builder, a single-player and a server-only Mirror runner, the BT Inspector editor window |
| [PirateModule](MirrorCoopBase/Assets/Features/PirateModule/AGENTS.md) | lobby pirates: server-owned player-like bodies on their own island with a behaviour-tree brain (walk, rest, drift back; spawn, explosion reaction) |
| [MatrixModule](MirrorCoopBase/Assets/Features/MatrixModule/AGENTS.md) | generic grid with shape insert and A* path finding |
| [Loop tests](MirrorCoopBase/Assets/Tests/PlayMode/LoopSmoke/AGENTS.md) | `LoopSmokeTest` and its checks, the ride test, the soak test, adding a loop test check |
| [Two-player test](MirrorCoopBase/Assets/Tests/Coop/AGENTS.md) | `CoopTwoProcessTest` with a real second client process |
| `Features.AddressablesConstantGeneratorModule` | `Address_g.cs`; editor tools and tests load a configuration at its address with `AddressableConfigurationLoader` in `Features.AddressablesConstantGeneratorModule.EditorLoading` |
| `Features.PoolModule` | `PoolBase<T>`: free / active items, prewarm, a maximum past which an active item is taken back (`GetRecycleIndex`; `int.MaxValue` for items that must never be taken while in use), `Forget` and `IsAlive` for items destroyed from outside; `VfxPool` and `ProjectilePrefabPool` are built on it |
| `Features.EffectPoolModule` | `SelfDisablingEffectPool<TEffect>` over `ISelfDisablingEffect`, the pool of effects that disable themselves when over; the rock break and the rock impact effects use it |
| `Features.CharacterMovableModule` | player movement; it pushes an `IMovableBody` (`CapsuleMovableBody`: the player's rigidbody, floating controller and carrier rider by default, another body through `CharacterMovableBase.SetDrivenBody`; `DrivenBody`, `ActiveControls` and `ShownLookYaw` are what the network copy and the body's owner read; `IsHeld`, set by a ship seat, stops the walk and makes a non-capsule body follow the capsule;
`IsKnockedDown`, set by PlayerBodyModule's explosion reaction while the ragdoll lies limp, stops the walk and the jump); a jump reaches its takeoff speed over a short push of the legs (`JumpPush`, stat `JumpPushSeconds` 0.07 s since 2026-11-26, was one physics step), with the gravity of the push taken off so the height stays; the body simulation takes its controls through `IMovementControls` (`KeyboardMovementControls`: keyboard and camera for the player's own body; `PacketMovementControls` in PlayerReplicaModule for remote copies; attack presses are not movement controls: see AttackModule's `IAttackPresses`); a body the ship caught in the air slides on over the deck instead of stopping dead (since 2026-12-03: `BeginCatchSlide`, armed by ShipModule's `ShipOverboardRider`, numbers in `ShipOverboardConfiguration`; `CatchSlide` starts the time on the first supported step, ends it after the max seconds or once nothing is faster than the walk wants, a new drift cancels it; `CatchSlideMotion` brakes only the excess, the sideways part and the speed above the wished one, softly, while the part along the wish reaches it at the walk's own acceleration, so a walk or back key works as usual and cannot cut the slide short; in the air both are scaled by `AirControl` like the walk); the numbers are set on every peer (`ConfigureCatchSlide`); the owner sends `IsCatchSliding` in its packets (PlayerReplicaModule's `BodyStateFlags.CatchSliding`) and a copy slides the same way while the packet it shows says so (`FollowCatchSlide`, called by `BodyCopyDriver`); `SurfaceStance` (since 2026-12-17: a body standing on a rock's side, set by GrappleModule: its tilt turns the pose, the eye, the view and the look's facing, `CaptureFacingYaw` takes the camera's forward in the tilted frame); `FloorLanding` (since 2026-12-20, `Scripts/Landing`, numbers in `FloorLandingConfiguration_Default`): `FloorLandingWatch` on `DummyPlayer`, on every peer from the body's own velocity (nothing is sent), looks for the floor ahead after a flight (not after a jump); from 7 m/s the body goes over in a somersault (`FloorFlip`: `IsFlipping`, weightless, down at the floor at its end; `FloorFlipTurn` turns the pose; since 2026-12-28 a body falling too fast to get down within it at 25 m/s, from about 37 m/s, starts it only 15 m over the floor and may fall in it as fast as it flew, `Fast Flip Start Height`: before, it was slowed down tens of metres up and the somersault ended in the air), slower it only turns feet down; the landed body goes on by its speed along the floor (`FloorLandingEnd`, `LandedMotion`, since 2026-12-26): under 2 m/s it stands (the landing pose starts 0.2 s before the touchdown), from 2 m/s it runs the speed out, from 12 m/s (was 9) it slides on its side (it lies down from 0.16 s before the touchdown, `FloorLanding.IsSlidingIn`; `FloorSlideMotion`: the move keys only turn the slide, 120 degrees per second, they do not drive it; its brake grows from 2 to 22 m/s² over 0.9 s, so it glides about 0.7 s and ends at once), gets up at 6.5 m/s (was 5) and runs out the rest; the brake is `BeginLandedBrake` for up to 2.5 s (was 1 s, which ended in a sudden stop); the first walk key takes the run over for good: the speed above the walk's goes at 20 m/s² and the run does not come back when the key is let go (`CatchSlide.SetWalking`); a jump or an edge ends it; at a platform's edge (since 2026-12-26, `FloorEdgeClearance`) a somersault coming in lower than the floor 0.25 s ahead is lifted onto it and one ending short of it is held up to 0.3 s, the body lies down for the slide only over the floor, and a slide slower than 5 m/s (it hit something) gets up at once; `FloorLanding.Throw` (a `FloorThrow` arc) lets a body that something lifted go into a jump onto the floor, the somersault takes the whole arc; `IsClimbing` keeps the landing off until then (GrappleModule's vault, since 2026-12-21); a drifting body's push turns toward the direction the move keys ask for at `Push Turn Per Second` 4 in `CharacterDriftSettings` (since 2026-12-19, was at once: `CharacterDriftPushDirection`); tests: `Features.CharacterMovableModule.Editor.Tests` |

Other modules (Lobby, Mvp, Input, Stats, GameFlow, Bootstrapers, ...) have no file yet; add one when there is
something to describe.

## How to verify
Play mode starts from `BootstrapScene`, then menu → Host → game. Two-player multiplayer is checked with the
ParrelSync clone (`MirrorCoopBase_clone_0`).

The whole EditMode suite (about 1 000 tests) takes about 2.5 minutes (2 min 34 s, 1027 tests, on 2026-10-25): `Invoke-AgentEditor.ps1 -AgentDir . -Command run-tests -Mode EditMode`. While a test run is on, an error of the MCP for Unity bridge (message with the `MCP-FOR-UNITY` prefix, e.g. a lost websocket) goes to the log as a warning, so it fails no test, OneTimeSetUp or loop test error log; only that prefix, in one place: `Tests/Shared/Editor/TestLogBridgeErrorFilter` (editor, wraps `Debug.unityLogger.logHandler`, run state from the Test Runner callbacks; `TestLogBridgeErrorFilterTests`).

EditMode guard tests keep the data rules; each module's file lists its own.

Before every merge that touches the ship, landing, shop or session run `LoopSmokeTest` (see
[Tests/PlayMode/LoopSmoke](MirrorCoopBase/Assets/Tests/PlayMode/LoopSmoke/AGENTS.md)).

## Synced models

Data that must match for all players lives in a plain C# model. A **bridge** (`NetworkBehaviour`) carries it over the network. The model is read-only: UI and logic subscribe to its events, and only the bridge may write to it.

A client does not write to the bridge. A client request is its own `[Command]`: it calls a server service, and the service calls `ServerSet`. This is how purchase works (`CrewWallet.CmdPurchase` → `ServerTrySpend` → `ServerSetBalance`), and the `DebugCounterSample.CmdBump` example.

How the sync flow, atomic models, `Scope` / `PerPlayer` registries and the generator work:
[NetworkModelModule](MirrorCoopBase/Assets/Features/NetworkModelModule/AGENTS.md).

### Do / don't
- Do read `IReadOnly<Name>Model` and listen to `On<Field>Changed` and `OnChanged`. Until the bridge has called `OnStartClient`, `IsAvailable == false`.
- Do change data on the server only through `ServerSet` / `ServerAdd` / `ServerInsert` / `ServerRemove` / `ServerClear`.
- Don't write the model from gameplay, UI or a service.
- Don't give the bridge client setters.
- Don't copy all fields into the model in one hook when only one arrived over the network: a hook writes only its own field, or the model is atomic and the hook gets the whole struct.

## Working rules
- Work branch: `GameCore`. Feature branches are created from it and merged back by pull request.
- Prefer conservative fixes, no rewrites. Change feel values (speeds, springs) only deliberately and write
  "was → now".
- **Never use singletons.** Neither your own (`static Instance`, `Singleton`) nor built-in ones
  (Mirror's `NetworkManager.singleton`). Dependencies come through Zenject: `[Inject]`, constructor, a model from
  `DataInstaller`. For example, `ConnectionNetworkManager` comes from `ConnectionSessionModel.NetworkManager`.
  The only exception is third-party code (Mirror, Zenject, Steamworks.NET); we do not edit it.
- **Code is granular: a human should read it easily.** One class, one responsibility that can be named in one
  phrase without "and". Guidelines: class up to ~300 lines, method up to ~40 lines, one class per file. If a class
  grows past the guideline or gets a second concern (e.g. "flight" and "rocks", "riders" and "stats"), extract that
  concern into a separate service or component with its own interface instead of adding a `#region`.
  Don't build a new feature into an existing big class; put it next to it and connect it through DI or an interface.
  Names say what the class or method does; no abbreviations and no generic words like `Manager`, `Helper`, `Utils`.
- **Third-party asset packs (Asset Store `.unitypackage`) go into `Assets/Global/Packages/<Publisher>/`**, not into
  the `Assets/` root (older packs such as `SpaceSkies Free`, `QuickOutline`, `StarSparrow` are still
  there and are not moved yet). Import only what the game uses: leave out demo scenes, sample skyboxes, sample URP
  assets and unused heavy textures. Do not edit pack files; the one allowed exception is fixing a hard-coded
  `Assets/<Pack>/...` path (e.g. a shader `#include`) after the move. Our own prefabs and materials built from a pack
  live in the feature module, not in the pack folder.
- **Every physical item levitates outside the platforms.** Any loose physical object (an item, a module, a prop: a
  rigidbody the physics moves) that leaves the ship and every overboard area drifts weightless like a player: it
  does not fall forever, it hangs and slows down, falls behind a flying ship and is removed once far away
  (`ShipOverboardItemSystem`, see "Overboard" in [ShipModule](MirrorCoopBase/Assets/Features/ShipModule/AGENTS.md)).
  A new physical object must be covered by it, not get a drift of its own.
- New tuning numbers go into configs (ScriptableObject), not into `const`.
- **All configurations (ScriptableObject configs and catalogs that code receives through DI) are loaded only through
  Addressables and bound only in `ConfigurationInstaller`** (`Container.BindConfigurationFromAddressables<T>(...)`).
  The address is a constant from the generated `Address.Configurations.*` (`Address_g.cs`, generator in
  `Tools/Generations/Code generation`), not a hand-written string. Not allowed: `Resources.Load`, `Resources/`
  folders for configs, loading a config in a module installer via `FromMethod`, your own address-constant classes.
  New config: asset into the `Configurations` Addressables group → regenerate `Address_g.cs` → a line in
  `ConfigurationInstaller`.
- **Zenject bindings:**
  - Every model is bound in `DataInstaller`, including generated `<Name>ModelInstaller` calls.
  - A module binds its own `IGameplaySession` implementations in its own installer (as `ConnectionModuleInstaller`
    and `HintModuleInstaller` do), not in GameCore.
  - When a class is needed both as itself and through its interfaces, use one
    `Container.BindInterfacesAndSelfTo<T>().AsSingle();`, not `Bind<T>()` plus `Bind(typeof(I...)).To<T>().FromResolve()`.
  - No `.NonLazy()` on a class that implements `IInitializable` or `ITickable`: Zenject already creates it at
    startup. `NonLazy` is only for a class with none of these interfaces that still has to exist from the start.
- **A change of the controls changes what the game says about them, in the same change.** Whenever an input is changed
  (what a button does, a click against a hold, which button does it, a new or removed action), update the hints
  (`HintCatalog_Default`, the objects' `InteractionHint` lists) and the dive tutorial (its steps, `DiveTutorialStepRule`,
  `DiveTutorialConfiguration_Default`): see [HintModule](MirrorCoopBase/Assets/Features/HintModule/AGENTS.md) and
  [DiveTutorialModule](MirrorCoopBase/Assets/Features/DiveTutorialModule/AGENTS.md). A key's name on the screen follows
  the binding by itself; what the button does is written by hand. If they are not updated, **tell the user so in every
  report** until they are.
- Verify every platform bug and feature in Play mode.
- **All repository text is in English:** `.md` files (AGENTS.md, CLAUDE.md, docs, READMEs), code comments, commit
  messages. This holds even when the task or chat is in another language.
- **All code comments are in English, with no exceptions:** `//` and `/* */` comments, XML doc comments, `TODO`
  notes, `[Tooltip]` / `[Header]` texts, and comments in shaders, asmdefs, scripts and generated code templates.
  When you touch a file with a non-English comment, translate that comment.

## Player data and rejoin (rule for all new features)
Players can **join a running dive at any moment** (since 2026-12-28) and, in the ship mode, a session **while the crew is at a station** (Build phase; joining is closed in flight, see
"Joining a running session" in [Connection](MirrorCoopBase/Assets/Features/Connection/AGENTS.md)). A player who
disconnected and joined again **gets their data back**: life
state, name and the shared crew state come from the models; the hand is empty (the item dropped on leaving); the
player appears at a deck spawn point.

Therefore:
- **All synced player state is stored in that player's model** (one model or a set of models per player), not only in
  fields of their player prefab. This covers: what they hold, personal resources, seat or role, progress, inventory,
  status.
- **The model key is a stable player ID:** SteamID or the authenticator ID. Not `netId`, not `connectionId` and not
  the player object: all of these change on reconnect.
- **Player models live on the server longer than the player object.** On disconnect the data is not deleted; the
  player is marked offline. The player object is only a bridge. When the object spawns, it takes its state from the
  model; when the player changes something, it goes through server commands into the model.
- **Restored on reconnect:** position (at the current station), resources, role. State that cannot be restored is
  decided explicitly. For example, an item held at disconnect drops at the station.
- **Shared crew state** (crew balance, ship modules, run phase) is stored in shared models. Any joining player gets
  it, and on late join the full current state arrives right away.
- Models are synced through the network model module (`NetworkModelModule`: model + bridge + generator, see
  "Synced models"; for player data `Scope = PerPlayer`). Check every new feature with the question:
  **"what will a player who joined or rejoined right now see?"**
- Player identity and name come from Connection only through NetworkModel contracts: `IPlayerIdentityService`
  (`PlayerKey`) and `IPlayerNameSource` (the authenticated name), implemented in Connection. Other modules read a
  player's name through `IPlayerProfileSource` / `IReadOnlyPlayerProfileModel` (PlayerProfileModule.Data), not
  through the `PlayerProfile` bridge.
