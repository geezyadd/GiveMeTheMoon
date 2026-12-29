using UnityEngine;

namespace Features.PlaneModule.Yellow {
    // How fast the yellow plane flies its way, as it goes over the network: evenly, or from a moment on fast and slow again before
    // a place on its way.
    public struct YellowPlanePace {
        // Metres a second.
        public float Slow;
        public float Fast;
        // To the fast speed and back, metres a second each second. 0: it stays slow.
        public float Acceleration;
        // It begins to speed up so long after its start, seconds.
        public float FastFrom;
        // From this far on its way it is slow again, metres.
        public float SlowAgainAt;

        public static YellowPlanePace Steady(float speed) =>
            new() { Slow = speed };

        public YellowPlanePace SpeedUp(float from, float slowAgainAt, float fast, float acceleration) =>
            new() { Slow = Slow, Fast = fast, Acceleration = acceleration, FastFrom = from, SlowAgainAt = slowAgainAt };

        public float MetersAt(float seconds) {
            if (Acceleration <= 0f || seconds <= FastFrom)
                return Slow * seconds;

            Hurry(out float meters, out float easeMeters, out float easeSeconds, out float peak, out float evenSeconds);
            float at = Slow * FastFrom;
            float left = seconds - FastFrom;
            if (left < easeSeconds)
                return at + (Slow + Acceleration * left * 0.5f) * left;

            left -= easeSeconds;
            if (left < evenSeconds)
                return at + easeMeters + peak * left;

            left -= evenSeconds;
            if (left < easeSeconds)
                return at + meters - easeMeters + (peak - Acceleration * left * 0.5f) * left;

            return at + meters + Slow * (left - easeSeconds);
        }

        // When it is so far on its way: for a place where it flies slowly, before it speeds up or after.
        public float SecondsAt(float meters) {
            if (Acceleration <= 0f || meters <= Slow * FastFrom)
                return meters / Slow;

            Hurry(out float fastMeters, out _, out float easeSeconds, out _, out float evenSeconds);
            return FastFrom + 2f * easeSeconds + evenSeconds + (meters - Slow * FastFrom - fastMeters) / Slow;
        }

        // The fast part: on a short one it does not get to the full speed.
        private void Hurry(out float meters, out float easeMeters, out float easeSeconds, out float peak, out float evenSeconds) {
            meters = Mathf.Max(0f, SlowAgainAt - Slow * FastFrom);
            easeMeters = Mathf.Min((Fast * Fast - Slow * Slow) / (2f * Acceleration), meters * 0.5f);
            peak = Mathf.Sqrt(Slow * Slow + 2f * Acceleration * easeMeters);
            easeSeconds = (peak - Slow) / Acceleration;
            evenSeconds = (meters - 2f * easeMeters) / peak;
        }
    }
}
