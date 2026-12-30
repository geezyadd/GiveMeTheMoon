# FpsCounterModule
The FPS counter (frames per second and the milliseconds a frame takes) in the screen's top left corner, since 2026-12-30: in the menu, the lobby and the game, in release builds
too. It is no part of the debug window.

- `FpsCounterView` on the prefab `GameResources/Prefabs/FpsCounter` (its own overlay canvas, over the windows and under the
  loading screen, takes no clicks), which stands in `GlobalScene`. The text is the average of the last `Refresh Seconds`
  (0.5 s) and changes without garbage.
- The assembly `Features.FpsCounterModule` references only TextMeshPro. No binding, no setting to turn it off yet.
