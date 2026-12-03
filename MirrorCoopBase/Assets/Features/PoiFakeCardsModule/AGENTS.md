# PoiFakeCardsModule — the fake cards point

One player sits at a fixed telescope that points at a constellation on the real sky; only they see it light up and
describe it by voice. The others fly to the plates' island: six plates show six different constellation charts, one
of them right, and each has a card on a low stand. The right card is the point's card; a wrong one is a fake that
explodes after 2 s, and then the telescope turns to a new constellation and new charts come up (spec 07). Read the
[root AGENTS.md](../../../../AGENTS.md) first.

## Status (2026-12-03)
Stage 1 (lobby, right answer): built and played on a host in the lobby. `PoiFakeCards_Lobby` in `LobbyScene` at
(0, 0, 100). Checked through the real paths (seat and stands through `UseController.RequestUse`, leaving the telescope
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
the hand naming canis_minor, the point was `Done` with canis_minor in its state. **Not checked:** two players, a client, voice, a late joiner, real ping; in flight: loading the card at the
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
| Telescope | the `FixedTelescope` child is a nested `Telescope.prefab` without its `NetworkIdentity` (it rides on the point's root identity), `Telescope._isFixed` on (TelescopeModule): same seat, round view, dark cover and E to leave; no mouse turn, no part in the shared search; every peer turns it to the server's aim in `FoundTurnSeconds` 1.2 |
| Highlight | `PoiFakeCardsSky` (root): the server tells only the seated player's peer (`TargetRpc`) the answer and when it lights (after the turn and `SeatRevealDelaySeconds` 0.65 of sitting down), takes it back when they get up, die, leave, are thrown off or the riddle is solved; the peer draws it only while its own `LocalTelescopeModel` is this telescope. `PoiFakeCardsSkyView` (`RiddleSky`, layer `Sky`): its own `ConstellationRevealModel` and two `ConstellationFigureView`s (shown, fading; the renderers need two materials, one per submesh), the same reveal and fade as the shared sky, so an observatory's search never touches it |
| Charts | `PoiFakeCardsChartsView` (`Plates`): when a set shows, each plate's chart is built with `IConstellationChartBuilder` (a tiny probe build for the angular size, then the real one at `ChartPixels` 160 so every chart has the same texel size) and laid on two quads (`PoiFakeCardsChart`: lines, stars; transparent unlit material copies) turned by the plate's turn; textures and materials are destroyed on every set change and when the point goes |
| Lobby reward | `PoiFakeCardsTestReward` (only on `PoiFakeCards_Lobby`): the right card spawns PoiChallengeModule's test item at the stand and hands it to the guesser |
| Sign | `PoiFakeCardsFinderView`: "Card found by <name>" over the plates once solved (the name is synced) |
| Numbers | `PoiFakeCardsConfiguration`: fuse, new set delay, seat reveal delay, the fake card prefab, its explosion preset (`ExplosionSmall`), chart pixels |
| Prefabs | `GameResources/Prefabs/PoiFakeCards.prefab` (one `NetworkIdentity` at the root: `PoiChallenge` 1 step, `OverboardArea` over all seven floors with its return point on the telescope island, `PoiFakeCards`, `PoiFakeCardsSky`); telescope island 8 x 8 m at (0, 0, -11) with the telescope in its middle; `Plates`: six 7.2 x 7 m floors on an arc of 20 m around the telescope (-50..+50 deg, so they touch: one island), each with a dark 4.2 x 4.2 m plate and a stand at its near edge; the gap to the telescope island is 12.5 m (the running jump is 6.2 m, PoiPathModule), the farthest corner ~23.5 m from the telescope. `PoiFakeCards_Lobby.prefab` = variant + `PoiFakeCardsTestReward`. `PoiFakeCard.prefab`: a copy of the test item (card look, `Grabbable` not storable) + `PoiFakeCard` |

## Tests
`PoiFakeCardsRiddleTests` (six different constellations with one answer, the answer never repeats the last one, never
another point's while the other plates may show them, no answer left = no set, the right card locks every stand, the
first wrong press locks every stand and gives one fake, the next set after the delay and never before the blast, a
press on the old set is refused in the new one, the first set shows at once), `PoiFakeCardsSkyWatchTests` (only the
sitter gets it, every way of leaving takes it back, the next sitter gets the current one, a swap, a new set again to
whoever stays, a solved riddle takes it back and shows nothing more). Every catalog constellation fitting the
telescope's pitch limits and round view is TelescopeModule's `TelescopeConfigurationGuardTests` (the fixed telescope
uses the same configuration).
