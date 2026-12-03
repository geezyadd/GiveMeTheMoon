# PoiEyeModule — the eye point

Players walk a bridge from its start to a big eye; green = walk, yellow = stop, red = freeze inside your circle or the
eye shoots a laser that knocks you back. The first honest finisher opens the dome (spec 05). The walk from the start
(the mark, the strips, the finish) is [PoiPathModule](../PoiPathModule/AGENTS.md). Read the
[root AGENTS.md](../../../../AGENTS.md) first.

## Status (2026-12-03)
In all three contracts as `PoiVariant_Eye` (ContractModule, see there; platform `PoiPlatform_Eye`, 20 m under the flight
plane). Flown on a host: the point was planned and spawned 20 m below the ship, a player put on its start in flight
walked to the finish on green only (no shot, no world shift happened during the walk), the dome opened and exactly one
card lay under it (kinematic). Not checked in flight: dropping from the ship onto it, a world shift during a signal /
circle / shot, landing or leaving during a shot, picking the card up and using it in the observatory.
Played on a host in the lobby (bot input through `CharacterInputBuffer`'s scripted mode, server placements): the eye
wakes green when a player is on the path, cycles green / yellow / red; on red a circle goes down under the marked
player 0.3 s in; standing still is never shot; walking out of the circle on red: the eye flashes, the laser lands
~0.4 s later, the blast knocks the player down and back (1.6 m and 11.5 m in two tries); a player put on the bridge
without the mark: red aim beam, shot after 1 s, aimed again only once back up; walking only on green to the finish:
no shot, the dome opens, the eye sleeps for good (grey, closed), no circles. **Not checked:** two players (a friend's
slap / rocket out of a circle, neighbours of a blast, near-simultaneous catches, laser and blast in the same place on
both), a client and its ping, a late joiner, the flight. No sound (no FMOD events yet; the eye has no sound fields).

## Assembly
`Features.PoiEyeModule` (layer 7; references: Mirror, Zenject, NetworkModelModule, PlayerLifeModule,
PoiChallengeModule, PoiPathModule, ExplosionModule). Installed in `GlobalSceneInstaller` (`PoiEyeModuleInstaller`);
`PoiEyeConfiguration_Default` (Addressables `Configurations`) bound in `ConfigurationInstaller`. Tests:
`Features.PoiEyeModule.Editor.Tests`.

## Key places
| What | Where |
|---|---|
| Rules (pure) | `Core/PoiEyeGame` ticks the parts below each physics step. `Core/PoiEyeSignalCycle`: asleep until a live player is in the path's zone, then green (random 1.5-3 s) -> yellow 0.5 s -> red (random 1.5-2.5 s) -> green (shortened 2026-12-03: the eye was too easy); nobody on the path for 5 s: asleep; finished for good once the point is passed. `Core/PoiEyeRedJudge`: as red begins (`Circle Delay Seconds` 0) a circle for every live player on the bridge or the finish who held the mark when red began and is not knocked down; leaving it is judged by the player's own peer (`Core/PoiEyeOwnCircle`: the middle is where they stand when their circle first shows there, so the check starts when that player sees red whatever the ping; more than `Circle Radius` 0.1 m along the floor, height not counted, is reported once through `PoiEye.CmdReportMoved`) and the server catches them only if they still hold a circle = caught once per red (a knockdown by something else does not excuse); whoever the eye's own blast may reach (blast radius + `Wave Reach Margin`, marked at the landing, before the wave pushes) is not checked again in that red. `Core/PoiEyeIntruderWatch`: unmarked players on the bridge or finish, in any signal, one at a time in arrival order: aimed at 1 s, then shot; leaving the bridge and finish, dying, leaving or going down stops the aim; a knocked down one is aimed at only once up; one whose shot flies waits at the back. A chosen shot is never cancelled: flash 0.25 s, then the bolt flies at 200 m/s after the target (`Core/PoiEyeShot`); the blast goes off 1 m in front of where the target is then, on the eye's side; a target gone leaves its last place |
| Server | `PoiEye` (`NetworkBehaviour` on the point's root): reads the players through `PoiEyeWalkerReader` (the path's last observation of the server's copy of each body: alive and not drifting, knocked down, the mark, in the zone, on a strip or the finish), ticks the game from `NetworkTime`, syncs the signal, the circles (`SyncList<PoiEyeCircle>`), the aim target and the look target (PlayerKey ids), tells every peer when a shot leaves (`RpcShowShot`) and where it lands (`RpcShowHit`) and sets off `ExplosionSmall` at the landing; the point's completed challenge finishes the eye (shots already flying still land) |
| Peers | `PoiEyeSignalView` (closed eye on green / asleep (grey), half lid on yellow, wide open on red and whenever it aims or is about to shoot; the open eye turns to its target; the halo flashes white until the shot leaves), `PoiEyeAimView` (red beam to the aimed player), `PoiEyeShotView` (bolts fly at the target as this peer shows it; trails from the eye to the landing, in the point's axes, fading over 1.2 s); `PoiEyePlayerFinder` finds a shown body by PlayerKey id |
| Numbers | `PoiEyeConfiguration` (signals, sleep, circle delay and radius, aim, flash, laser speed, blast offset, preset and wave margin, trail time, bolt length, turn speed) |
| Prefabs | `GameResources/Prefabs/PoiEye.prefab` (the base, one NetworkIdentity at the root: `PoiChallenge` 1 step, `PoiPath`, `PoiPathFinishChallenge`, `PoiEye`, `OverboardArea` over the three floors with its return point on the start pad; `PathOrigin` at the start's near edge; start pad 15 x 10, bridge 15 x 40 (4 invisible strips of 10 m), finish pad 15 x 12 with the dome; `Eye` 10 m over the far end of the finish (66 m from the start's edge, scale 1.5: a 7.5 m ball, a 12 m halo): `ClosedEye` (lid + slit), `OpenEye` (ball, iris, pupil), `HalfLid`, `Halo`; `EyeViews` with the three views, the aim beam and 3 bolts; `Trails` (4 lines)), the root is the middle of it all (`PathOrigin` 35 m back at the start's near edge), so a flight point's zone covers it; `PoiEye_Lobby.prefab` (variant + `PoiDomeTestReward`; one in `LobbyScene` at (-110, 0, -10) turned -90 deg (the start's edge at (-75, 0, -10)), so the path runs west, away from the islands, the dance at (100, 0, -5) and the test challenge at (0, 0, -95); in the air, so a player can fall off) |

## Known limits
- The blast pushes back unevenly (1.6 m to 11.5 m in the lobby check): `ExplosionSmall` with its centre 1 m ahead at
  the body's middle height. A separate preset can be made if it is too weak or throws players off too often.
- The bolt on a peer follows the target as that peer shows it; the trail and the blast use the server's landing place.
- The red circles are not drawn (the rings under the players were removed on the user's word, 2026-12-03): the rule
  still holds, a player who moves more than the circle radius from where red caught them is shot.

## Tests
`PoiEyeGameTests`: asleep until someone is on the path, the order and times of the signals (also random bounds),
asleep after 5 s alone, a player on the bridge keeps it awake, circles only 0.3 s into red, who gets one (start pad,
finish, lying, unmarked), a jumper's circle, a mark gained during red waits, inside the circle and height are safe,
leaving it chooses a shot, a knocked down player leaving it too, one shot per red, the shot lands after a step back
and into green, flash then flight then the blast 1 m in front on the eye's side, a target gone, the eye's own blast
starts no shot at a neighbour, a friend's push does, an unmarked player: the aim, leaving within it, in turn, lying,
going down during the aim; after the finish no shots, no circles, no aim.
