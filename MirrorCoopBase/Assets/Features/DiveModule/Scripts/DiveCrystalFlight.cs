using System;
using UnityEngine;

namespace Features.DiveModule {
    // A crystal thrown out of a broken rock or a player who sells it: it spins, bounces, flies into its target (the player
    // who gets it, the trader's shop) with a trail behind it and is gone, telling who threw it which way it came in. Only a picture on this peer: no collider, no physics, so nothing
    // bumps into it and the rope cannot hook it. The trail rides with the target: its points move by the target's own
    // move every frame, so it shows the crystal's way as the player sees it. Left in the world, the trail of a crystal
    // chasing a player who flew off was a long streak along the player's flight, cut off at its end. Its object comes from
    // DiveCrystalFlightPool and moves only while it has a trail.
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
        private Action<DiveCrystalFlight> _over;
        private Quaternion _rotation;
        private float _length;
        private float _trailWidth;
        private float _age;
        private Vector3[] _trailPoints = new Vector3[0];
        private bool _hasArrived;
        private float _fadeSecondsLeft;

        // What the crystal is drawn with, asked of the prefab too.
        public Renderer Renderer => _look.Renderer;

        // Once, when it is made. Over: called at the end of every flight.
        public void Attach(DiveCrystalDrawer drawer, int look, DiveAsteroidFieldConfiguration configuration,
            Action<DiveCrystalFlight> over) {
            _look.Attach(drawer, look, configuration);
            _over = over;
            _trailWidth = _trail.widthMultiplier;
            Rest();
        }

        // The target is asked for every frame: null once it is gone, and the crystal ends where it was last.
        public void Fly(in DiveCrystalThrow crystalThrow, Quaternion rotation, float length, Func<Vector3?> findTarget,
            Action<Vector3> arrived) {
            _throw = crystalThrow;
            _rotation = rotation;
            _length = length;
            _findTarget = findTarget;
            _arrived = arrived;
            _lastTarget = findTarget() ?? crystalThrow.Origin;
            _trail.widthMultiplier = _trailWidth * length;
            _age = 0f;
            _hasArrived = false;
            enabled = true;
        }

        // A crystal that has hung for so long at this place goes into this target at once.
        public void FlyFromRest(Vector3 position, Quaternion rotation, float length, float age, Vector3 spinDegreesPerSecond,
            float flySeconds, Func<Vector3?> findTarget, Action<Vector3> arrived) {
            Fly(new DiveCrystalThrow(position, Vector3.zero, spinDegreesPerSecond, 0f, age, flySeconds), rotation, length,
                findTarget, arrived);
            _age = age;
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
            Vector3 position = DiveCrystalPath.Position(thrown, _lastTarget, progress);
            if (progress > 0f)
                PullTrail(position);
            // Turned a little every frame, it would stop being a rotation after some hundred of them.
            _rotation = (Quaternion.Euler(_throw.SpinDegreesPerSecond * Time.deltaTime) * _rotation).normalized;
            _look.Show(position, _rotation, _length * Mathf.InverseLerp(1f, SHRINK_FROM_PROGRESS, progress), _age, progress);
        }

        private void PullTrail(Vector3 position) {
            transform.position = position;
            if (_trail.enabled)
                return;

            _trail.enabled = true;
            _trail.Clear();
            _trail.emitting = true;
        }

        // The crystal is gone into its target; its trail fades out behind it.
        private void Arrive() {
            _hasArrived = true;
            _fadeSecondsLeft = _trail.time;
            transform.position = _lastTarget;
            _trail.emitting = false;
            if (_findTarget() != null)
                _arrived?.Invoke((_lastTarget - _throw.Origin).normalized);
        }

        private void FadeOut() {
            _fadeSecondsLeft -= Time.deltaTime;
            if (_fadeSecondsLeft > 0f)
                return;

            Rest();
            _over(this);
        }

        private void Rest() {
            _trail.emitting = false;
            _trail.enabled = false;
            _findTarget = null;
            _arrived = null;
            enabled = false;
        }

        private void CarryTrail(Vector3 move) {
            int count = _trail.enabled ? _trail.positionCount : 0;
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
