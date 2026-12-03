namespace Features.PoiChallengeModule {
    // How far a dome is open at a moment of the server time, from when it began to open and how long it takes.
    public readonly struct PoiDomeOpening {
        private const double CLOSED = -1d;

        private readonly double _openedAt;
        private readonly float _seconds;

        public PoiDomeOpening(double openedAt, float seconds) {
            _openedAt = openedAt;
            _seconds = seconds;
        }

        public static double ClosedTime =>
            CLOSED;

        public bool HasBegun =>
            _openedAt >= 0d;

        // 0 closed, 1 fully open.
        public float Fraction(double now) {
            if (HasBegun == false)
                return 0f;

            if (_seconds <= 0f)
                return 1f;

            double fraction = (now - _openedAt) / _seconds;
            return fraction <= 0d ? 0f : fraction >= 1d ? 1f : (float)fraction;
        }

        public bool IsFullyOpen(double now) =>
            HasBegun && now >= _openedAt + _seconds;
    }
}
