# TentacleModule — the tentacles

The director's card `ship_tentacle_anchor`: with no warning at all a tentacle comes out of the void ahead of the
cruising ship, grabs its bow fast and holds it still until the crew kills it (guns or slaps). The card
`ship_tentacle_grabber`: a grabber snatches a player off the flying ship and holds them up out there until the crew
turns back and knocks it off (see Grabber card). The grabber also stands in the lobby (it throws). The breakers that
pull the ship apart are not built. Read the
[root AGENTS.md](../../../../AGENTS.md) first. Change this module's description here.

**PLACEHOLDER ART:** everything in `GameResources/Placeholder/` is placeholder and must be remade by the artist before
any public build (see the README there).

## One base, a variant per kind
Every tentacle is the prefab `Placeholder/Tentacle_Base` (`TentacleBody`: the ragdoll chain, the void, unreeling and
reeling, the IK reach to a grip, slaps, the hitboxes) plus its kind's own component on a prefab variant:
`Tentacle_Anchor` (`TentacleAnchorGrip`: holds a point on its holder, tip pinned) and `Tentacle_Grabber`
(`TentacleGrabberHand`: catches a player). A new kind is a new variant of the base with its own component; tune the
look, the void and the timing on the base. `TentacleConfiguration` points at the variants (`AnchorPrefab`,
`GrabberPrefab`). The grip is a point in a transform's space or in the world (`TentacleBody.SetGrip`, any time);
`PinsTipOnGrip` pins the tip on it once reached; `Shot` tells a weapon's shot striking it on every peer that fires or
replays it (`TentacleHitbox` is an `IWeaponImpactFeedback`), so a tentacle the server does not know counts its hits.
The grabber's body differs from the base in two ways (`TentacleAssetsBuilder.TuneGrabber`, applied when its variant is
built): its own profile `Placeholder/TentacleGrabberRagdollProfile` (a copy of the base one with no pose torque) and its
joints' twist (`angularYLimit`, the roll about the bone) limited to 8 degrees. The pose torque turns every segment toward
its animated world axes; the animated chain is rolled against the physical one (the base about 37 degrees) and, while
the chain IK swings the tip around fast, kinked (single joints at 120-160 degrees), so the torque wound the segments up
far past their joint limits (60-90 degrees of roll a joint) and the skin flattened into a ribbon. The joint drives
still bend it into the pose and the pose force still pulls it there. The anchor has the same roll at its base.

## Assembly
`Features.TentacleModule.Contracts` (no references): `ITentacleCatchable` (a body a grabber can catch: a player's
ragdoll, PlayerBodyModule's `PlayerTentacleCatch`) and `ITentacleCatchableRegistry` (bound to
`TentacleCatchableRegistry` in the installer).
`Features.TentacleModule` (layer 6; references: Ship, TentacleModule.Contracts, ExplosionModule.Contracts, ShipImpactModule, WeaponModule.Contracts, DirectorModule.Contracts,
GameCoreModule.Contracts, DebugModule.Contracts, NetworkModel, TargetModule, ActiveRagdollModule, Unity.Animation.Rigging, Mirror, Zenject). Installed by
`TentacleModuleInstaller` in `GlobalSceneInstaller`; `TentacleConfiguration_Default` in `ConfigurationInstaller`
(Addressables `Configurations`); GameCore's `TentacleNetworkChannelSystem` registers the client handlers on every client
start. Editor: `Features.TentacleModule.Editor` (Tools -> Tentacle -> Build Tentacle Assets: rebuilds the base and its variants; Build Tentacle Variants: keeps the base, makes the missing variants). Tests:
`Features.TentacleModule.Editor.Tests`.

