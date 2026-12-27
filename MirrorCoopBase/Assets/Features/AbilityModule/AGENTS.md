# AbilityModule — abilities on their own keys

What a player buys that is launched with a key instead of being held: the binding bomb, the black hole and the roped hole
(since 2026-12-25; they were hand weapons in the inventory before). Read the [root AGENTS.md](../../../../AGENTS.md) first.

## Assembly
`Features.AbilityModule` (layer 8; it needs ShopModule for the catalog). `LocalAbilitiesModel` is bound in `DataInstaller`;
there is no installer. What the abilities do once they go off is DiveModule's; the projectiles are WeaponModule's.

## Key places
| What | Where |
|---|---|
| Which hand weapon is an ability | `HandWeaponDefinition.AbilitySlot` (0 or 1, -1 for a tool): binding bomb 0, black hole 1, roped hole 0 (it takes the place of the two). Cooldown = 1 / the weapon's shots per second: 10 / 15 / 20 s |
| What a player owns | `PlayerUpgrades.HandWeaponsBought` (per-player model, so a rejoin has it back), read through `AbilitySlots` (pure, tested); a replaced ability is gone from its slot |
| Keys | `Ability1` and `Ability2` in `InputActions` (Z, X for now; to be reassigned; `Ability3`, C, is the plane, see [PlaneModule](../PlaneModule/AGENTS.md)), `LocalAbilityInput` on `DummyPlayer`; ignored while the controls are blocked, seated or knocked down |
| The launch | `PlayerAbilities` on `DummyPlayer`: from the view's centre line level with the body (`Start Ahead Meters` 0.6), along the view. The owner shows it at once, the server checks (bought, alive, cooldown with 0.3 s of slack, start within 8 m), launches the real projectile and tells the others; a refusal ends the owner's cooldown |
| HUD | `AbilitiesView` in `GameHudWindow.prefab`, bottom left, only in a run; `AbilitySlotView.prefab`: since 2026-12-27 a white icon over a thin line ([HudStyleModule](../HudStyleModule/AGENTS.md); was the shop tree's tile), with the icon and colour of the ability's shop node (`ShopCatalog.NodeOfHandWeapon`); on cooldown the icon is dim, the line fills up and the seconds are counted; an empty slot is hidden and the others move up to the left; the key's name follows the binding (`HintInput.Ability1..3`) |

A new ability: a `HandWeaponDefinition` with an ability slot, whose weapon has a projectile and is in the weapon catalog, a
node in a shop tree.

## Known limits
- The cooldowns are not saved: a rejoin starts with everything ready.
- The old held items (`BindingBombItem`, `BlackHoleItem`, `RopedHoleItem`, `ThrownOrbFeel`) are still in the project; nothing gives them out.
- Checked in Play mode on the host (buying, Z and X, cooldown, the HUD). A client and a build are not checked.

## Tests
`Features.AbilityModule.Editor.Tests`: slots by what is bought, replaced ones, the shop's abilities as data, cooldowns.
