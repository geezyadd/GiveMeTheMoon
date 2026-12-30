# ShopModule — shop, money and buy-back

The station shop kiosk, the crew wallet and buying back a dead crewmate. Read the [root AGENTS.md](../../../../AGENTS.md) first (game, rules, module map). Change this module's description here, not in the root file.

## Assembly
`Features.ShopModule` (layer 6; references: PlayerLife, Ship, ShipDamage for the repair tools, Camera, GameFlow, Mvp, NetworkModel, PlayerProfileModule.Data, FlightFieldModule.Contracts for the balloon rewards).

## Loop status
**Since 2026-12-13 (space-dive prototype) `ShopCatalog_Default` sells no ship modules:** its module list is empty and only
the Tools (since 2026-12-15: the drill and, since 2026-12-19 in the rock hammer's place, the impact drill, then the laser, named in the tab's own hand weapon list), Backpacks
(since 2026-12-15: the backpack's levels from [BackpackModule](../BackpackModule/AGENTS.md), bought in turn, put on the
buyer by `ShopPurchaseSystem`), Weapons (the other hand weapons) and Crew tabs are left; the Engines, Radars, Helms, Tools and Sell
tabs are off the list and the repair tools are not sold (their assets stay). The ship run's shop comes back from git. TurretModule's tier test reads the module
catalog instead. What follows describes the ship run's shop.
- **Upgrades list (since 2026-12-19; a tab with upgrades lists what no tree sells; the shipped Upgrades tab is a tree since 2026-12-20):** `ShopCatalog._upgrades` is the [UpgradeModule](../UpgradeModule/AGENTS.md) catalog; its upgrades
  are the last entries, one row each, showing "Level 1 of 4", what it gives now and next, and the next level's price
  (`ShopUpgradeDisplays`; the row is bound anew when the player's levels change). Buying spends the crew's money and raises the
  buyer's level at once, nothing is thrown out; at the top level the row has no price and cannot be bought.
- **One buyer at a time (since 2026-12-21):** the money is shared, so the crew has to agree who buys. `ShopKioskInteractable`
  keeps the player who has the shop open there (a synced net id, so a late joiner sees it too); nobody else can open it, and
  under their crosshair it says "Someone is shopping" with no button and no outline (`ShopKioskHintProvider`, `HintType.ShopBusy`).
  It is free again when the buyer closes the window, dies, leaves the game or is farther than the purchase distance (7 m),
  so a shove frees it too. The server checks that every frame: a lost close message cannot lock the shop for good.
  Checked on the host with a simulated second player, **not with two real players**.
- **Crystals are the income (since 2026-12-19):** one press of E on the `CrystalReceiver` by the shop (since 2026-12-30; held on 2026-12-29, before that coming near) sells all the crystals the player carries
  into the crew wallet, crystal by crystal (`CrystalTrader` on the dive's `ShopKiosk` -> `CrystalSaleSystem`; the look and the
  numbers are in [DiveModule](../DiveModule/AGENTS.md), "Selling the crystals").
  The run starts with 0 (was 460) and the drill is free. The Weapons and Crew tabs and the sound test drill are off the
  catalog (their assets stay): only Tools (the drill 0 and its upgrades) and Upgrades are sold, so a dead crewmate cannot be bought back for now.
- **Coming back into a running dive (2026-12-28):** `RejoinToolSystem` (server) gives a player who joins a running dive the tools
  of their own record once they are alive (`ShopToolReturn`, also used by RunSaveModule): the drill goes with a player who leaves.
- **A bought tool is in the buyer's inventory at once (since 2026-12-20, was thrown by the trader at their head):**
  (An ability, `HandWeaponDefinition.IsAbility`, is not handed out: it is bought once and fills its HUD slot, [AbilityModule](../AbilityModule/AGENTS.md).)
  `ShopToolHandout` (server) spawns it and gives it to the buyer's hand or a free slot (a full inventory: it lies at their
  feet). A player has one of each tool: taking it again dissolves the one they took before wherever it is (`DissolvingItem`,
  HandWeaponModule), unless another player carries that one. A paid tool is not sold to a player who carries it
  (since 2026-12-22, `ShopToolRule`: the node says "Bought", the server refuses); lost or handed over, it can be bought
  again. A tool can take the place of others (`HandWeaponDefinition.Replaces`, since 2026-12-23: the roped hole for the binding
  bomb and the black hole): buying it dissolves the buyer's old ones, and they are not sold to that player again
  (`ShopToolRule.IsReplaced`, refused with `why=Replaced`; the nodes stay bought). So the free drill can always be taken anew, and the upgrades
  are the player's, not the item's. Other bought items still appear at the kiosk's delivery point.
