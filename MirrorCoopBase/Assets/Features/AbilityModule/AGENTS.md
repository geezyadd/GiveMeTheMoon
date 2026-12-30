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
| Aiming (since 2026-12-27, was: a press launched at once) | `LocalAbilityInput`: the key held aims, let go throws; a short press throws at once. The right mouse button calls it off (the rope does not take that press: GrappleModule's `GrappleButtonClaim`), and so does whatever takes the controls away. `AbilityAimer`: the first thing under the crosshair within the projectile's range or, with nothing there, the range. Hints "Let go to throw" and "Cancel" |
| The aim's look | `AbilityAimPreview.prefab` (`Prefabs/`), made on the owner's peer when first aimed (it goes with the scene): a line, a mark (`AbilityAimMark.shader`) and what the ability will take lit up: breakable rocks in its reach and every rock or prop its pulling wave touches (`AbilityAimRocks` finds them by the abilities' own rules, `DiveBindingRule.IsInReach`, `DiveBlackHoleRule.IsCaught` with `Reach Takes Edges`, and the radius of the projectile's explosion; `AbilityAimGlow` draws them once more with `AbilityAimRock.shader`). Nothing else is lit and there is no circle (2026-12-27: with the whole reach lit, the ground and the player looked taken too). The reach is the weapon's `Reach Upgrade` at the player's level, or its `Reach Meters` |
| The launch | `PlayerAbilities` on `DummyPlayer`: thrown from the body (`Throw Height` 0.5) and goes off at the shown place (`ProjectileFlight`, WeaponModule). The owner starts the cooldown at once, the server checks (bought, alive, cooldown with 0.3 s of slack, start within 8 m), launches the real projectile and tells the others; a refusal ends the owner's cooldown |
| HUD | `AbilitiesView` in `GameHudWindow.prefab`, bottom left, only in a run; `AbilitySlotView.prefab`: since 2026-12-27 a white icon over a thin line ([HudStyleModule](../HudStyleModule/AGENTS.md); was the shop tree's tile), with the icon and colour of the ability's shop node (`ShopCatalog.NodeOfHandWeapon`); on cooldown the icon is dim, the line fills up and the seconds are counted; a tile ready and unused for 20 s jumps every 5 s until it is used (`Forgotten Seconds` / `Remind Seconds`, since 2026-12-29, the plane's too: players forgot what they bought); an empty slot is hidden and the others move up to the left; the key's name follows the binding (`HintInput.Ability1..3`) |

A new ability: a `HandWeaponDefinition` with an ability slot, whose weapon has a projectile and is in the weapon catalog, a
node in a shop tree.

## Known limits
- The aim does not show whom the pull drags: players and items come from 14 m (binding bomb) or 18 m (the holes), whatever the upgrades.
- Not lit though taken: loose items and crystals, and what drifts into an open hole after it was thrown.
- The dive tutorial says nothing about abilities.
- The cooldowns are not saved: a rejoin starts with everything ready.
- The old held items (`BindingBombItem`, `BlackHoleItem`, `RopedHoleItem`, `ThrownOrbFeel`) are still in the project; nothing gives them out.
- Checked in Play mode on the host (buying, Z and X, aiming, a throw to the shown place, calling it off, cooldown, the HUD). A client and a build are not checked.

## Tests
`Features.AbilityModule.Editor.Tests`: slots by what is bought, replaced ones, the shop's abilities as data, cooldowns.
