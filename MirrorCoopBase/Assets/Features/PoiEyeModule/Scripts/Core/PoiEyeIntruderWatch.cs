using System.Collections.Generic;

namespace Features.PoiEyeModule.Core {
    // Players on the bridge or the finish without the mark, in any signal: the eye aims at one of them at a time, in
    // the order they came, for the aim time and then shoots. Leaving the bridge and the finish (or dying, leaving the
    // game) during the aim means no shot. A knocked down player is not aimed at until they are up again, and an aim
    // at a player who goes down stops, so the eye does not finish off one player without a break. A player whose shot
    // is still flying waits at the back of the line.
    public sealed class PoiEyeIntruderWatch {
        private readonly List<string> _line = new();
        private readonly HashSet<string> _inFlight = new();

        public string AimTargetId { get; private set; } = string.Empty;
        public double AimStartedAt { get; private set; }

        public bool IsAiming =>
            AimTargetId.Length > 0;

        // True when the aim is over on this step and the eye shoots at the player in shotId.
        public bool Tick(double now, float aimSeconds, IReadOnlyList<PoiEyeWalker> walkers, out string shotId) {
            shotId = string.Empty;
            UpdateLine(walkers);
            if (IsAiming && _line.Contains(AimTargetId) == false)
                StopAiming();

            if (IsAiming == false)
                TryStartAiming(now);

            if (IsAiming == false || now - AimStartedAt < aimSeconds)
                return false;

            shotId = AimTargetId;
            _inFlight.Add(shotId);
            _line.Remove(shotId);
            StopAiming();
            return true;
        }

        public void OnShotLanded(string targetId) =>
            _inFlight.Remove(targetId);

        public void Clear() {
            _line.Clear();
            _inFlight.Clear();
            StopAiming();
        }

        private void UpdateLine(IReadOnlyList<PoiEyeWalker> walkers) {
            for (int i = _line.Count - 1; i >= 0; i--) {
                if (IsAimable(walkers, _line[i]) == false)
                    _line.RemoveAt(i);
            }

            for (int i = 0; i < walkers.Count; i++) {
                PoiEyeWalker walker = walkers[i];
                if (IsAimable(walker) && _line.Contains(walker.Id) == false)
                    _line.Add(walker.Id);
            }
        }

        private void TryStartAiming(double now) {
            if (_line.Count == 0)
                return;

            AimTargetId = _line[0];
            AimStartedAt = now;
        }

        private void StopAiming() =>
            AimTargetId = string.Empty;

        private bool IsAimable(IReadOnlyList<PoiEyeWalker> walkers, string id) {
            for (int i = 0; i < walkers.Count; i++) {
                if (walkers[i].Id == id)
                    return IsAimable(walkers[i]);
            }

            return false;
        }

        private bool IsAimable(PoiEyeWalker walker) =>
            walker.IsAlive && walker.HasMark == false && walker.IsOnBridge && walker.IsKnockedDown == false && _inFlight.Contains(walker.Id) == false;
    }
}