- **The van has solid boxes down to the floor (since 2026-12-20):** under its body, its cab and its tail, on `GemDealer` in
  `DiveScene`; a dropped drill used to roll under it, where nobody could reach it.
- **The shop is four trees (four since 2026-12-23, were two; until 2026-12-20 lists):** Tools (the drill, and the binding
  bomb and the black hole as two branches, each splitting into radius and damage; both lead to the roped hole, tier 5), Upgrades (only the player's own: rope,
  air, pocket, backpack), Automation (`ShopTree_Automation`, the crew's drones, the collectors first (level 12), the drill drones from level 14: from each kind one branch for how good they
  are, one for how many) Communication (`ShopTree_Communication`, the crew's radio tower)
  and Plane (`ShopTree_Plane`: the junk plane with blueprint 1, the emerald one with blueprint 2, the space ship with blueprint 3, their flight time, boost and rockets by the crew's level). A tab whose nodes all wait for a
  higher level is not shown until the first of them opens (`ShopTreeDefinition.HasStock`: Automation comes with level 12). A tab with a
  `ShopTreeDefinition` shows nodes instead of rows. `ShopTree_Tools` (Tools tab): the free drill is the root, drill power
  x2 / x4 / x8 its trunk, the drill laser (40) opens after x2, the impact landing (80) after x4, the crusher (150) after x8: upgrades of the one drill since 2026-12-20, were tools of their own. The laser's branch goes on with three ricochet levels and ends, together with drill power x8, in the laser burst (1000, tier 5, since 2026-12-24). `ShopTree_Upgrades`
  (Upgrades tab): the rope, the air, the pocket; the rope and the air are open from the start, the pocket opens after the first tank. A node sells a hand weapon or one level of an upgrade and has an icon, its branch's colour, a cell
  (column, row; negative is fine) and the nodes bought before it. A new node, branch or tree is data only: `ShopTreeView`
  stands the tiles, draws the lines, centres the tree and shrinks it when it has outgrown its area.
  - **Look:** `ShopTreeNodeView` is a small tile: bought is filled, open has a bright rim and glows while the crew can pay,
    locked is grey; dots are the upgrade's level; it grows under the pointer and jumps when bought. Name, values, description
    and price are only in `ShopTreeDetails` on the right; its texts shrink to fit. White icons and tile pieces are in `GameResources/Tree`.
  - The tab buttons stand in a row over the content (since 2026-12-20, was a column on the left).
  - `ShopTreeService` tells a node's state (locked, open, bought) on every peer, and the server refuses a locked entry
    (`ShopPurchaseSystem`). What a tree sells is in no other tab. A bought hand weapon can be bought again; which ones were
    bought is `HandWeaponsBought` in the buyer's `PlayerUpgrades` model, a bit each (`ShopHandWeaponsBought`), 0 at a run's start.
  - **Every player climbs a tree of their own (since 2026-12-20): levels and tools are the buyer's, the money is shared.**
  - **Stock by the crew's level (since 2026-12-22, by experience since 2026-12-25).** A node's `Tier` (0 = from the start) hides it, and the lines to it, until
    the crew's `DiveProgress.OpenTier` (DiveModule) reaches it: `IShopStock` (`ShopStock`) reads the tier, `ShopTreeService`
    gives such a node the state `Hidden` and the server refuses it like a locked one. A node of a tier above the start one
    blinks (`ShopTreeNodeView` `New Beat`) until the pointer has been on it (`ShopNewStockModel`, local). Tiers now
    (five shop levels since 2026-12-30, were 15; four new toys a level at most, guarded by `ShopStockLevelTests`; the trees' assets are the truth,
    tiers named elsewhere are older): 1 the drill, drill power 1 and 2, rope, air, pocket and radio 1; 2 rope, air, pocket and radio 2, laser, jetpack 1,
    Spider bomb, drill power 3; 3 rope, air, pocket and radio 3, jetpack 2, laser length, ricochet 1, the bomb's reach and cooldown 1, drill power 4, collector drone 1 and cargo 1,
    Junk plane, plane time and boost 1; 4 rope, air, pocket and radio 4, jetpack 3, ricochet 2, black hole and its size, the bomb's reach and cooldown 2, collector drone 2 and cargo 2,
    drill drone 1 and its power 1, Emerald plane, rockets and rocket power 1; 5 roped hole, laser burst, the hole's damage, the other drones, Space ship, the other plane upgrades.
    The Spider bomb's blow is no longer upgraded (its asset keeps only the first level): it breaks a T1, its second branch is the cooldown (`HandWeaponDefinition` `Cooldown Upgrade`).
    A node's `Hidden Until` nodes must be bought before it is shown at all: the Tools tab shows only the free drill until it is taken.
    The impact landing and the crusher left
    the tools tree on 2026-12-22. Outside a dive (no progress model) every node is open.
  - The view ignores clicks for `Click Pause Seconds` after one, so a double click does not buy two levels. The open tab's
    tree is in `ShopTreeModel`.
  - Checked on the host. **Not checked with two players or a gamepad.** Tests: `ShopTreeServiceTests` (on the shipped trees:
    what opens what, an icon and a cell of its own for every node, every upgrade level has a node).
- the only income is the target balloons of the flight field (see "Target balloons" in [FlightFieldModule](../FlightFieldModule/AGENTS.md): 20 / 50 / 150 per
  balloon, 6-10 balloons per flight on loop 0, about 300 if all pop, a decent flight earns 150-250); the rest is the
  starting balance (`WalletConfiguration`, 460 since 2026-12-06: two propellers, the cheapest helm and the beeper radar; 300 since 2026-10-26, was 1 000 000; `CrewWallet` reads it at the
  run's start); there are no free station drops in a normal run, so engines and guns are bought;
- debug money: the debug window's Shop → "+1000" (`ShopDebugMoneySystem`, editor / development builds, any player)
  raises `ShopDebugMoneyRequestEventClass`; `CrewWallet.CmdDebugGrantMoney` makes the server add
  `WalletConfiguration.DebugGrantAmount` (1 000) through `ServerEarn`;
  - **Stock by blueprints (since 2026-12-27).** A node's `Blueprint` (0 = needs none) hides it the same way until the crew has
    found that many (`DiveProgress.Blueprints`, `IShopStock.Blueprints`, `ShopTreeNode.IsInStock`). The whole Plane tab waits
    for the first one and for level 3 (the Emerald plane for level 4, the Space ship for level 5); it is announced like a new level and blinks.
    What waits for both a level and a blueprint is announced once it has both (`IDiveStockNews.NamesOpened(before, now)`). In the debug window: Upgrades → "Give a blueprint" (host);
    "Open all shop items" opens these nodes too;
- the whole stock for tests (since 2026-12-22): the debug window's Upgrades → "Open all shop items"
  (`ShopDebugOpenAllSystem`, editor / development builds, any player) raises `ShopDebugOpenAllRequestEventClass`; `CrewWallet.CmdDebugOpenAll` opens every tier for the crew until the
  run ends (`DiveProgress.ServerOpenAllTiers`); the nodes are still bought one after another, for money;
- the debug window's Sectors → "Go to sector ..." (`ShopDebugSectorSystem`, host): all goods of the sectors before it for everybody, see DiveModule "Sectors";
  which tier a plane belongs to is `ShopTreeTierRule`, the balance's inspector uses it too;
- the shop window (`ShopWindow.prefab`) splits the catalog into tabs on its left: `ShopCatalog._tabs`, one
  `ShopTabDefinition` asset each (`GameResources/Configurations/ShopTabs/`: Weapons = turrets + hand weapons, Engines,
  Tools = repair tools, Radars = radar modules, the beeper to the tactical radar (since 2026-12-06; the asset was ShopTab_Navigation), Helms = control modules, Crew = buying back a crewmate, Sell = the ship's installed modules). A tab takes module slot types
  (`_moduleSlotTypes`), the repair tools, the hand weapons it names (`_handWeapons`, before a tab that takes all), all
  hand weapons, the backpack's levels (`_includesBackpacks`), the upgrades (`_includesUpgrades`) and / or the crew section; a new category is a new asset
  added to the catalog's list. `ShopCatalogTabsValidator` logs an error at startup for an entry no tab takes (an upgrade with only its first level is not sold, so it may have none). The
  presenter passes each item's tab (`ShopItemDisplay.TabIndex`) and price (`PriceValue`: `ShopView.SetItems` stands the
  rows from the cheapest up, so a tab reads as a tier progression; the entry index stays for the purchase) and opens the first tab; `ShopView.ShowTab` shows only
  that tab's rows, or the crew section instead of the list on a crew tab (with a note when nobody is dead).
  The rows are in a scroll view (`ShopPanel/Scroll`:
  `Viewport` with `RectMask2D`, `Content` with a vertical layout and a `ContentSizeFitter`, an auto-hiding vertical
  `Scrollbar`; mouse wheel sensitivity 20 = about one row per notch with the Input System UI module), so a longer
  tab scrolls instead of spilling out of the panel; the 1560 x 880 panel fits the 1920 x 1080 windows canvas
  (`WindowsRootService`, every 16:9 screen, 1280 x 720 included);

## Key places
| What | Where |
|---|---|
| Shop and money | `Assets/Features/ShopModule/` (`CrewWallet`, `ShopCatalog`, `WalletConfiguration`); income: `CrewWallet.ServerEarn` (the server reaches the wallet through `ICrewWalletBindingModel`), paid by `FieldTargetRewardSystem` for every popped target balloon and by `ContractRewardSystem` for every delivered contract (it listens to ContractModule.Data's `ContractRewardModel`; the asmdef references `Features.ContractModule.Data`); the balance is shown only in the shop window (the HUD's was removed on 2026-12-05); the kiosk `ShopKioskInteractable` is part of the `StationPad` prefab, `ShopAccessService` / `ShopAccessRule` decide open, keep-open and purchase (Build, alive, distance from `ShopKioskConfiguration`), the server keeps the opened kiosk per player in `ShopVisitModel`; the debug window's Shop → "Open the shop here" opens it anywhere, only in editor / development builds |
| Flight kiosk | `ShopKioskInteractable._worksInFlight` (default off; since 2026-12-04): such a kiosk works in any phase. `ShopAccessRule.Evaluate(isBuildPhase, worksInFlight, isAlive, distance, maxDistance)` skips the station-only check for it; alive and distance still apply. The flag travels with the kiosk: `ShopCustomer.CanOpenShopAt(kiosk)`, the server's `ShopKioskVisit.WorksInFlight` (purchase, buy-back), the local `ShopModel.KioskWorksInFlight` (`ShopKioskRangeSystem` keeps the window open). Station kiosks (StationPad) keep it off and behave as before; the trader's island kiosk ([TraderModule](../TraderModule/AGENTS.md)) has it on |
| Hand weapons | `ShopCatalog.HandWeapons` (the four of the lobby: pistol 150, knockdown gun 250, grenade launcher 300, rocket launcher 400; `HandWeaponDefinition`, [HandWeaponModule](../HandWeaponModule/AGENTS.md)): listed after the tools (entry index = modules, then tools, then hand weapons), stats line "Damage, one shot every N s, range"; bought like a tool, the item lands on the delivery pad |
| Buying a ship module | since 2026-12-07 a bought module is not handed out as an item: `ShopPurchaseSystem` puts it straight into the run's ship (`IShipRunBindingModel`), in any phase. The sockets that take it (`ShipSocket.CanReplaceWith`: slot type and unlock loop) go to `ShopModuleSlotRule`: an empty socket first, else the one with the cheapest other module (so a new engine replaces the weaker of the two); a module already in every such socket is refused before any money is taken. `ShipSocket.ServerReplaceInstall` drops the old module for good (no refund; whoever sits at it stands up), then installs the new one. Tools and hand weapons still land on the delivery pad |
| Selling a module | since 2026-12-06: the shop's "Sell" tab (`ShopTab_Sell`, `ShopTabDefinition._showsSale`, `ShopTabSection.Sale`) lists every removable module installed on the ship (`ShopSaleOfferSystem` reads the local ship's sockets from `IShipClientBindingModel` into `ShopSaleOfferModel` while the window is open; `ShopView.SetSaleOffers` rebuilds the rows from the item row template with a "Sell" button, `_saleEmptyNote` when there is none). A row warns when someone sits at the module. The button raises `ShopSaleRequestEventClass(socketId)` → `CrewWallet.CmdSell(socketId)` → `ShopSaleSystem.ServerSell` (kiosk check like a purchase, the socket on the run's ship from `IShipRunBindingModel`, `CanUninstall`, then `ShipSocket.ServerClearInstall`, which stands the seated player up first, then `ServerEarn`). Price by `ShopSaleRule`: full price when this module id was bought at this station (`CrewWallet` keeps a synced `_boughtHere` list per station index, `ServerRecordPurchase` from `ShopPurchaseSystem`, cleared at the next station; one entry is used up per sale), half price (rounded down) otherwise |
| Buying back a dead crewmate | the shop window's "Crew" section (`CrewReviveView` / `CrewRevivePresenter`, list `DeadCrewModel`, kept by `DeadCrewSystem` from the synced `PlayerLifeRegistry`) → `CrewWallet.CmdRevive` → `ReviveShopSystem` (kiosk check like a purchase, `ReviveRule`, then `ServerTrySpend`, then `IPlayerLifeReviver.ServerRevive(PlayerKey)`); price in `ReviveConfiguration`; the revived body is teleported to the ship's next `ShipDeckSpawnPoint` in turn (`IShipDeckSpawnPoints`); `ReviveConfigurationValidator` fails startup on a price <= 0 |

The shop wallet is the `Wallet` model (`long Balance`). The start value comes from `WalletConfiguration`, a purchase lowers the balance, HUD and shop read `IReadOnlyWalletModel`.

## Tests
- `Features.ShopModule.Editor.Tests` (incl. `ShopAccessRuleTests`: a flight kiosk is allowed in cruise and in Build, dead and too far still refused; a station kiosk in cruise is refused; `FieldTargetRewardSystemTests`: a pop pays its reward once; `ShopSaleRuleTests`: full price bought here, half (rounded down) elsewhere, nothing for a free module; `ShopWindowScrollTests`: the shipped window with 12 items stacks its rows without overlap, the wheel over a row and the scrollbar scroll the list to the last item, the panel fits the windows canvas, another tab lists only its own items, a crew tab hides the list)

## The balance's summary (2026-12-29, `Scripts/Editor`, assembly `Features.ShopModule.Editor`)
`DiveSectorsConfigurationEditor` is the inspector of DiveModule's `DiveSectorsConfiguration` (here, because it needs the prices): `SectorBudgetCounter`
holds each sector's rocks against the goods its steps open.
`SectorBudgetTests` keeps the balance: every sector 10-50 % to spare for one player, every step within reach, every level better than the one before.