## How it goes
- **Start** (server, `TentacleThreatHandler`): only in cruise, with no tentacle holding the ship yet.
  `TentacleGrabRule`: the grip is the bow (ship space: the front of the box around the hull, in its middle) on the
  deck edge plus `GrabHeightMeters` (0.2). The root is fixed in the world: `RootOutMeters` (5) ahead of and
  `RootDownMeters` (5) below the grip as it will be when the ship stands (it flies on for `HoldDelaySeconds`, then
  brakes: speed x delay + speed² / 2 x brake ahead along its travel, `ShipBase.CruiseVelocity`: the cruise speed along the heading, 0 when the ship stands), upright (the chain grows along the root's up, straight out of the flat anchor effect) and turned about the vertical to face that grip. So
  the ship runs into the hold instead of carrying the tentacle along. The card runs until the tentacle lets go.
- **Hold** (server, `TentacleHoldSystem`, every physics step, from `HoldDelaySeconds` (0.6) after the spawn, when
  the tentacle has closed on the bow; before that the ship flies on): `ShipBase.Hold` (`IShipHold`, ShipModule): the
  ship's own speed brakes to 0 at `BrakeAcceleration` (30 m/s²) whatever the throttle says; the helm still turns it, but only as far as the tentacle gives
  (`IShipTurnLimit` on `TentacleAnchor`, `TentacleReachRule`): a turn step that pulls the grip further from the root
  is refused once the root-to-grip distance reaches 0.7 of the chain's length (`TentacleAnchor.TAUT_SHARE`,
  `TentacleBody.ReachMeters`, read from the prefab), so it does not tear; turning back is always allowed.
  **Miss:** at `HoldDelaySeconds`, if the grip would come to a stop (current cruise velocity braked at
  `BrakeAcceleration`) beyond that taut length (`TentacleReachRule.CanHold`), it never holds: `TentacleServer.Miss`
  sends the end, the ship flies on, and the tentacle that reached for it sinks away.
  It does not drag the ship anywhere: `DragSpeed` and `JerkSpeed` are 0 (off). Set above 0 they drag it back along
  the heading (`IShipKnockback.SustainKnockback`) and jerk it every 3-5 s (a push, a shake on every peer through
  `ShipImpactSync`, no damage, and the view's snap). The ship leaving cruise frees it.
- **Kill:** `Health` 100. Weapons: each segment's capsule on layer `FieldRock` (`TentacleHitbox`, id
  `TentacleTargetIds`, tag 0x7E), answered on the server by `TentacleWeaponTargetSystem`. Slaps: the prefab's `Target`
  has every segment's rigidbody as a part, so a hand touching any segment lands (also from a player drifting in
  space); the touched segment is knocked away like a slapped head (hand velocity x6, at least 14, at most 40 m/s) and 3
  segments on each side get x0.6 less per step, on the peer where it
  landed, and the host's copy of the slap hurts it by `SlapDamage` (20) on the server. At 0 it lets go: the ship is
  released and its throttle lever goes back to 0 (`ShipBase.ServerCutThrottle`), so it stays where it was freed until
  the crew moves the lever.
- **Network:** `TentacleSpawnMessage` (id, grip in ship space, root position and rotation in the world),
  `TentacleJerkMessage`, `TentacleEndMessage`. Joining is closed in flight.
