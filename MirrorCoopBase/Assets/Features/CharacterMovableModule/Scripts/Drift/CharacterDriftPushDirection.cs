using UnityEngine;

namespace Features.CharacterMovableModule.Scripts.Drift {
    // The push direction a drifting body really gets: it moves toward the direction the keys ask for at a limited
    // rate, so pressing, letting go of or swapping a key turns the push over a moment instead of flipping it in one
    // step. A rate of 0 follows the keys at once.
    public sealed class CharacterDriftPushDirection {
        public Vector3 Current { get; private set; }

        public Vector3 Step(Vector3 wanted, float turnPerSecond, float deltaTime) {
            Current = turnPerSecond > 0f
                ? Vector3.MoveTowards(Current, wanted, turnPerSecond * deltaTime)
                : wanted;
            return Current;
        }

        public void Reset() =>
            Current = Vector3.zero;
    }
}
