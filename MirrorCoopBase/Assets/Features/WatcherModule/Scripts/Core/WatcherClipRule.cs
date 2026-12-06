namespace Features.WatcherModule.Core {
    // The clip a watcher loops in: die, stunned, the battle idle while it gnaws (its bites play over it), else by its
    // speed: idle, walk, run. A clip is kept a little below its threshold, so a speed on the edge does not flicker.
    public sealed class WatcherClipRule : IWatcherClipRule {
        private const float KEEP_SHARE = 0.8f;

        public WatcherClip PickLoop(WatcherActivity activity, float speed, WatcherClip current, float walkSpeed, float runSpeed) =>
            activity switch {
                WatcherActivity.Dead => WatcherClip.Die,
                WatcherActivity.Stunned => WatcherClip.Stun,
                WatcherActivity.Gnaw => WatcherClip.BattleIdle,
                _ => PickBySpeed(speed, current, walkSpeed, runSpeed)
            };

        private static WatcherClip PickBySpeed(float speed, WatcherClip current, float walkSpeed, float runSpeed) {
            if (speed >= Threshold(runSpeed, current == WatcherClip.Run))
                return WatcherClip.Run;

            return speed >= Threshold(walkSpeed, current == WatcherClip.Walk || current == WatcherClip.Run)
                ? WatcherClip.Walk
                : WatcherClip.Idle;
        }

        private static float Threshold(float speed, bool isKept) =>
            isKept ? speed * KEEP_SHARE : speed;
    }
}
