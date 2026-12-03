# PoiFakeCardsModule — the fake cards point

One player sits at a fixed telescope that points at a constellation on the real sky; only they see it light up and
describe it by voice. The others fly to the plates' island: six plates show six different constellation charts, one
of them right, and each has a card on a low stand. The right card is the point's card; a wrong one is a fake that
explodes after 2 s, and then the telescope turns to a new constellation and new charts come up (spec 07). Since
2026-12-03 the telescope player is locked in under an opaque dome (the user's rules, replacing spec 07's "not locked in"
and "no dome"): only they see the sky and must explain it by voice, nobody else can go and look. Read the
[root AGENTS.md](../../../../AGENTS.md) first.

## Status (2026-12-03)
Stage 1 (lobby, right answer): built and played on a host in the lobby. `PoiFakeCards_Lobby` in `LobbyScene` at
(0, 0, 200) (moved from z 100 to clear the voice test platform). Checked through the real paths (seat and stands through `UseController.RequestUse`, leaving the telescope
with a real E key event): sitting down lights the riddle's constellation in the telescope's view only on the seated
peer, E takes it away; the right stand completes the challenge, the test item goes into the presser's hand, the
charts and cards go at once and "Card found by Player" shows. The lobby's normal telescopes still turn by the mouse and
take part in the search; the fixed one does not turn by the mouse and does not set the search's observation.
Stage 2 (wrong answer), host, lobby: a wrong stand gives the presser the fake card at once (not storable, no
`PoiHintItem`); a second press on another stand right after it did nothing; the charts and cards went at once, the
telescope turned to a new answer (a different one every time: gemini -> aquila -> ... -> gemini), the new set showed
4 s after the press; the fake exploded after 2 s in the hand and knocked the presser off the plates; held Q threw it
(14 m away, falling) and it went off where it was (checked with the fuse raised to 10 s in memory for the throw, then
put back).
Stage 3 (flight): `PoiVariant_FakeCards` in all three contracts (ContractModule). Flown on a host: the courier contract
planned it (planned constellation pisces, the others aquila and cetus), its platform spawned under the flight plane, the
riddle ran (answer canis_minor, never one of the other points'), the right stand put the contract's card (`PoiHint`) in
the hand naming canis_minor, the point was `Done` with canis_minor in its state. Lock (2026-12-03), host, lobby, through the real paths (seat via `UseController.RequestUse`, real keyboard E events):
sitting down locked the host in and closed the dome (solid, opaque, the view only the sky); a tap of E did nothing;
E held over 2 s gave up: the dome opened, the host stood on the island, the set changed (1 -> 2) and showed 4 s later;
the hold bar under the crosshair filled in the telescope view and went back to 0 when E was let go early (seated
still; checked with the hold time raised to 12 s in memory); sitting again locked again; the right card (pressed by
`ServerPress` with the host's identity, since the seated host cannot reach the stands: not the input path) opened the
dome and lifted the lock, and then a tap of E left. A lobby telescope still turned by the mouse and a tap of E left.
**Not checked:** two players, a client, voice, a late joiner, real ping; the push of the others off the island and the
dome staying solid against them (needs a second player); a locked player who dies or leaves; in flight: loading the card at the
observatory and finding it there (covered by `ContractPoiGuessTests`), a lost card, a world shift during a fuse, landing
or leaving the session while seated or while a fuse burns.

## Assembly
`Features.PoiFakeCardsModule` (layer 7; references: Mirror, Zenject, NetworkModelModule, PoiChallengeModule,
TelescopeModule, ConstellationModule and its Data, ConstellationSearchModule, GrabModule, ExplosionModule,
PlayerLifeModule, ContractModule.Data, PlayerProfileModule.Data, Game.Connection, Unity.TextMeshPro). Installed in
`GlobalSceneInstaller` (`PoiFakeCardsModuleInstaller`); `PoiFakeCardsConfiguration_Default` (Addressables
`Configurations`) bound in `ConfigurationInstaller`. Tests: `Features.PoiFakeCardsModule.Editor.Tests`.

## Key places
| What | Where |
|---|---|
| Rules (pure) | `Core/PoiFakeCardsRiddle`: a set = as many different catalog constellations as plates, one the answer, each chart turned at random; the answer is never the last one nor one of the excluded (the active contract's regular points' constellations, `PoiFakeCardsTakenConstellations`; this point's own planned one is among them and never goes on a card); no possible answer: `TryMakeSet` fails, the server logs an error and runs no riddle. The first press accepted on the shown set decides it (`Right` solves for good, `Wrong` hides the set at once); a press carries the set number this peer showed, so one made on an old set is refused in a new one. After a wrong press the next set is made at once (the telescope turns to it) but shows only `NewSetDelaySeconds` 4 later and never before the fake's fuse 2 s. `Core/PoiFakeCardsSkyWatch`: who gets the answer: only the player at the telescope (player object's netId), only while a set runs; a new sitter, a new set or a solved riddle say whom to show / take it from |
| Server | `PoiFakeCards` (`NetworkBehaviour` on the root, `IPoiGuessRewardGate`): runs the riddle, syncs the set (`SyncList<PoiFakeCardsPlate>` ids + turns, the set number, when it shows) but never the answer; points the fixed telescope at the answer (`IConstellationAimService.TryGetDirection`, so the sky's yaw counts; `Telescope.ServerPointAt`). Right: completes the point's `PoiChallenge` with the presser's key, remembers the finder's name (synced), opens the gate (`OnServerOpened`, `RewardPose` = the pressed stand's card point, `GuessedConstellationId`, `ServerHandOver` = `GrabController.ServerGive` to the guesser; full hands leave the reward on the stand) |
| Stands | `PoiFakeCardsStand` (`InteractableBase` on each stand, layer `Interactable`): a card look-alike without `Grabbable`, shown only while a set is up; E sends `CmdPress(setNumber)` from `OwnerUse` (not the plain use command, which carries no set); the server checks reach (`InteractionReach`) and that the presser lives |
| Lock | `Core/PoiFakeCardsLock` (pure): whoever sits at the telescope while a set runs is locked in; it opens when no set runs (solved, stopped), the locked player is no longer the seated one (left the session, died, thrown off) or they give up; a plain leave of the locked player is refused; the next sitter is locked again. `PoiFakeCardsSeatLock` (root, server): steps it every frame, sets `Telescope.ServerSetLocked`, closes / opens the dome, frees the seat of a dead seated player (a locked one cannot get up by themselves), and on the telescope's give-up request (`OnServerGiveUpRequested`, only from the observer) opens, frees the seat and asks the riddle for a new set (`PoiFakeCards.ServerGiveUp` -> `PoiFakeCardsRiddle.TryGiveUp`: the set goes at once and the next shows `NewSetDelaySeconds` later, no fake). A wrong card keeps the lock: the set changes, the sitter stays and sees the new answer. While locked, explosions do not throw the sitter off (TelescopeModule) |
| Dome | `PoiFakeCardsDome` (root, synced: closed, when it changed, solid): the `Dome/Shell` (a 6.2 m hemisphere mesh `GameResources/Meshes/PoiFakeCardsDome`, opaque `PoiFakeCardsDome.mat`, a `MeshCollider`) grows over `DomeSeconds` 1 when it closes and shrinks when it opens, the same server time on every peer (`Core/PoiFakeCardsDomeCover`), so a late joiner sees it as it is. While closed the server pushes every other live player within `DomeKeepOutRadius` 6.5 m of the island's middle (across and up) out: an explosion `DomePushExplosion` (`ExplosionSmall`, no damage) `DomePushOffset` 1 m from them toward the middle, again every `DomePushRepeatSeconds` 1.5 while they stay in; the collider is on only once fully closed with nobody but the sitter inside, so nobody is shut in. The overboard return point is on the plates (0, 1, 6), not inside the dome |
| Telescope | the `FixedTelescope` child is a nested `Telescope.prefab` without its `NetworkIdentity` (it rides on the point's root identity), `Telescope._isFixed` on (TelescopeModule): same seat, round view, dark cover and E to leave; no mouse turn, no part in the shared search; every peer turns it to the server's aim in `FoundTurnSeconds` 1.2 |
| Highlight | `PoiFakeCardsSky` (root): the server tells only the seated player's peer (`TargetRpc`) the answer and when it lights (after the turn and `SeatRevealDelaySeconds` 0.65 of sitting down), takes it back when they get up, die, leave, are thrown off or the riddle is solved; the peer draws it only while its own `LocalTelescopeModel` is this telescope. `PoiFakeCardsSkyView` (`RiddleSky`, layer `Sky`): its own `ConstellationRevealModel` and two `ConstellationFigureView`s (shown, fading; the renderers need two materials, one per submesh), the same reveal and fade as the shared sky, so an observatory's search never touches it |
| Charts | `PoiFakeCardsChartsView` (`Plates`): when a set shows, each plate's chart is built with `IConstellationChartBuilder` (a tiny probe build for the angular size, then the real one at `ChartPixels` 160 so every chart has the same texel size) and laid on two quads (`PoiFakeCardsChart`: lines, stars; transparent unlit material copies) turned by the plate's turn; textures and materials are destroyed on every set change and when the point goes |
| Lobby reward | `PoiFakeCardsTestReward` (only on `PoiFakeCards_Lobby`): the right card spawns PoiChallengeModule's test item at the stand and hands it to the guesser |
| Sign | `PoiFakeCardsFinderView`: "Card found by <name>" over the plates once solved (the name is synced) |
| Numbers | `PoiFakeCardsConfiguration`: fuse, new set delay, seat reveal delay, the fake card prefab, its explosion preset (`ExplosionSmall`), the dome (time, keep-out radius, push offset, push repeat, push preset), chart pixels. The give-up hold time is TelescopeModule's `GiveUpHoldSeconds` 2 |
| Prefabs | `GameResources/Prefabs/PoiFakeCards.prefab` (one `NetworkIdentity` at the root: `PoiChallenge` 1 step, `OverboardArea` over all seven floors with its return point on the plates (it was on the telescope island until the dome),
`PoiFakeCardsDome`, `PoiFakeCardsSeatLock`, `PoiFakeCards`, `PoiFakeCardsSky`); telescope island 8 x 8 m at (0, 0, -11) with the telescope in its middle; `Plates`: six 7.2 x 7 m floors on an arc of 20 m around the telescope (-50..+50 deg, so they touch: one island), each with a dark 4.2 x 4.2 m plate and a stand at its near edge; the gap to the telescope island is 12.5 m (the running jump is 6.2 m, PoiPathModule), the farthest corner ~23.5 m from the telescope. `PoiFakeCards_Lobby.prefab` = variant + `PoiFakeCardsTestReward`. `PoiFakeCard.prefab`: a copy of the test item (card look, `Grabbable` not storable) + `PoiFakeCard` |

## Tests
`PoiFakeCardsRiddleTests` (six different constellations with one answer, the answer never repeats the last one, never
another point's while the other plates may show them, no answer left = no set, the right card locks every stand, the
first wrong press locks every stand and gives one fake, the next set after the delay and never before the blast, a
press on the old set is refused in the new one, the first set shows at once), `PoiFakeCardsLockTests` (locked on sitting while a set runs, not without a set, a short leave refused, a wrong card
keeps the lock, giving up lets go and the riddle makes a new set shown after the delay, nobody else can give up, open on
solve, open when the sitter is gone, the next sitter is locked again), `PoiFakeCardsDomeCoverTests` (closing and opening
over the time, a late look), `PoiFakeCardsSkyWatchTests` (only the
sitter gets it, every way of leaving takes it back, the next sitter gets the current one, a swap, a new set again to
whoever stays, a solved riddle takes it back and shows nothing more). Every catalog constellation fitting the
telescope's pitch limits and round view is TelescopeModule's `TelescopeConfigurationGuardTests` (the fixed telescope
uses the same configuration).
