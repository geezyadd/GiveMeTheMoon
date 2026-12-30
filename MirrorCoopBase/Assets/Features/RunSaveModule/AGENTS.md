# RunSaveModule — the saved runs

Read the [root AGENTS.md](../../../../AGENTS.md) first (game, rules, module map). Change this module's description
here, not in the root file.

Since 2026-12-28, made for the playtests: a run that broke is started again from its last save. The save lies on the
host's computer, only that host can continue the run.

## Slots
- The menu's Host opens the slots window ([MenuModule](../MenuModule/AGENTS.md)): continue a slot, start a new game in a
  free one or over an old one. `RunSaveSession` (Data) carries the choice into the run.
- `RunSaveSlots` (Data): a slot is one file, `run_slot{n}`, through [SavingSystemModule](../SavingSystemModule/AGENTS.md);
  every save writes over the last. A run saved in a bad state is mended by what is saved, not by older copies: facts (a cartridge
  not offered / on the island / taken / its game won), never positions, so the load puts things where the players can reach them.
- A run hosted from the menu's debug panel (local network) is not saved.
- Going back to the lobby and starting again in the same session continues from the last save.

## When
`RunSaveKeeper` (object `RunSave` in `DiveScene`, server only): every 60 s and 2 s after money was spent, numbers in
`RunSaveConfiguration_Default`. One save took 13 ms in the editor for 1 950 rocks (about 76 KB of rocks).

## What
| Saved | By |
|---|---|
| crew money, open tier, earned, every player's experience (an older save has only the crew's: everyone in it goes on from that), blueprints, crew upgrades, the yellow plane's cartridges | `RunSaveCrew` |
| each player's upgrade levels, bought tools, crystals in the pocket, by the stable player key | `RunSavePlayers` |
| every rock (place, size, class, shape, vein, health left) and the air islands | `DiveFieldCapture` (DiveModule), packed by `RunSaveFieldCodec` |

- Rock classes are matched by name: a rock of a class that is gone is left out.
- A continued run has no opening, everybody starts at the shop. A player who joins later gets their own data then.
- The bought drill comes back in the hand.

**Not saved:** crack drawings, crystals lying or flying, binding bombs on rocks, half-opened veins (whole again), where the
players stood. The rocks of the start path fly in anew.

## Assembly
`Features.RunSaveModule.Data` (layer 2) and `Features.RunSaveModule` (layer 10, it reads the shop, the dive, the upgrades
and the plane).

## Checked
Tests: `Features.RunSaveModule.Editor.Tests` (the slots, the field's packing). In Play mode as a host on 2026-12-28:
save, stop, continue; money, levels, tools, blueprint, cartridges, all 1 943 rocks and a half-broken one came back. **Not checked:** a continued
run with a second player, a release build. Joining a running dive (new run, over LAN, a test client process) was checked the
same day: see "Joining a running session" in [Connection](../Connection/AGENTS.md).
