# PoiEyeModule — the eye point

Players walk a bridge from its start to a big eye; green = walk, yellow = stop, red = freeze inside your circle or the
eye shoots. The first honest finisher opens the dome (spec 05). Read the [root AGENTS.md](../../../../AGENTS.md) first.

## Status (2026-12-02)
Stage 1 only: the eye's bridge with the walk check of [PoiPathModule](../PoiPathModule/AGENTS.md) and the dome; no eye
yet. Played on a host in the lobby (see PoiPathModule's status).

## Key places
| What | Where |
|---|---|
| Prefabs | `GameResources/Prefabs/PoiEye.prefab` (the base, one NetworkIdentity at the root: `PoiChallenge` 1 step, `PoiPath`, `PoiPathFinishChallenge`, `OverboardArea` over the three floors with its return point on the start pad; `PathOrigin` at the start's near edge; start pad 15 x 10, bridge 15 x 40 (4 invisible strips of 10 m), finish pad 15 x 12 with the dome; `MarkLights`: `PoiPathMarkView` with 4 lights), `PoiEye_Lobby.prefab` (variant + `PoiDomeTestReward`; one in `LobbyScene` at (-75, 0, -10) turned -90 deg, so the path runs west, away from the islands, the dance at (100, 0, -5) and the test challenge at (0, 0, -95); in the air, so a player can fall off) |
