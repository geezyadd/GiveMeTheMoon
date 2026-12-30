using System;

namespace Features.PerformanceLogModule {
    // Notices a stretch of slow frames against the usual ones. It looks at the middle one of the last frames, so a single
    // hitch is not a slowdown. One that lasts NEW_USUAL_SECONDS is the usual pace from then on.
    public sealed class SlowdownDetector {
        public const float NEW_USUAL_SECONDS = 12f;
        private const int WINDOW = 9;
        private const float STARTS_AT = 1.6f;
        private const float ENDS_AT = 1.3f;
        // Under this a frame is fine whatever the usual one is.
        private const float SLOWEST_FINE_SECONDS = 0.02f;
        private const float USUAL_FOLLOW_SECONDS = 3f;
        private const float WARM_UP_SECONDS = 2f;

        private readonly float[] _last = new float[WINDOW];
        private readonly float[] _sorted = new float[WINDOW];
        private int _count;
        private float _known;

        public bool IsSlow { get; private set; }
        // The usual frame.
        public float UsualSeconds { get; private set; }
        // How long the slowdown has lasted, or the last one did.
        public float Seconds { get; private set; }

        public SlowdownChange Add(float seconds) {
            if (seconds <= 0f)
                return SlowdownChange.None;

            _last[_count++ % WINDOW] = seconds;
            if (_count < WINDOW)
                return SlowdownChange.None;

            Array.Copy(_last, _sorted, WINDOW);
            Array.Sort(_sorted);
            float middle = _sorted[WINDOW / 2];
            return IsSlow ? GoOn(seconds, middle) : Watch(seconds, middle);
        }

        public void Clear() {
            _count = 0;
            _known = 0f;
            UsualSeconds = 0f;
            Seconds = 0f;
            IsSlow = false;
        }

        private SlowdownChange GoOn(float seconds, float middle) {
            Seconds += seconds;
            bool isNewUsual = Seconds >= NEW_USUAL_SECONDS;
            if (middle > UsualSeconds * ENDS_AT && isNewUsual == false)
                return SlowdownChange.None;

            IsSlow = false;
            if (isNewUsual)
                UsualSeconds = middle;
            return SlowdownChange.Ended;
        }

        private SlowdownChange Watch(float seconds, float middle) {
            if (_known >= WARM_UP_SECONDS && middle > SLOWEST_FINE_SECONDS && middle > UsualSeconds * STARTS_AT) {
                IsSlow = true;
                Seconds = 0f;
                return SlowdownChange.Started;
            }

            UsualSeconds = UsualSeconds <= 0f
                ? middle
                : UsualSeconds + (middle - UsualSeconds) * Math.Min(seconds / USUAL_FOLLOW_SECONDS, 1f);
            _known += seconds;
            return SlowdownChange.None;
        }
    }
}
