namespace Features.PoiFakeCardsModule.Core {
    // How far the telescope island's dome covers it at a moment of the server time: it closes or opens over its time
    // from the last change, the same on every peer, so a late joiner sees it as it is.
    public readonly struct PoiFakeCardsDomeCover {
        private readonly bool _isClosed;
        private readonly double _changedAt;
        private readonly float _seconds;

        public PoiFakeCardsDomeCover(bool isClosed, double changedAt, float seconds) {
            _isClosed = isClosed;
            _changedAt = changedAt;
            _seconds = seconds;
        }

        // 0 open, 1 closed.
        public float Fraction(double now) {
            float progress = Progress(now);
            return _isClosed ? progress : 1f - progress;
        }

        public bool IsFullyClosed(double now) =>
            _isClosed && Progress(now) >= 1f;

        private float Progress(double now) {
            if (_seconds <= 0f)
                return 1f;

            double progress = (now - _changedAt) / _seconds;
            return progress <= 0d ? 0f : progress >= 1d ? 1f : (float)progress;
        }
    }
}