- **Body** (every peer, `TentacleShowSystem` / `TentacleBody`; the ship it grips is the run's ship on the server and
  the client binding's ship (`IShipClientBindingModel`) on a remote client, where the run binding stays empty): an active ragdoll (ActiveRagdollModule), cosmetic per
  peer like the players' bodies: only the grip, the root, the jerks and the end go over the network. Profile
  `Placeholder/TentacleRagdollProfile` (one limb per spline bone, 40 kg / spring 6000 / radius 0.6 m at the root to
  8 kg / 1500 / 0.18 m at the tip, radius multiplier 1.3, joints within 60°, no gravity; the builder keeps a profile
  that is already there with one limb per bone, so hand tuning survives a rebuild). `AnimatedPoseSampler` runs the animator with the
  chain IK (`ChainIKConstraint` spline_def_01 -> 16, its `RigBuilder` kept off) built into the graph,
  `AnimatedPoseFollower` pulls the segments to that pose. The prefab is not parented to the ship: its root stays at
  the world point (`TentacleShowSystem` is an `IWorldShiftFollower`, a floating-origin shift moves it); the first
  segment is kinematic and pinned to the root point every step; while holding the tip is pulled onto the grip, and once the IK
  rig weight reaches `_pinAtReach` (0.95) and the grip is within the chain's length the tip turns kinematic and sits
  exactly on the grip from then on; a grip out of reach it only reaches for (no stretched pin) until the server's end. The IK target gets the
  sampler's animated pose shift (`RigEvaluating`) so the Appear motion does not move the grip. The segments are solid:
  players bump into them and push them; only the colliders of the ship's own `NetworkIdentity` (not under a
  `RagdollLimb`) are ignored, so the hull does not fight the grip and riders still collide. Appear plays on the animator's Appear layer, after `_reachDelaySeconds` (0.1) the IK reaches for the grip
  over `GrabSeconds` (0.4); on release (no Disappear animation) the segments stop colliding and the body is removed after `GoneSeconds` (1.5).
  **Out of the void and back:** the anchor effect (the void) opens over `_portalSeconds` (0.25) on the spawn; the
  tentacle unreels out of it over `_riseSeconds` (0.5, fast first): the segments are kinematic, the pose it reaches
  the grip with (each on its parent at its bind offset, turned by the animated pose) is the curve, and the chain
  slides out along it tip first from the hole below the root, so the fast coming out and the Appear twist do not
  wind it against its joint limits; out, physics takes them; on release
  it is reeled back into the void along its own curve (`_sinkSeconds`, 0.6, speeding up): the segments turn
  kinematic, the curve they stood on is kept, each slides back along it and down into the hole below the root, so
  whatever its pose all of it goes in through the middle of the void; then the void closes over `_portalSeconds`;
  both squeezed to fit `GoneSeconds`; once it is closed the renderers are off. The skinned renderers recompute their bounds from the bones
  every frame (`updateWhenOffscreen`, set in `Awake`): the stored bind-pose bounds sit around the root, so a reached-out
  chain with only its tip in view was culled whole. The material
  (`M_Tentacle_0`) uses `Tentacle/Portal Lit` (`GameResources/Shaders`): URP Lit whose vertex passes press everything
  below the plane `_PortalPlane` (set per renderer through a property block, horizontal through the void) flat onto
  it, so only what has come out of the hole shows. Risen out and holding, the plane lies `_pressBelowMeters` (2) below the void,
  so the thick base bending over it is not pressed flat (no squashed, stretched base); rising and sinking it is on
  the void. Unset (zero) it changes nothing.
  The root point carries `AnchorEffect`: Solodream's `BlackHole` effect (`Assets/Global/Packages/Solodream/
  BlackHoleEffect`, a nested prefab, scale 8; the builder's `ANCHOR_EFFECT_PATH` / `ANCHOR_EFFECT_SCALE`), the void it
  grows out of: laid flat (its planes lie in their local XZ: world rotation identity) at every spawn (`TentacleBody._anchorEffect`), its colliders removed by the builder
  and its `Swirl` drawn after its `Distortion` (sorting order 1: the distortion paints the opaque scene over what is
  behind it and would wipe the purple bands out), overrides on the nested prefab. No sounds.

## Explosions
`TentacleBody` is an explosion receiver (ExplosionModule.Contracts) while it holds, on every peer: an
`IExplosionReachPoint`, so the wave reaches it at its segment nearest the blast, not at one centre point. Its segments
are thrown by `_explosionPushShare` (0.5) of the wave's velocity change and `Exploded` tells the wave's speed there.
Damage: the configuration's `ExplosionDamagePerSpeed` (8) x that speed (Medium, 22 m/s at the centre: about 160 two
metres off, one blast knocks it off; Small, 15: 120 point blank, less farther). The lobby stands count it on their peer;
in flight the host's copy of the wave hurts the tentacle on the server (`TentacleShowSystem`), like a slap.

## Grabber
`TentacleGrabberHand`, every peer: comes out of the void, its tip chases the player's middle
(`ITentacleCatchable.GripPoint`); within `_catchMeters` (0.9) of it, out of the void, it catches them (not one already
caught or seated; given up after `_giveUpSeconds`, 2.5). Caught, the player goes limp and their root limb is pulled onto
the carry point every physics step (see below) (`PlayerTentacleCatch`, on every peer with an awake ragdoll of that player: the owner's
real body and the others' copies alike, as with an explosion's wave; the ragdoll is cosmetic per peer, so a copy left to
the sync hung upright under the tip; while a copy is held its `BodyCopyDriver.IsMovedLocally` stops the owner's packets
from correcting it, or the tip and the correction toward the owner's spot a ping in the past pulled it both ways and it
jerked; let go, the packets take over again), and the tentacle stops colliding with their limbs. It lifts them over `_liftSeconds` (0.6) to
`_liftOutDegrees` (12) from straight up above the void, toward where they were caught. The player is held and swung
`_holdReachShare` (0.85) of the chain's length from the root: much closer and the chain has more length than it needs,
so the chain IK folds it into sharp kinks (joints bent and twisted 60-90 degrees) and the skin looks flattened. Then the mode
(`TentacleGrabberMode`):
- `Throw` (the lobby stand): holds `_holdBeforeThrowSeconds` (0.4), then swings on an arc around the root in the
  upright plane through the throw point (radius: the same hold distance; angles from straight up, positive toward
  the throw): a slow wind-up back over the void to `_windUpDegrees` (35) over `_windUpSeconds` (0.6), then a whip
  forward to `_swingEndDegrees` (75) over `_swingSeconds` (0.4) that speeds up all the way (ease-in); while it winds up
  and swings the tip is pulled `_swingPullScale` (3) times harder onto the grip (`TentacleBody.GripPullScale`), or it
  trails the arc. The player is let go once they (not the tip, which they trail on the swing) pass `_releaseDegrees` (35: over the deck, where gravity holds),
  as a lob onto the throw point topping out `_throwApexMeters` (2) above the higher end (`TentacleThrowRule`); they stay
  limp 1.2 s. It follows through at the swing's end for `_followThroughSeconds` (0.3), then sinks away.
- `HoldUntilKnockedOff` (the game card): keeps them up until `LetGo` (a slap, guns: whoever runs it decides) and
  thrashes them from side to side meanwhile: the grip swings across `_thrashDegrees` (40) either way of the lift point
  and a third of that in and out on its own beat, one swing there and back in `_thrashSeconds` (1.4), reaching full
  swing `_thrashRampSeconds` (0.5) after the lift, on the hold distance from the root, the tip pulled `_swingPullScale`
  harder. It is a function of the time since the lift and the tentacle's id only, so every peer thrashes alike with
  nothing sent. In play: the player swings about 8 m either way, joint twist mostly under 16 degrees.
While a player is held, the grip of every phase (lift, hold, thrash, wind-up, swing) is not the tentacle's target: it is
a carry point that drags the player (`ITentacleCatchable.HoldAt(point, velocity)`), and the tentacle follows the player
instead. At the end of each step the grip is moved onto the player's root limb, one step ahead by its velocity
(`GripPoint + GripVelocity * dt`, `TentacleBody.MoveGrip`: no unpin), and the tip sticks to it
(`TentacleBody.SticksTipToGrip`: once reached, the tip's velocity is set to close the gap in one step, at most
`_maxStickSpeed` 80 m/s, instead of a kinematic pin, which wound the chain up to 139 degrees). So the player hangs on the
tip with no gap to see (in play: 0.44 m on average, at most about 1 m) and stays a limp ragdoll. Caught, the tip sticks;
`LetGo` and `Throw` turn it off.
`LetGo` drops the player as they are and sinks it away. No animation clips of its own yet: the IK moves the tip.
Caught, the player drops everything they carry (`PlayerTentacleCatch` calls `GrabController.ServerDropEverything` on
the server's copy of the catch, the same as on death; also on the lobby stand).

## Grabber card
`ship_tentacle_grabber` (`TentacleGrabberThreatHandler`, server): only in cruise, one grabber at a time, for a random
player riding the ship who is not seated and can be caught, and only with at least `GrabberMinPlayersAboard` (2)
players aboard (seated count): alone nobody could knock it off. The debug window's Start ignores that rule
(`ThreatContext.IsForced`), so it can be tried alone. No warning. Its root is fixed in the world, not on the
ship: `TentacleGrabRule.SideRoot` puts it just past the hull's side nearest the player
(`GrabberRootOutMeters` 0.5) and `GrabberRootDownMeters` (5) below the deck, level with the player along the ship, then
`GrabberLeadSeconds` (0.8) of the ship's cruise ahead, so the player rides into its reach while it comes out. It snatches
them and holds them up there (`HoldUntilKnockedOff`); the ship flies on, so the crew has to turn back for them.
`TentacleServer.StartGrabber` sends `TentacleGrabberSpawnMessage` (id, the player's net id, root in the world); every
peer's `TentacleShowSystem.ShowGrabber` spawns the grabber variant for its own copy of that player (upright, facing
them). Health, slaps, guns and explosions as the anchor's (the configuration's `Health` 100, `SlapDamage` 20: five
slaps, or shots, or one blast nearby), counted on the server; at 0 `TentacleEndMessage` (killed) and every peer drops
the player as they are. It also ends (not killed) when the ship leaves cruise (`TentacleHoldSystem`), when the card is
cancelled, and when the host's copy lets go on its own (it never reached the player in `_giveUpSeconds`, or the player
is gone: `LetGone` on the host ends it on the server). Anchors and grabbers share one id range.
Debug window -> Director -> "Start: Tentacle grabber" (host, in cruise, with a player on the deck; works alone too).

## Debug
Lobby, grabber: `TentacleGrabberStand` in `LobbyScene` at (-6, 0, -18), a 7 x 7 deck west of the anchor's stand (its
`Deck` a floor of `OverboardArea`) with a marked 3 x 3 zone (`Zone`, a trigger on Ignore Raycast; a player's middle
inside it counts). Every peer alone: a player in the zone is caught by a grabber out of the void on `Root` (local
(0, -5, -8): beyond the deck's south edge, 5 m below it, so the zone is about 0.85 of the chain's length away and the
reach does not fold it; it reaches up over the edge) and thrown
onto `ThrowTo` ((-6, 0.46, -5), on the spawn island). One slap (`_slapsToLetGo`), guns (`_shotDamage` 25 per shot of
the configuration's `Health` 100) or explosions (below) knock it off first and drop the player; `_cooldownSeconds` (3) after it is gone the zone
catches again.
Lobby, anchor: `TentacleTestStand` in `LobbyScene` at (2, 0, -17), a 6 x 6 deck off the south edge of the spawn island (its
`Deck` is a floor of the lobby's `OverboardArea`) with a post. `TentacleLobbyStand` (every peer alone, nothing over
the network) makes a tentacle hold the post's `Grip`; `_slapsToLetGo` (1) slaps or guns (`_shotDamage` 25 per shot of the
configuration's `Health`, counted on this peer from `TentacleBody.Shot`) knock it off, `_regrabSeconds` (2)
after it is gone a new one grabs again, round and round. The stand's own colliders are ignored like a ship's.
Debug window -> Director -> "Start: Tentacle anchor" (host, in cruise).
Debug window -> Director -> "Tentacle test stand: spawn" / "remove" (`TentacleTestStandDebugSystem`, editor and
development builds, local only, anywhere incl. the lobby): a tentacle gripping a point 2.5 m in front of the camera,
0.5 m below, with local health; slaps log `[Tentacle] Test stand slapped: health X`, at 0 it lets go. For tuning
the profile and colliders: change `Placeholder/TentacleRagdollProfile`, run Tools -> Tentacle -> Build Tentacle
Assets, spawn again.

## Known limits
- The numbers are first guesses, not tuned in play. Not checked with two players.
- The grabber card: each peer's tip catches its own copy of the player; only the player's own peer moves the body. A
  player far behind the ship is held until the crew comes back: nothing else ends it while the ship cruises.
- The grabber stand: each peer decides alone who walks in, so two peers can see it catch at slightly different
  moments; only the caught player's own peer moves their body.
- The slap's damage counts on the host only (where every attacker's body is simulated); its push shows on every peer
  that saw it.
- The segments do not ride the ship as a carrier: while the ship is held it barely moves, a jerk makes them lag.

## Tests
`TentacleTargetIdsTests` (round trip, other targets), `TentacleGrabRuleTests` (side and deck edge, root placement,
clamped along), `TentacleThrowRuleTests` (the lob lands on the throw point, tops out at the apex), the grabber's side root in
`TentacleGrabRuleTests`.
