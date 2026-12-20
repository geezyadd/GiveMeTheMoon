using Features.WeaponModule.Scripts.Parts.Delivery;
using UnityEngine;

namespace Features.WeaponModule.Scripts.Feel {
    // A steady beam from the muzzle to where the shots end. Every shot renews it, so it goes out by itself once they
    // stop, whatever the reason (the trigger, a swap, a drop).
    public sealed class WeaponBeam : MonoBehaviour {
        [SerializeField] private Transform _muzzle;
        [Tooltip("The beam: two points in world space.")]
        [SerializeField] private LineRenderer _beam;
        [Tooltip("A shot that ends nearer than this shows no beam, metres: the drill's bit is there itself.")]
        [SerializeField, Min(0f)] private float _fromMeters;
        [SerializeField, Min(0f)] private float _beamWidth = 0.07f;
        [Tooltip("How much the beam's width trembles, as a share of it.")]
        [SerializeField, Range(0f, 1f)] private float _beamTremble = 0.35f;
        [Tooltip("How long the beam stays after a shot, seconds: longer than the pause between two shots.")]
        [SerializeField, Min(0.01f)] private float _beamHoldSeconds = 0.18f;
        [Tooltip("How fast the beam's end follows the shots, seconds.")]
        [SerializeField, Min(0.001f)] private float _beamFollowSeconds = 0.05f;

        // From the muzzle to the last shot's end, so a moving holder carries the beam along.
        private Vector3 _target;
        private Vector3 _reach;
        private float _offTime;

        // False: the shot ended too near for a beam.
        public bool TryShow(in WeaponShotOutcome outcome) {
            if (Vector3.Distance(outcome.Shot.Origin, outcome.EndPoint) < _fromMeters) {
                _offTime = 0f;
                return false;
            }

            _target = outcome.EndPoint - _muzzle.position;
            if (Time.time >= _offTime)
                _reach = _target;

            _offTime = Time.time + _beamHoldSeconds;
            return true;
        }

        private void OnDisable() =>
            _beam.enabled = false;

        private void LateUpdate() {
            bool isOn = Time.time < _offTime;
            _beam.enabled = isOn;
            if (isOn == false)
                return;

            _reach = Vector3.Lerp(_reach, _target, 1f - Mathf.Exp(-Time.deltaTime / _beamFollowSeconds));
            _beam.SetPosition(0, _muzzle.position);
            _beam.SetPosition(1, _muzzle.position + _reach);
            _beam.widthMultiplier = _beamWidth * (1f - _beamTremble * Random.value);
        }
    }
}
