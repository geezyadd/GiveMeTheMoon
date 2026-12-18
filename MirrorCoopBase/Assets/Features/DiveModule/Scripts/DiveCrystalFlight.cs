using System;
using Features.CharacterMovableModule.Scripts;
using UnityEngine;

namespace Features.DiveModule {
    // A crystal thrown out of a broken rock: it spins, bounces, flies into the player with a trail behind it and is
    // gone, telling who threw it which way it came in. Only a picture on this peer: no collider, no physics, so nothing
    // bumps into it and the rope cannot hook it.
    public sealed class DiveCrystalFlight : MonoBehaviour {
        // It shrinks over the last part of the way, so it goes into the player instead of vanishing in front of the eyes.
        private const float SHRINK_FROM_PROGRESS = 0.93f;

        [SerializeField] private DiveCrystalLook _look;
        [Tooltip("On a child of its own: it stays behind and fades after the crystal is gone.")]
        [SerializeField] private TrailRenderer _trail;

        private DiveCrystalThrow _throw;
        private CharacterMovableBase _player;
        private Vector3 _lastTarget;
        private Action<Vector3> _arrived;
        private float _age;

        public void Fly(in DiveCrystalThrow crystalThrow, CharacterMovableBase player,
            DiveAsteroidFieldConfiguration configuration, Action<Vector3> arrived) {
            _throw = crystalThrow;
            _player = player;
            _arrived = arrived;
            _lastTarget = DiveCrystalTarget.Point(player);
            _trail.emitting = false;
            _trail.widthMultiplier *= transform.localScale.x;
            _look.Begin(configuration);
        }

        // After the player's body has moved in this frame.
        private void LateUpdate() {
            _age += Time.deltaTime;
            float progress = DiveCrystalPath.Progress(_age, _throw.HoldSeconds, _throw.FlySeconds);
            if (progress >= 1f) {
                Arrive();
                return;
            }

            // A player that left meanwhile: the crystal ends where the player was last.
            if (_player != null)
                _lastTarget = DiveCrystalTarget.Point(_player);

            Vector3 thrown = DiveCrystalPath.Thrown(_throw.Origin, _throw.Velocity, _throw.SlowdownSeconds, _age);
            transform.position = DiveCrystalPath.Position(thrown, _lastTarget, progress);
            _trail.emitting = progress > 0f;
            transform.Rotate(_throw.SpinDegreesPerSecond * Time.deltaTime, Space.World);
            _look.Show(_age, progress, Mathf.InverseLerp(1f, SHRINK_FROM_PROGRESS, progress));
        }

        private void Arrive() {
            _trail.transform.SetParent(null);
            _trail.autodestruct = true;
            if (_player != null)
                _arrived?.Invoke((_lastTarget - _throw.Origin).normalized);
            Destroy(gameObject);
        }
    }
}
