using System;

namespace Features.PlaneModule {
    // Local: the plane skill of this peer's own player as the HUD shows it. Times are by Time.timeAsDouble.
    public sealed class LocalPlaneSkillModel {
        // From the key to the end of the ride.
        public bool IsInUse { get; private set; }
        // The end of the flight in use, of the cooldown otherwise.
        public double Until { get; private set; }
        // How long the whole of it is.
        public float Seconds { get; private set; }
        public bool IsBoostShown { get; private set; }
        // 0 to 1.
        public float BoostShare { get; private set; }

        public event Action OnChanged;
        public event Action OnBoostChanged;

        public void SetUse(double until, float seconds) =>
            Set(true, until, seconds);

        public void SetCooldown(double until, float seconds) =>
            Set(false, until, seconds);

        public void SetBoost(bool isShown, float share) {
            if (IsBoostShown == isShown && BoostShare == share)
                return;

            IsBoostShown = isShown;
            BoostShare = share;
            OnBoostChanged?.Invoke();
        }

        private void Set(bool isInUse, double until, float seconds) {
            IsInUse = isInUse;
            Until = until;
            Seconds = seconds;
            OnChanged?.Invoke();
        }
    }
}
