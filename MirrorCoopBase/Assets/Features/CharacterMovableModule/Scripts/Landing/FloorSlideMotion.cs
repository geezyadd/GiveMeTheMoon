using UnityEngine;

namespace Features.CharacterMovableModule.Scripts.Landing {
    // One step of the planar velocity while a landed body slides on its side: it only slows down, the keys do not drive
    // it. They turn the slide smoothly toward where they point; a key against the slide does not turn it.
    public static class FloorSlideMotion {
        private const float NoWish = 0.01f;
        private const float AgainstDegrees = 135f;

        public static Vector3 Step(Vector3 planar, Vector3 wish, float turnDegrees, float brakeStep) {
            float speed = Mathf.Max(planar.magnitude - brakeStep, 0f);
            if (wish.magnitude < NoWish)
                return planar.normalized * speed;

            float angle = Vector3.SignedAngle(planar, wish, Vector3.up);
            float turn = Mathf.Abs(angle) < AgainstDegrees ? Mathf.Clamp(angle, -turnDegrees, turnDegrees) : 0f;
            return Quaternion.AngleAxis(turn, Vector3.up) * planar.normalized * speed;
        }
    }
}
