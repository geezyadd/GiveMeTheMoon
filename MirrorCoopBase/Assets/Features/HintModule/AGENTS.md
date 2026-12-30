# HintModule — hints of what is under the crosshair

Read the [root AGENTS.md](../../../../AGENTS.md) first (game, rules, module map). Change this module's description
here, not in the root file.

A hint is two or three words and a key badge ("Grab [E]") at the very bottom of the right
corner (since 2026-12-27, was above the DEBUG button), lines stacked upwards: no panel, no title, no
description (since 2026-12-19; it replaced TooltipModule's 680 × 180 panel). An item's name, description and stats are
in the shop only.

## Give an object a hint
1. Put `InteractionHint` on it (next to its `Grabbable` / interactable). A plain object works too: it needs a collider
   on the `Interactable` layer, the hint on the collider's object or above it.
2. Pick the hints from the `HintType` lists, one line on the screen each: `Hints` while the object can be used,
   `Unusable Hints` while it cannot (what is missing; empty = nothing is shown). `Source` only when the object has
   several interactables, each with hints of its own.
3. An item (`Grabbable`): `Held Hints` are shown while it is in the local player's hand ("Shoot [LMB]"), below the
   hints of what is under the crosshair; a hint of both is one line. Hidden while the hand cannot be used: a window, a
   seat, knocked down. Every item that can be dropped has `DropOrThrow` (the drill cannot); a weapon also has its own action. Stowed items show nothing.

A new hint: the next free number in `HintType` (prefabs store the numbers, never change one) and a line in
`GameResources/Configurations/HintCatalog_Default`: the text (at most 24 characters, checked by a test) and the button
(`HintInput`; the key's name is read from the input bindings, `None` = no badge;
`Press` puts CLICK or HOLD before it when the two do different things).

**In the corner or by the object (since 2026-12-29):** `Spot` in the catalog, `Corner` for all but one. A `ByObject` hint is shown at the `Place` of the object's `InteractionHint`, 1.4 times larger,
kept inside the screen; with no `Place` it is in the corner. Only "Needs a cartridge" (over the television) is one: players did not notice it in the corner.

**Controls changed? Change the texts here and the dive tutorial in the same change, or tell the user they are stale**
(rule in the root file).

## Key places
| What | Where |
|---|---|
| Contracts | `Contracts/`: `HintType`, `InteractionHint`, `IHintStateProvider` |
| Lines | `HintLineService`: a state provider's hints if one knows the object, else the object's own; texts from `HintCatalog`, keys from `HintKeyLabelService` |
| Look | `InteractionHint` in LobbyModule's `GameHudWindow.prefab` (`InteractionHintView`, rows copied from `RowTemplate`, those by an object under `Placed`, text material `GameResources/HintText`); `InteractionHintPresenter` hides it while a window has the cursor |
| The item in the hand | `HeldItemModel` (GrabModule), set by `LocalPlayerInteraction` every frame |
| A tutorial's line | `GuideHintModel` (Contracts): hints shown first whatever the crosshair is on (DiveTutorialModule) |
| What the player can do in flight | `FlightHintModel` (Contracts), shown after the tutorial's line: the move keys' weak push and the backpack's burst (BackpackFlightModule); in the plane its own keys instead (`SetVehicleHints`, PlaneModule); while an ability is aimed, how to throw it and call it off, before both (`SetAimingHints`, AbilityModule) |
| Live hints | an `IHintStateProvider` in the module that owns the state: `ShipThrottleHintProvider` (how to take off or why not), `ShipModuleRepairHintProvider` (a broken module asks for the wrench), `CrewInviteHintProvider`, `ShopKioskHintProvider` (another player is shopping) |

## Assemblies
- `Features.HintModule.Contracts` (layer 1, no references): any module may use it.
- `Features.HintModule` (layer 4; references: Contracts, GrabModule, CameraModule, MvpModule, Input, TextMeshPro).

## Tests
- `Features.HintModule.Editor.Tests`: several hints, unusable hints, providers, the source, a plain object, held hints; every
  `HintType` has one short text; key names.
