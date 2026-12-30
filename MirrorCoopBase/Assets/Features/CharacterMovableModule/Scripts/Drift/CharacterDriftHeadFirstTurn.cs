using UnityEngine;

namespace Features.CharacterMovableModule.Scripts.Drift {
    // The turn a drifting body shows so that it flies head first: its up axis goes smoothly toward its flight
    // direction, the more the faster it flies: upright below the settings' minimum speed, fully head first from their
    // full speed on. When it no longer flies (the drift ended, the ship caught it) it smoothly stands upright again. A world rotation, laid over the body's facing.
    public sealed class CharacterDriftHeadFirstTurn {
        public Quaternion Rotation { get; private set; } = Quaternion.identity;

        public Quaternion Step(bool isFlying, Vector3 velocity, CharacterDriftSettings settings, float deltaTime) =>
            Step(isFlying, velocity, settings, settings != null ? settings.HeadFirstTurnPerSecond : 0f, deltaTime);

        // The same at another speed of the turn (a short fast flight has no time for the usual one).
        public Quaternion Step(bool isFlying, Vector3 velocity, CharacterDriftSettings settings, float turnPerSecond,
            float deltaTime) {
            if (settings == null) {
                Rotation = Quaternion.identity;
                return Rotation;
            }

            Quaternion target = isFlying ? Target(velocity, settings) : Quaternion.identity;
            float share = 1f - Mathf.Exp(-turnPerSecond * deltaTime);
            Rotation = Quaternion.Slerp(Rotation, target, share);
            return Rotation;
        }

        // Where the flight wants the body: upright below the minimum speed, head first from the full speed on, and a
        // share of the way between them. So a slow body whose flight swaps sides passes through upright instead of
        // swinging half a turn over.
        private static Quaternion Target(Vector3 velocity, CharacterDriftSettings settings) {
            float speed = velocity.magnitude;
            float minSpeed = settings.HeadFirstMinSpeedMetersPerSecond;
            if (speed <= minSpeed || speed <= Mathf.Epsilon)
                return Quaternion.identity;

            float fullSpeed = Mathf.Max(settings.HeadFirstFullSpeedMetersPerSecond, minSpeed);
            float weight = fullSpeed > minSpeed ? Mathf.InverseLerp(minSpeed, fullSpeed, speed) : 1f;
            Quaternion headFirst = Quaternion.FromToRotation(Vector3.up, velocity / speed);
            return Quaternion.Slerp(Quaternion.identity, headFirst, weight);
        }

        // Takes the turn from elsewhere (a body standing on a rock's side), so flying again starts from it.
        public void Hold(Quaternion rotation) =>
            Rotation = rotation;

        public void Reset() =>
            Rotation = Quaternion.identity;
    }
}
