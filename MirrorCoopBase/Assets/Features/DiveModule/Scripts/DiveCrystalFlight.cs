using System;
using UnityEngine;

namespace Features.DiveModule {
    // A crystal thrown out of a broken rock or a player who sells it: it spins, bounces, flies into its target (the player
    // who gets it, the trader's shop) with a trail behind it and is gone, telling who threw it which way it came in. Only a picture on this peer: no collider, no physics, so nothing
    // bumps into it and the rope cannot hook it. The trail rides with the target: its points move by the target's own
    // move every frame, so it shows the crystal's way as the player sees it. Left in the world, the trail of a crystal
    // chasing a player who flew off was a long streak along the player's flight, cut off at its end.
    public sealed class DiveCrystalFlight : MonoBehaviour {
        // It shrinks over the last part of the way, so it goes into the player instead of vanishing in front of the eyes.
        private const float SHRINK_FROM_PROGRESS = 0.93f;

        [SerializeField] private DiveCrystalLook _look;
        [Tooltip("It fades after the crystal is gone, still riding with its target.")]
        [SerializeField] private TrailRenderer _trail;

        private DiveCrystalThrow _throw;
        private Func<Vector3?> _findTarget;
        private Vector3 _lastTarget;
        private Action<Vector3> _arrived;
        private float _age;
        private Vector3[] _trailPoints = new Vector3[0];
        private bool _hasArrived;
        private float _fadeSecondsLeft;

        // The target is asked for every frame: null once it is gone, and the crystal ends where it was last.
        public void Fly(in DiveCrystalThrow crystalThrow, Func<Vector3?> findTarget,
            DiveAsteroidFieldConfiguration configuration, Action<Vector3> arrived) {
            _throw = crystalThrow;
            _findTarget = findTarget;
            _arrived = arrived;
            _lastTarget = findTarget() ?? crystalThrow.Origin;
            _trail.emitting = false;
            _trail.widthMultiplier *= transform.localScale.x;
            _look.Begin(configuration);
        }

        // A crystal that hangs where it was thrown goes into this target now, after the wait.
        public void SendTo(Func<Vector3?> findTarget, float holdSeconds, float flySeconds, Action<Vector3> arrived) {
            _throw = new DiveCrystalThrow(transform.position, Vector3.zero, _throw.SpinDegreesPerSecond,
                _throw.SlowdownSeconds, _age + holdSeconds, flySeconds);
            _findTarget = findTarget;
            _arrived = arrived;
            _lastTarget = findTarget() ?? transform.position;
        }

        // After the target has moved in this frame.
        private void LateUpdate() {
            Vector3 target = _findTarget() ?? _lastTarget;
            CarryTrail(target - _lastTarget);
            _lastTarget = target;
            if (_hasArrived) {
                FadeOut();
                return;
            }

            _age += Time.deltaTime;
            float progress = DiveCrystalPath.Progress(_age, _throw.HoldSeconds, _throw.FlySeconds);
            if (progress >= 1f) {
                Arrive();
                return;
            }

            Vector3 thrown = DiveCrystalPath.Thrown(_throw.Origin, _throw.Velocity, _throw.SlowdownSeconds, _age);
            transform.position = DiveCrystalPath.Position(thrown, _lastTarget, progress);
            _trail.emitting = progress > 0f;
            transform.Rotate(_throw.SpinDegreesPerSecond * Time.deltaTime, Space.World);
            _look.Show(_age, progress, Mathf.InverseLerp(1f, SHRINK_FROM_PROGRESS, progress));
        }

        // The crystal is gone into its target; its trail fades out behind it.
        private void Arrive() {
            _hasArrived = true;
            _fadeSecondsLeft = _trail.time;
            transform.position = _lastTarget;
            _trail.emitting = false;
            _look.Show(_age, 1f, 0f);
            if (_findTarget() != null)
                _arrived?.Invoke((_lastTarget - _throw.Origin).normalized);
        }

        private void FadeOut() {
            _fadeSecondsLeft -= Time.deltaTime;
            if (_fadeSecondsLeft <= 0f)
                Destroy(gameObject);
        }

        private void CarryTrail(Vector3 move) {
            int count = _trail.positionCount;
            if (count == 0 || move == Vector3.zero)
                return;

            if (_trailPoints.Length < count)
                _trailPoints = new Vector3[count * 2];

            count = _trail.GetPositions(_trailPoints);
            for (int i = 0; i < count; i++)
                _trailPoints[i] += move;

            _trail.SetPositions(_trailPoints);
        }
    }
}
