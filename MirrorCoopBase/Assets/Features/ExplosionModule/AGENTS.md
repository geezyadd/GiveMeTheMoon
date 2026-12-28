# ExplosionModule — explosions and their wave

Read the [root AGENTS.md](../../../../AGENTS.md) first (game, rules, module map). Change this module's description
here, not in the root file.

## The idea
An explosion is a wave: a sphere that grows from the centre at its preset's speed, so near things are reached before
far ones. Each thing is reached once, when the front passes it. Plain rigidbodies are thrown away from the centre;
things that react in their own way (a ragdoll creature, a seated player) are **receivers** and get the hit to handle
themselves. Kinds of explosions (small, medium, large...) are data: presets in one configuration.

## Status
Built on `demo/explosion` (2026-11-26). Since 2026-11-27 an explosion looks like the GabrielAguiarProductions air
explosion (VfxModule) and shakes the screen (ScreenShakeModule); the see-through stand-in sphere is gone. Since 2026-11-27 it plays the preset's
FMOD sound through AudioModule (all three presets on `event:/Weapon/explosion_mid` for now). No
damage, no cover behind walls. Known limits: the centre is a world point, so an
explosion during the flight's world shift is not moved with the world; a wave reaches a receiver by its centre only (unless it is an `IExplosionReachPoint`).

## Assemblies
- `Features.ExplosionModule.Contracts` (layer 1, no references): `ExplosionHit` (centre, speed at the receiver,
  upward share, knockdown seconds, `VelocityAt(point)`), `IExplosionReceiver` (centre, parts, `ReceiveExplosion`),
  `IExplosionReceiverRegistry`, `IExplosionReachPoint` (a long receiver, a tentacle: the wave measures to its point
  nearest the explosion instead of its centre). Receivers in other modules reference only this.
- `Features.ExplosionModule` (layer 4; references Mirror, Zenject, Contracts, `DebugModule.Contracts`, `CameraModule`,
  `TargetModule`, `VfxModule`, `ScreenShakeModule`, `AudioModule`, `FMODUnity`, the URP and render pipeline core runtimes). Bindings: `ExplosionModuleInstaller`, called from GameCore's
  `GlobalSceneInstaller`; the configuration is bound in `ConfigurationInstaller`
  (`Address.Configurations.ExplosionConfiguration_Default`).

## Parts
- `Configuration/ExplosionPreset` (Create > Explosion > Preset): display name, radius, wave speed, centre speed (velocity
  change right at the centre, m/s), falloff curve (share of the centre speed by distance / radius), upward share,
  knockdown seconds, knockdown min share (farther than this share a ragdoll is only pushed), and its look: the effect
  (`VfxDefinition`), the effect's scale, the screen shake profile and the shake distance (full at the centre, nothing
  this far from the camera), and its sound (an FMOD `EventReference`, played at the centre; empty: none). Presets in `GameResources/Presets` (radius, wave speed, centre speed,
  knockdown): Small (3 m, 25 m/s, 15 m/s, 1.5 s), Medium (5 m, 30 m/s, 22 m/s, 2.5 s), Large (9 m, 35 m/s, 32 m/s,
  3.5 s); centre speeds were 10 / 15 / 22 until 2026-11-26.
- `Configuration/ExplosionConfiguration` (`GameResources/Configurations/ExplosionConfiguration_Default`, Addressables
  group `Configurations`): the preset list (a preset goes over the network as its index here; `IndexOf` matches by
  the asset's name too, since in a player build a preset referenced by a scene object or a weapon asset is a copy of its
  own: by reference alone no projectile or mine explosion was sent, fixed 2026-11-27, `ExplosionConfigurationTests`), the layers whose loose
  rigidbodies are thrown, the debug distance.
