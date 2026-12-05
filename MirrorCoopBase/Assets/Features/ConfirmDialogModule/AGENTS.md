# ConfirmDialogModule — the "Are you sure?" popup

Read the [root AGENTS.md](../../../../AGENTS.md) first (game, rules, module map). Change this module's description
here, not in the root file.

## Status (2026-12-05)
One popup for any action that needs a yes: a message, No and Yes buttons (No is focused first), Esc answers No.
Used by the main menu's Exit ("Quit the game?", `MenuExitPresenter`) and the pause menu's Leave ("Leave the session?",
`LeaveSessionPresenter`).

## Usage
```csharp
_confirmDialogService.Show(new ConfirmDialogRequest("Leave the session?", onYes: Leave, onNo: null,
    yesLabel: "Yes", noLabel: "No"));
```
- The window closes first, then the answer's callback runs.
- `Show` while a request is open answers the old one with No.
- The caller owns the cursor (the popup opens over a window that already freed it).

## Assembly
- `Features.ConfirmDialogModule` (layer 3; references: Zenject, MvpModule, SettingsModule for the focus helpers,
  InputModule, UnityEngine.UI, Unity.TextMeshPro): `ConfirmDialogRequest`, `IConfirmDialogService` /
  `ConfirmDialogService`, `ConfirmDialogWindow` (prefab `GameResources/Prefabs/ConfirmDialogWindow`, Windows group,
  registered in `WindowsModuleInstaller`), `ConfirmDialogView` / `ConfirmDialogPresenter`, `ConfirmDialogEscapeSystem`,
  `ConfirmDialogModuleInstaller` (called from `GlobalSceneInstaller`).

## Tests
- LoopSmoke's leave to the menu and the two-player test's leave through the HUD answer Yes through the service.
