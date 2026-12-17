using UnityEngine;

namespace Features.CameraModule.Scripts.Shake {
    // One jolt of the view: it reaches its full turn in the first part of its time, then eases back to nothing.
    public sealed class CameraKick {
        // The share of the time the jolt takes to reach its full turn.
        public const float ATTACK_SHARE = 0.15f;

        private readonly Vector3 _eulerDegrees;
        private readonly float _seconds;
        private float _age;

        public CameraKick(Vector3 eulerDegrees, float seconds) {
            _eulerDegrees = eulerDegrees;
            _seconds = Mathf.Max(seconds, 0.01f);
        }

        public bool IsOver => _age >= _seconds;

        public void Advance(float deltaTime) =>
            _age += Mathf.Max(deltaTime, 0f);

        public Vector3 EulerDegrees =>
            _eulerDegrees * Shape(_age / _seconds);

        // 0 at the start, 1 at the end of the attack, back to 0 at the end: fast in, soft out.
        public static float Shape(float share) {
            if (share <= 0f || share >= 1f)
                return 0f;

            if (share < ATTACK_SHARE)
                return Mathf.SmoothStep(0f, 1f, share / ATTACK_SHARE);

            float back = (share - ATTACK_SHARE) / (1f - ATTACK_SHARE);
            return (1f - back) * (1f - back);
        }
    }
}
