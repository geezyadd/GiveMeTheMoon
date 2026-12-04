using System;

namespace Features.DirectorModule.Data {
    // Server: how tense the run is for the whole crew, 0 (calm) to 1 (the most), and the director's phase. Threats
    // raise it (a started card, damage to the hull, anything that calls Add), the director lets it fall over time. The
    // active contract sets the limits: the ceiling is the heaviest threat the run may get, the floor how heavy the
    // threats of a peak should be at least. Not synced. Bound in DataInstaller.
    public sealed class TensionModel {
        private const float NO_FLOOR = 0f;
        private const float NO_CEILING = 1f;

        public float Tension { get; private set; }
        public TensionPhase Phase { get; private set; }
        public float Floor { get; private set; } = NO_FLOOR;
        public float Ceiling { get; private set; } = NO_CEILING;

        public event Action OnChanged;

        public void Add(float amount) =>
            SetTension(Tension + amount);

        public void SetTension(float tension) {
            tension = Clamp01(tension);
            if (tension == Tension)
                return;

            Tension = tension;
            OnChanged?.Invoke();
        }

        public void SetPhase(TensionPhase phase) {
            if (phase == Phase)
                return;

            Phase = phase;
            OnChanged?.Invoke();
        }

        // A floor above the ceiling is lowered to it.
        public void SetLimits(float floor, float ceiling) {
            ceiling = Clamp01(ceiling);
            floor = Math.Min(Clamp01(floor), ceiling);
            if (floor == Floor && ceiling == Ceiling)
                return;

            Floor = floor;
            Ceiling = ceiling;
            OnChanged?.Invoke();
        }

        public void ResetLimits() =>
            SetLimits(NO_FLOOR, NO_CEILING);

        // Calm and no tension; the limits stay.
        public void Reset() {
            Tension = 0f;
            Phase = TensionPhase.Calm;
            OnChanged?.Invoke();
        }

        private static float Clamp01(float value) =>
            value < 0f ? 0f : value > 1f ? 1f : value;
    }
}
