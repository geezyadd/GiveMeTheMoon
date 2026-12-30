# BackpackModule — the player's backpack

The player's backpack and its levels: a better backpack pulls the grapple rope harder. Read the
[root AGENTS.md](../../../../AGENTS.md) first (game, rules, module map). Change this module's description here, not in
the root file.

**Not sold since 2026-12-19:** `ShopCatalog_Default` has no backpack catalog; the crew's rope upgrade ([UpgradeModule](../UpgradeModule/AGENTS.md)) takes its place.
The module and its assets stay.

## Assembly
`Features.BackpackModule` (layer 4; references Mirror, Zenject, NetworkModelModule). Tests:
`Features.BackpackModule.Editor.Tests`.

## How it works (since 2026-12-15, space-dive prototype)
- `BackpackCatalog` (Addressables `BackpackCatalog_Default`, bound in `ConfigurationInstaller`): the levels in order,
  each a `BackpackTier` (name, description, price, `PullMultiplier`, icon). The first is the one every player starts
  with and is not sold; the shop sells every next one.

  | Level | Price | Rope pull |
  |---|---|---|
  | Basic backpack | starts with it | x1 |
  | Reinforced backpack | 150 | x1.5 |
  | Heavy backpack | 400 | x2.2 |
  | Industrial backpack | 900 | x3 |

- The level is the player's own: the per-player synced `PlayerBackpack` model (field `Tier`, generated from
  `NetworkModelModule/GameResources/Definitions/PlayerBackpack.asset`, installed in `DataInstaller`), keyed by the
  stable player key, so a rejoin gets it back. `PlayerBackpack` (on `DummyPlayer`) is its bridge; it gives
  `PullMultiplier` and `ServerTryUpgradeTo(tier)`.
- `BackpackUpgradeRule`: levels are bought in turn, only the one right after the current one.
- Bought in the shop's "Backpacks" tab (ShopModule: `ShopCatalog._backpacks`, entries after the hand weapons,
  `ShopPurchaseSystem` puts the level on the buyer, the money comes from the crew wallet). The shop window lets only
  the local player's next level be bought.
- GrappleModule's `GrapplePull` multiplies the rope's tension by the puller's `PullMultiplier`.

## Tests
- `BackpackUpgradeRuleTests`: the next level is allowed; a skipped, the same, a lower or a level past the last is
  refused.
