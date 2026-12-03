using System;
using Features.TargetModule;
using UnityEngine;
using UnityEngine.Animations.Rigging;

namespace Features.TentacleModule.Scripts.View {
    // One tentacle as a peer shows it (PLACEHOLDER art): it grows out of the void beside the ship with the Appear
    // animation, its chain IK reaches for the grip point on the deck edge and holds it, a jerk snaps its root back for
    // a moment, and when it lets go it sinks away with the Disappear animation. Its bones carry the weapon triggers;
    // its Target takes slaps (the aim point near the grip, where the crew can reach).
    public sealed class TentacleBody : MonoBehaviour {
        private const string APPEAR_LAYER = "Appear";
        private const string APPEAR_STATE = "Appear";
        private const string DISAPPEAR_STATE = "Disappear";
        private const string SIDE_PARAMETER = "TentacleSide";

        [SerializeField] private Animator _animator;
        [SerializeField] private Rig _rig;
        [Tooltip("The chain IK's target: put on the grip point.")]
        [SerializeField] private Transform _ikTarget;
        [SerializeField] private TentacleHitbox[] _hitboxes = Array.Empty<TentacleHitbox>();
        [SerializeField] private Target _target;
        [Tooltip("Seconds after the start of Appear before the tip starts reaching for the grip.")]
        [SerializeField, Min(0f)] private float _reachDelaySeconds = 0.4f;
        [Tooltip("How far a jerk snaps the root back, metres, and over how many seconds it eases back.")]
        [SerializeField, Min(0f)] private float _jerkMeters = 1.2f;
        [SerializeField, Min(0.05f)] private float _jerkSeconds = 0.5f;

        private Vector3 _rootLocal;
        private Vector3 _gripLocal;
        private Vector3 _jerkAway;
        private float _age;
        private float _grabSeconds = 1f;
        private float _jerkAge = float.MaxValue;
        private float _releaseAge = -1f;
        private float _releaseWeight;
        private float _goneSeconds;

        public int Id { get; private set; }
        public bool IsGone => _releaseAge >= _goneSeconds;

        // A slap landed on it on this peer.
        public event Action<TentacleBody> Slapped;

        private void Awake() {
            if (_target != null)
                _target.Hit += OnHit;
        }

        private void OnDestroy() {
            if (_target != null)
                _target.Hit -= OnHit;
        }

        public void Show(int id, ulong targetId, Transform ship, Vector3 gripLocal, Vector3 rootLocal, float side, float grabSeconds) {
            Id = id;
            _grabSeconds = Mathf.Max(0.05f, grabSeconds);
            _rootLocal = rootLocal;
            _gripLocal = gripLocal;
            transform.SetParent(ship, false);
            Vector3 reach = gripLocal - rootLocal;
            transform.localPosition = rootLocal;
            transform.localRotation = reach.sqrMagnitude > 0.0001f ? Quaternion.LookRotation(reach, Vector3.up) : Quaternion.identity;
            _ikTarget.position = ship.TransformPoint(gripLocal);
            _ikTarget.rotation = transform.rotation;
            _jerkAway = -reach.normalized;
            _rig.weight = 0f;
            foreach (TentacleHitbox hitbox in _hitboxes)
                hitbox.Arm(targetId);

            if (_target != null)
                _target.enabled = true;

            _animator.SetFloat(SIDE_PARAMETER, side > 0f ? 1f : 0f);
            PlayOnAppearLayer(APPEAR_STATE);
            gameObject.SetActive(true);
        }

        public void Jerk() =>
            _jerkAge = 0f;

        public void Release(float goneSeconds) {
            if (_releaseAge >= 0f)
                return;

            _releaseAge = 0f;
            _releaseWeight = _rig.weight;
            _goneSeconds = goneSeconds;
            foreach (TentacleHitbox hitbox in _hitboxes)
                hitbox.Disarm();

            if (_target != null)
                _target.enabled = false;

            PlayOnAppearLayer(DISAPPEAR_STATE);
        }

        private void Update() {
            float dt = Time.deltaTime;
            _age += dt;
            if (_releaseAge >= 0f) {
                _releaseAge += dt;
                _rig.weight = _goneSeconds > 0f ? Mathf.Lerp(_releaseWeight, 0f, _releaseAge / Mathf.Min(_goneSeconds, 0.4f)) : 0f;
            } else {
                _rig.weight = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((_age - _reachDelaySeconds) / _grabSeconds));
            }

            _jerkAge += dt;
            float snap = _jerkAge < _jerkSeconds ? Mathf.Sin(Mathf.Clamp01(_jerkAge / _jerkSeconds) * Mathf.PI) : 0f;
            transform.localPosition = _rootLocal + _jerkAway * (_jerkMeters * snap);
            // The grip stays on the hull while the root snaps.
            if (transform.parent != null)
                _ikTarget.position = transform.parent.TransformPoint(_gripLocal);
        }

        private void PlayOnAppearLayer(string state) {
            int layer = _animator.GetLayerIndex(APPEAR_LAYER);
            if (layer >= 0)
                _animator.Play(state, layer, 0f);
        }

        private void OnHit(TargetHit hit) =>
            Slapped?.Invoke(this);
    }
}
