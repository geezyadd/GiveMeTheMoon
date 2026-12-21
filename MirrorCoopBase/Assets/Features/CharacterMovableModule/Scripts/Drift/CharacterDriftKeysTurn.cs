using UnityEngine;

namespace Features.CharacterMovableModule.Scripts.Drift {
    // The move keys push a drifting body only a little, but turn it like a strong push would: this is the flight that
    // push would give on top of the real one. Only the turn head first reads it; the body does not fly with it.
    public sealed class CharacterDriftKeysTurn {
        private readonly CharacterDriftMotion _motion = new();

        public Vector3 Flight { get; private set; }

        public void Step(Vector3 pushDirection, CharacterDriftSettings settings, float deltaTime) {
            // The slow drift that is left after a flight is the real body's; of this one nothing stays.
            Flight = pushDirection == Vector3.zero
                ? Flight * Mathf.Exp(-settings.DampingPerSecond * deltaTime)
                : _motion.Step(Flight, pushDirection, settings, deltaTime, settings.MoveKeysTurnScale);
        }

        public void Reset() =>
            Flight = Vector3.zero;
    }
}
