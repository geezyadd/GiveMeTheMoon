# HandWeaponModule — weapons carried in the hand

The pistol and every later weapon a player holds in the hand like a tool. Read the [root AGENTS.md](../../../../AGENTS.md) first (game, rules, module map). Change this module's description here, not in the root file. The weapon core and its one network path are [WeaponModule](../WeaponModule/AGENTS.md).

## Assembly
`Features.HandWeaponModule` (layer 4; references: Grab, Camera, CharacterMovable, Input, InputRealization, NetworkModel, WeaponModule, Mirror, Zenject). No installer: `HandWeaponWielder` sits on the player prefab and is injected with it.

## Key places
| What | Where |
|---|---|
| Hand weapons | A hand weapon is one `HandWeaponDefinition` (`GameResources/PistolHandWeapon`: id, name, icon, description, price, item prefab, the `WeaponDefinition` it fires, `MinTriggerReportSeconds`, `CrosshairLayers`), sold by the shop after the tools (`ShopCatalog.HandWeapons`). The item (`GameResources/PistolItem`: primitives, `Grabbable`, `NetworkIdentity`, `HandWeaponItem`, the feel `HandGunFeel` from WeaponModule, `InteractionHint` with `Grab`, `ZenAutoInjecter` for the feel's camera shake) is picked up, held and dropped like the wrench, and is in the network manager's spawn prefabs. `HandWeaponItem` (an `IWeapon`; `HandDefinition` is its hand weapon, `Definition` the weapon it fires) binds the feel once, in a feel frame of its own in the item's scene (`OpenAirFeelFloor`), so a tracer does not swing with the hand. **`HandWeaponWielder`** (player prefab, every peer) watches the hand (`GrabController.Held`): while it holds a hand weapon item it equips the item on the player's `WeaponHolderSync` (`Equip`, every peer; the item is an `IWeapon`, its magazine a `WeaponMagazine` on the item), so the local player's `WeaponSystem` fires it (LMB) and reloads it (R); on the owner's peer the weapon aims from the palm (not the muzzle, which turns with it: aiming from it fed back and made a rifle pressed to the floor or a player spin every frame, fixed 2026-11-26) at the point under the crosshair (`CrosshairAim`: the view's centre ray on `CrosshairLayers`, through the holder's own body; close to the hand the aim eases over to the view's direction: fully along the view under `MinAimDistance` 1.5 m, fully at the point from 3 m, a smooth blend between, and a point beside or behind the hand fades out alike; a hard switch at 1.5 m made a lowered pistol snap), and the shot leaves the muzzle along that aim and the aim goes to the holder (`OwnerSetAim`) and out to the other peers as the view turns (`HandWeaponAimSync`: at most every `AimSendIntervalSeconds` 0.05 s, once it turned `AimSendMinDegrees` 1°; until 2026-11-26 it went only with a trigger change, so others saw the gun point at the last shot); every other peer turns the model toward the synced aim over `RemoteAimSmoothingSeconds` 0.08 s (`HandWeaponHolder`). Each item's box collider is fitted to its model. Letting go, dropping or losing the item ends all of it (`Unequip`). The old trigger latch and owner input are gone: every shot now goes to the server and to every peer as its own message (WeaponModule, "The weapon system"). |

## The hammer (2026-12-13, space dive)
Not sold since 2026-12-19 (off the shop's catalog and Tools tab; its assets stay).
A melee hand weapon held like the guns (`HammerHandWeapon`, 50, first in the shop's Weapons tab; item
`GameResources/HammerItem`, primitives from the old repair hammer; since 2026-12-13 the handle stands up through the fist (along the model's Y; `GripOffset` (0.045, 0, -0.1) since the fist: the handle sits 10 cm forward of the palm line and 4.5 cm toward the fingers, in the hole of the clenched fist, measured between the knuckles, the middle finger joints and the finger tips; was 0, at the palm, which left the handle behind the fingers) with the head on top, its face forward, as a hammer is held; until then it stuck out of the palm along the aim like a barrel). Its
`Hammer` weapon is a short hitscan: one blow per press, 1.6 per second (0.63 s), 10 damage, 2.5 m from the hand
(the muzzle is a still point at the grip, so a head inside a rock still hits), layers Default, Ground and FieldRock (no
players, no push). The feel is WeaponModule's `MeleeSwingFeel` (an `IWeaponArmSwing`): every blow swings the **whole arm**:
`HandWeaponGrip` reaches along the aim pitched by the swing (`HandWeaponPose.Pitched`, round the aim's horizontal right
axis; `ReachDirection`, which the pose driver also uses, so in the own first person the hammer moves the same) and
**bends the elbow**: the reach shrinks on the wind-up (`Wind Up Bend` 0.55: the hand comes to the shoulder) and grows on
the strike (`Strike Extend` 0.17: the arm straightens forward and down; `IWeaponArmSwing.ArmReachScale`). The **wrist turns the hammer**: the grip's hand goal is pitched round the
weapon's right axis through the palm by `IWeaponArmSwing.WristPitchDegrees` (`Rest Wrist Degrees` -45 + the swing ×
`Wrist Share` 0.6 on the wind-up, `Strike Wrist Share` 1.6 on the strike), and the hammer is always placed as the real hand holds it, in position and turn, in every view, the
own first person too (`HandWeaponPoseDriver`: a melee weapon follows the hand; a gun in the own first person still points
along the aim), so the hammer never turns on its own in the hand. The rest grip with the handle upright asked the wrist
for 54° of side bend while its joint allows 30°, so the wrist sat pinned at its limit and could not turn; the rest wrist
turn of -45° puts it near neutral; hand and hammer rest tipped back together (head up and back, ready), the hammer
sitting in the hand as modelled (a one-off +45° counter-turn of `PoseRoot/SwingPivot` kept the hammer upright but turned
it 45° in the hand, which looked wrong; removed the same day).
Measured: the wrist bends +23° on the wind-up and -12° on the strike from about +8° at rest, the hammer 0° off the hand. The swing (2026-12-13, a bigger arm blow): wind-up 0.17 s to -65°, strike 0.09 s to +45°, held there 0.1 s (the
ragdoll arm lags the goal by about 0.1 s; a 0.12 s wind-up barely lifted the hand), back to rest in 0.3 s; was
0.12 s, -50° / +30°, bend 0.5, extend 0.15, wrist 0.8. Measured: the hand rises 0.35 m on the wind-up (elbow 85° →
119°) and comes down to 0.52 m below the shoulder on the strike (elbow 70°). Then the same day the strike was made to
reach **forward** instead of down (the arm dropping looked odd): strike +45° → +15° with the wrist share on the strike
1.6 (the head still comes forward and down by the wrist); measured: the hand goes forward 0.61 → 0.74 m (a nearly
straight arm, elbow 63°) and only 0.29 m below the shoulder. **Rest arm pitch** (`Rest Arm Degrees` 40, added to
`ArmPitchDegrees`): at rest the arm points 40° below the aim, so looking straight ahead the hand holds the hammer low in
front with the handle upright (measured: 5° off the view's up, the hand 0.52 m below the shoulder); before, the arm
followed the aim and the back-tipped rest wrist showed the hammer tilted up when looking straight (it looked right only
when looking down). The swing goes from that rest; `HandWeaponPose.Pitched` keeps a pitched arm within 80° of the
horizon, so looking down does not swing the arm over to behind the body. History 2026-12-13: first only the model turned in a still
hand (-45° / +75°), then a straight arm swung with half the turn in the wrist (-70° / +40°, wrist 0.5) on every peer that shows the shot; when the
strike lands (at the end of the hold) on something the `HammerFeelProfile` impact (`PistolImpactVfx` × 1.8) plays where it struck and the
holder's view gets `CameraShake_PistolShot`. The blow is decided at the press, the swing only shows it. No sounds
(the profile's events are empty). The old repair wrench and hammer are no longer sold (the ship is shelved).


## The drill (2026-12-13, space dive)
A hand weapon that bores rocks while the left mouse button is held (`DrillHandWeapon`, 120, second in the shop's
Weapons tab, icon `InventoryModule/GameResources/Icons/DrillIcon.png`; item
`GameResources/DrillItem`, a copy of the hammer item built from primitives: `PoseRoot/ShakeRoot/DrillView` with a
yellow body (`Materials/DrillBody`), a dark cap, pistol handle and chuck (`Materials/DrillDark`), a battery, and the
`Bit` (shaft and two flutes) that spins; `PoseRoot/Muzzle` at the bit's tip; registered in GlobalScene's spawn
prefabs). Its `Drill` weapon is a short hitscan with auto fire (`AutoFireModeDefinition`: spin-up 0.15 s, spin-down
0.35 s), 10 bites per second, 1 damage (since 2026-12-19, was 3) times the holder's drill upgrade (x1 / 2 / 4 / 8, [UpgradeModule](../UpgradeModule/AGENTS.md); the impact drill and the laser bite the same and use it too since 2026-12-20), 3 m (since 2026-12-19, up close only: the reach went to the laser; was 8, before that 2.2). It shoots along the view (`Shoots Along View` on its `HandWeaponDefinition`, since 2026-12-17; `HandWeaponWielder.AimAlongView`): the owner's shot starts where the view's centre line passes the hand and flies along the view (`HandWeaponHolder.ShootFrom`), so the crosshair's target is bored wherever the bit is (pressed into the rock, the body tilted on it); other weapons still shoot from the muzzle at the crosshair's point, the hammer's hit layers: about 30 damage a second,
twice the hammer's 16. Held like a gun (no arm swing), the handle in the fist (`GripOffset` (0.045, -0.07, -0.13):
the handle's middle in the fist's hole, as measured for the hammer). `DrillFeel` (WeaponModule) spins the bit with the
fire mode's readiness and, while drilling, moves the holder's arm (2026-12-14, was a shake of the model alone, which
left the drill jerking in a still hand): it is the drill's `IWeaponArmSwing`, so the grip leans the arm in (reach
+5 %) and jerks it with smooth noise (`DrillArmShake`: arm pitch ±14°, wrist ±20°, reach ±6 %, 5 noise steps a second,
fading in and out over 0.12 s; numbers on the prefab's `DrillFeel`) and the drill, held as the hand holds it, jerks
with the hand. The ragdoll arm lags its goal and follows only a share of it (as with the hammer's blow): measured, the
hand moves about 6-8 cm and turns up to about 14° while drilling against 4-6 cm and 7-9° when still. It throws the
impact crumbs (scale 0.9) at every bite that touches something, with no view kick.
Checked on the host in Play mode: held 0.9 s against a 1.46 m asteroid, 44 → 20 health (about 33 a second), the bit
spun up in 0.15 s and stopped after the release. Not checked by eye nor with two players (the bit's spin on another
peer's copy comes from that peer's replay of the trigger).

## One drill with upgrades (2026-12-20)
The laser, the impact drill and the crusher below are not sold any more: they are upgrades of the one drill
([UpgradeModule](../UpgradeModule/AGENTS.md), numbers on the `Drill` weapon). Their items and weapons stay as unsold assets, and the
sections below describe what each does. `DrillItem` has a `WeaponBeam` for the laser and a `DissolvingItem`: when its player takes a
new drill, this one shrinks away in sparks in 0.5 s on every peer and is removed. Every item the shop sells needs a
`DissolvingItem` (guarded by `HandWeaponShopGuardTests`): without it buying the tool again threw and disconnected the buyer.

## The impact drill (2026-12-19, space dive)
`ImpactDrillHandWeapon` (250, second in the shop's Tools tab; item `GameResources/ImpactDrillItem`, a copy of the drill's
with a red body `Materials/ImpactDrillBody`; registered in GlobalScene's spawn
prefabs). Its `ImpactDrill` weapon bores like the drill, and its `Landing Break Speed` (45 m/s since 2026-12-19, was 8: the fastest speed of the flight in; a plant from 20 m reaches 38, from 45 m 48, from 70 m 56; `WeaponDefinition`; 0 on
every other weapon) lets GrappleModule's `GrappleLandingBreak` break the rock its holder lands on from a fast flight on
the rope while the drill is running (left mouse button held), whatever the rock's health; of a rock with veins it opens one, the
nearest (DiveModule). The icon is the drill's.

## The crusher drill (2026-12-19, space dive)
`CrusherDrillHandWeapon` (10, fourth in the shop's Tools tab; item `GameResources/CrusherDrillItem`, a copy of the
drill's with a blue body `Materials/CrusherDrillBody`; registered in GlobalScene's
spawn prefabs). Its `CrusherDrill` weapon is the drill's with one more number of `WeaponDefinition`: `Durability Share
Per Hit` 0.05 since 2026-12-20 (was 0.5; each hit takes at least that share of the target's whole durability, carried in `WeaponHit.DurabilityShare`
and counted by the dive rocks' `DiveAsteroidHealth`; 0 on every other weapon), so any rock on the map breaks in 2 s of
holding at its 10 hits a second, and the holding burns air: `Air Per Second` 5 on top of the breathing, 10 s a rock
(OxygenModule's `WeaponAirSystem`, only off the platforms). It drills anywhere, like the drill. The icon is the drill's. Not checked in Play mode yet.

## The sound test drill (2026-12-19, TEMPORARY)
`SoundTestDrillHandWeapon` (10, last in the Tools tab, white body): the drill with `Damage Per Hit` 0, so a rock never
breaks and the drill's sound can be listened to for as long as needed. It shares the drill's `DrillFeelProfile`, so it
sounds the same. Remove it (item, weapon, material, catalogs, GlobalScene's spawn prefabs) once the sound is done.

## The laser (2026-12-19, space dive)
`LaserHandWeapon` (200, third in the shop's Tools tab; item `GameResources/LaserItem`, the drill's shape with a pink body
`Materials/LaserBody` and an emitter for the bit, icon `LaserIcon`; registered in
GlobalScene's spawn prefabs). Its `Laser` weapon burns a rock as fast as the drill (10 shots a second of 3) but from
any distance up to 25 m (since 2026-12-20, was 8), up close too, but does only 0.35 of its damage to plain stone and all of it to
a vein (`Plain Damage Share`, DiveModule); it neither hops nor splits rocks on landing. `LaserFeel` (WeaponModule) draws the
beam (`Beam`, a LineRenderer, material `Materials/LaserBeam`) from the muzzle to where the last shot ended: every shot
renews it, so it goes out by itself. No sound. Not checked with two players.

## The pistol
150 in the shop; `Pistol` weapon: one shot per press (`SingleShotFireMode`, cooldown = 1 / 3 shots per second = 0.33 s since 2026-11-26, was 2 s; a press within the cooldown is lost, holding never fires again), unlimited rounds (magazine capacity 0), hitscan on FieldRock, PlayerRagdoll, Default and Ground (was FieldRock only), 12 damage (breaks any small rock: at most 12 HP; pops every balloon: at most 3 HP), 150 m, a struck player is pushed 8 m/s. The other hand weapons (knockdown gun, grenade and rocket launchers) are in WeaponModule's "Hand weapons now". Feel (`PistolFeelProfile`): a small muzzle flash per shot, recoil kick (5 cm, 9°), tracer every shot, impact burst, view kick `CameraShake_PistolShot` for the holder; no sound.

## The weapon in the hand (2026-11-26: one pose for everyone)
The weapon sits in the holder's **real right hand**, the same in the holder's first- and third-person views and on every
other peer (until 2026-11-26 it had two poses: an offset in the holder's first-person view and an offset beside the
arm for everyone else). `HandWeaponGrip` (on `DummyPlayer`; refs: the ragdoll model's `LimbReach` and its right upper
arm, forearm, hand and middle finger bones) takes a `LimbReach` request for `RightHand` at priority -1 (a slap, priority
0 and newer, still takes the hand) and clenches the right hand into a fist (`_fist`, PlayerAnimationModule's
`RightFistLayer`) while a weapon is held, the hammer and the guns alike, on every peer that simulates the body, and every physics step
sets its goal so the palm is on the weapon's grip and the hand turned to hold it (since 2026-12-03; before, only the
wrist went to the point): the upright grip at the shoulder + the aim × `Reach Share` (0.85) of the arm's length, moved
round the barrel by the current roll (`HandWeaponPose.RolledGrip`), the hand turned by `Palm Facing On Weapon` (left)
and `Fingers Along Weapon` (forward) in the weapon's frame (this rig's hand bone: up along the fingers, forward out of
the palm), the palm's place in the hand measured on `Awake`; the grip runs before the ragdoll samples its pose (order
-96), so the arm follows the goal the same physics step.
`GripPoint` is the palm (`Palm Share` 0.5 between the wrist and the middle finger bone). `HandWeaponPoseDriver` places the
model (`HandWeaponPose.AtGrip`) with the weapon's `HandWeaponDefinition.GripOffset` (the middle of its grip, in the
model's frame) in the palm and the barrel along the aim, upright; since 2026-12-03 it is then rolled round its
barrel (the line through the muzzle along the aim, `HandWeaponItem.MuzzleOffset`), toward the
body's up (`HandWeaponPose.RollToward` from the pose's `AnimatedPoseSampler.ShownRotation`, read through
`LimbReach.Sampler`): an upright body gives no roll, a body drifting head first rolls the weapon with it, at most a quarter turn: past it the roll eases back,
so a body upside down to the aim holds the weapon the usual way up; aimed near the
body's up or down the body's facing gives the roll, so it does not spin there. The roll eases toward its target
(`HandWeaponPoseDriver`, 6 per second) and is 0 in the holder's own first-person view (the camera does not roll);
the grip always sits in the real palm, and the hand carrying the grip round the barrel keeps the barrel near where the
upright weapon had it. Wherever the arm is drawn (every view but the holder's own first person) the weapon is turned as
the real hand holds it (`HandWeaponGrip.HeldWeaponRotation`), so hand and weapon turn as one at once and the barrel may
lag the aim a little while the arm catches up; in the holder's own first person it points exactly along the aim; on the holder's own peer right after the look is
applied, elsewhere every frame. The shot leaves the muzzle where the model is shown. In first person the own body is
still hidden (`OwnBodyHider`), so the holder sees the weapon at the hand's place without the arm.

Models are 2× the FBX size (`<Name>View` scale 2, 2026-11-26) so they match the cartoon hands; grip offsets: pistol
(0, -0.12, -0.13), knockdown gun (0, -0.16, -0.05), grenade launcher (0, -0.2, 0.01), rocket launcher (0, -0.21, -0.12),
measured from each model's lower rear (the grip). The FBX are imported Read/Write (QuickOutline reads the mesh). In the
lobby the four lie in a row along the X axis (x -3.8..-1.7, z 1.2).

## Known limits
- A hand weapon placed in a scene (the lobby rack) must not carry `ZenAutoInjecter`: the scene context injects it, and
  the injector's exception stops the injection of the whole scene. The prefabs keep it for items spawned at runtime.
- In first person the arm is not drawn (the whole own body is hidden), only the weapon at the hand.
- The arm follows physics: a hit, a jump or a knockdown moves the weapon with the hand.
- A rejoining player's hand is empty (the item drops on leaving), as for every item.

## Tests
- `Features.HandWeaponModule.Editor.Tests`: `HandWeaponPoseTests` (the grip lands in the palm, the barrel points along the aim and stays upright, an empty aim keeps it along the arm point, rolled, it turns round its barrel, a hand on the rolled grip keeps the muzzle put, a weapon turned as the hand holds it keeps that turn with its grip in the palm; an upright body gives no roll, a tilted one rolls the top to its up, an upside-down one holds it the usual way up, aiming round a head-first body's up does not jump the roll), the swing's pitch raises and lowers the reach and keeps its heading, an aim straight up stays, a pitched reach stops short of straight down, `CrosshairAimTests` (a far point is aimed at from the hand, a point at the barrel or behind the hand gives the view's direction, lowering the view onto the floor turns the aim without a jump), `HandWeaponAimSyncTests` (the aim goes out as it turns, not within the interval, not for a tiny turn; other peers turn toward it without snapping), `HandWeaponShopGuardTests` (every hand weapon item can be held, points back to its definition, has a feel, an injector and crosshair layers, fires a catalog weapon; the pistol: a press within its 1/3 s cooldown is blocked, after it it fires, one shot breaks any small rock and pops any balloon). The spawn prefab guard is in `ModuleCatalogGuardTests`. Play: `LoopSmokePistolCheck`, the pistol step of `CoopTwoProcessTest`.
