using UnityEngine;

namespace Features.PlaneModule {
    // Another player's plane: it flies on along its last sent velocity and closes in on the sent pose smoothly.
    public sealed class PlaneCopyMotion {
        private readonly float _catchUpPerSecond;
        private readonly float _snapDistance;

        private PlanePose _latest;
        private bool _hasLatest;

        public PlaneCopyMotion(float catchUpPerSecond, float snapDistance) {
            _catchUpPerSecond = catchUpPerSecond;
            _snapDistance = snapDistance;
        }

        // The plane's own, as its pilot last sent it.
        public Vector3 Velocity => _latest.Velocity;

        // Poses come unreliably: an older one than the last is dropped.
        public void Receive(PlanePose pose) {
            if (_hasLatest && pose.Time <= _latest.Time)
                return;

            _latest = pose;
            _hasLatest = true;
        }

        public void Shift(Vector3 delta) =>
            _latest.Position += delta;

        public Pose Step(Pose shown, double now, float deltaTime) {
            if (_hasLatest == false)
                return shown;

            const float mostSecondsAhead = 0.5f;
            float age = Mathf.Clamp((float)(now - _latest.Time), 0f, mostSecondsAhead);
            Vector3 target = _latest.Position + _latest.Velocity * age;
            Vector3 carried = shown.position + _latest.Velocity * deltaTime;
            float share = 1f - Mathf.Exp(-_catchUpPerSecond * deltaTime);
            Vector3 position = Vector3.Distance(carried, target) > _snapDistance
                ? target
                : Vector3.Lerp(carried, target, share);
            return new Pose(position, Quaternion.Slerp(shown.rotation, _latest.Rotation, share));
        }
    }
}
