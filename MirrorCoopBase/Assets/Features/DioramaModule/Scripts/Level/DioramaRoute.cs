using System;

namespace Features.DioramaModule.Level {
    // What a black screen hides: what happens once it is dark, how long that lasts, and whether the player looks at the
    // level meanwhile or waits in the dark.
    public sealed class DioramaRoute {
        public readonly bool WatchesLevel;
        public readonly Action Arrive;
        public readonly Func<bool> IsWaitOver;

        private DioramaRoute(bool watchesLevel, Action arrive, Func<bool> isWaitOver) {
            WatchesLevel = watchesLevel;
            Arrive = arrive;
            IsWaitOver = isWaitOver;
        }

        // The player's eyes close at the television, open in the level's view, and the same way back.
        public static DioramaRoute Look(Action arrive, Func<bool> isWaitOver) =>
            new(true, arrive, isWaitOver);

        // The player's own eyes close here and open where the body stands by then.
        public static DioramaRoute Move(Action arrive, Func<bool> isWaitOver) =>
            new(false, arrive, isWaitOver);
    }
}