- **The look is local, never over the network.** `IExplosionEffects` / `ExplosionEffects` plays the preset's effect at
  the centre, its sound (`IAudioService.PlayOneShot` at the centre, or as near as the preset's `Max Sound Distance`, 0 = off, for a blast too far off to be heard) and the shake (strength 1 - camera distance / shake distance). A projectile's explosion (grenade,
  rocket: WeaponModule's `ProjectileSpawner`) shows it on every peer where that peer's own projectile ends (the
  server's or a copy) and asks the server's wave with `showsEffect: false`; any other explosion (the lobby mine, the
  debug buttons) shows it when its wave starts (`ExplosionMessage.ShowsEffect`).
- Looks (`GameResources/Effects`): `ExplosionAirSmall/Medium/Large` (prefab variants of the pack's
  `vfx_StylizedExplosion_360_v1_S/M/L` with a `ParticleSystemVfx`; the pack's root system loops, `Play Once` turns it
  off) and their `...Vfx` definitions (prewarm 1, max 6, life 0.5..6 s); `ScreenShake_ExplosionSmall/Medium/Large`
  (amplitude 2.5 / 4 / 6 since 2026-11-27: at 0.45 / 0.7 / 1.0 the `6D Shake` noise moved the view by ~0.1 degree and nobody saw it; frequency 1, 0.3 / 0.35 / 0.45 s); shake distances 15 / 25 / 40 m. The pack itself sits
  in `Assets/GabrielAguiarProductions` (imported by the user; not yet moved under `Global/Packages`).
- **Explosions together** (`ExplosionCrowd`, `Crowd` in the configuration, since 2026-12-28): one alone sounds at 0.45 of its event (was 1:
  it peaked at 1.56 by itself and broke up); each one that went off in the last 1.2 s makes the next 0.6 as loud, and with four of them
  there the next is not heard. One much nearer (under 0.6 of the other's distance) does not count the farther ones. Only the sound: the
  look and the wave are not touched. Tests: `ExplosionCrowdTests`.
- **Ground or air look** (2026-11-27, `demo/ground-explosion`): `ExplosionEffects.Play` asks `ExplosionGroundProbe`
  whether the explosion went off on the ground: a surface on the configuration's `Ground Layers` (Default, Ground,
  FieldRock) at most `Ground Probe Distance` (1 m) under the centre, leaning at most `Ground Max Slope Degrees` (40)
  there, and 8 rays on a ring of the preset's `Ground Flat Radius` (Small / Medium / Large: 1.5 / 2.5 / 4 m) all finding
  the surface within `Ground Flat Tolerance` (0.6 m: the rock islands are uneven by ~0.4 m) of that height. Then one of
  the preset's `Ground Effects`, picked at random on each peer, plays on the surface point; in the air, near an edge, on a slope or a small thing the air
  `Effect` plays at the centre. A grenade or rocket that struck the ground goes off on it; one that timed out in the air
  or struck a player (the centre is high above the ground) stays in the air; the lobby mine (0.3 m over the ground) gets
  the ground look too. Each peer decides by itself, like the rest of the look. Ground looks (the user's pick, random of
  two): `ExplosionGroundV2Small / Medium / Large` and `ExplosionGroundV4...` (+ `...Vfx`), the pack's
  `vfx_StylizedExplosion_v2/v4_S/M/L` with a `ParticleSystemVfx` (Play Once). Tests: `ExplosionGroundProbeTests`.
- **The huge one** (2026-12-19, a look only for now: its wave is 1 m and pushes nothing): preset `ExplosionHuge`, the
  air explosion at scale 24 (was 5, then 12) and half speed (`ExplosionAirHuge`, every system's `Simulation Speed` halved), a hit and a
  longer `Rumble` shake reaching 1400 m, an **impact frame**
  (`ExplosionImpactFrame`, a variant of `Assets/Vefects/Easy Impact Frames`' `VFX_Impact_Frame_01`: an orange (its particle colour) and black
  billboard with a yellow core (`ExplosionImpactFrame.mat`, our copy of the pack material);
  a billboard at the blast over everything for 0.3 s, sized by the camera's distance, needs the opaque texture), and a **darkness** (`Darkness/ExplosionDarkness`, prefab
  `GameResources/Effects/ExplosionDarkness`): a global volume of its own over the scene's (`ExplosionDarknessProfile`:
  a warm coral fire over plum shadows, nearer the dive scene's blue and pink than plain orange: exposure, contrast, colour filter, shadows / midtones / highlights, vignette) starts 0.25 s later (the frame is seen first), makes the view white for 0.18 s, dark and
  tinted for 1.1 s, then back over 3 s, while the blast's own light (700 000, 1300 m) burns out; the scene's sky and sun are
  never touched, its fog is thinned to `Fog Share` 0.12 and given back with the light (`ExplosionFogThinner`: the dive
  scene's fog would hide a blast 350 m off). The colours are the profile's and the prefab light's. `ExplosionDarknessPlayer` keeps one
  instance per prefab. Debug window: "Explode: Huge", 350 m in front of the camera (the preset's `Debug Distance`).
  Tests: `ExplosionDarknessRuleTests`.
- **A stage for the huge one** (`Stage/IExplosionStage`, `ExplosionStageModel`, bound in `DataInstaller`): a preset with
  `Uses Stage` (the huge one) plays the scene's stage instead of its own look when the scene has one; now only the dive
  scene's planet ([DiveModule](../DiveModule/AGENTS.md), "The planet stage"). Its two presets, `ExplosionPlanetNuke`
  (a nuke standing along the surface: `IExplosionEffects.PlayOnSurface`) and `ExplosionPlanet`, are a look only, not in
  the configuration's list, so they have no debug button and are never sent. They share `ExplosionDarknessPlanet`: each
  preset sets the light's share and height, and a blast while it is still dark stays dark until its own white moment.
- `IExplosionService` / `ExplosionService`: `ServerExplode(centre, preset, showsEffect, ownerNetId)`, server only; the last one is who fired what went off (0: nobody). Sends `ExplosionMessage`
  (centre, preset index) to every client with `NetworkServer.SendToAll`; a server without a local client runs the
  wave itself.
- `Network/ExplosionNetworkChannel`: the client handler of `ExplosionMessage`, registered again on every client start
  (GameCore's `ExplosionNetworkChannelSystem`, on `ConnectionNetworkEvents.ClientStarted`), starts the wave.
- `Wave/ExplosionWaves` (`IFixedTickable`): the waves running on this peer, each stepped every physics step; starts a
  wave and, when the message says so, its look (`IExplosionEffects`). `Wave/ExplosionWave`: per step the radius grows by speed x step up to the preset's radius;
  every receiver whose centre is inside and was not reached gets `ReceiveExplosion` (on every peer); on the server only,
  every non-kinematic rigidbody inside (`OverlapSphereNonAlloc` on the affected layers, triggers ignored) that no
  receiver owns and was not thrown gets an impulse of `VelocityAt` x mass at its bounds' point nearest the centre, so it
  also spins. Loose items are simulated on the server and synced to the clients by their network bodies.
- `Wave/ExplosionReceiverRegistry`: the receivers on this peer and the rigidbodies they own.
- `DebugActions/ExplosionDebugSystem` (editor / development builds): section Explosions, one button per preset,
  "Explode: <name>", host only, `Debug Distance` (4 m) in front of the host's camera.
- `Testing/ExplosionTestMine`: a test object in `LobbyScene` (`ExplosionTestMine`, a flat red cylinder at (5, 0, 5)
  with the Large preset (was Medium until 2026-11-26)): on the server, when an available `Hittable` target (a live player's head) is within
  `Trigger Radius` (2 m) on the ground plane and at most `Trigger Height` (6 m) above it (the scaled-up player's head
  is about 4 m up: a 3D distance never let it go off), it goes off 0.3 m above itself and waits `Cooldown Seconds` (2.5 s).

## Receivers now
- PlayerBodyModule's `PlayerExplosionReaction` (on `DummyPlayer`): throws every limb and knocks the ragdoll down
  (ActiveRagdollModule's `RagdollKnockdown`).
- ShipModule's `ShipRiderExplosionEject` (on `DummyPlayer`): on the server, a hit that knocks down stands a seated
  player up.

Adding a receiver: a component implementing `IExplosionReceiver` that injects `IExplosionReceiverRegistry`, adds itself
while on and removes itself when off (see `PlayerExplosionReaction`).

## Pulling presets and the server event (since 2026-12-22)
`ExplosionPreset.Pulls In`: the wave pulls bodies straight in to the centre at the same speed instead of throwing them
away (`ExplosionHit.PullsIn`, `VelocityAt`; the upward share is not used). `Swirl Share` adds a turn round the centre
about the world's up, a share of the speed, to a push or a pull (the black hole). `IExplosionService.ServerExploded` (centre,
preset) is raised on the server after an explosion went out, for whoever does more there than the wave (DiveModule's
binding bomb).
