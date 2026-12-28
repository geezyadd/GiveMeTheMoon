namespace Features.PlaneModule.Yellow.Note {
    // Tells the moment the yellow plane is past the platform: it was near and now flies away.
    public sealed class YellowPlanePassWatch {
        private readonly float _near;
        private float _nearest = float.PositiveInfinity;

        public YellowPlanePassWatch(float near) =>
            _near = near;

        public bool HasJustPassed(float distance) {
            if (distance < _nearest) {
                _nearest = distance;
                return false;
            }

            return _nearest <= _near;
        }

        // The plane is gone: the next flight is watched anew.
        public void Reset() =>
            _nearest = float.PositiveInfinity;
    }
}
