using System;
using Features.ActiveRagdollModule;
using Features.TargetModule;
using Mirror;
using UnityEngine;
using UnityEngine.Animations.Rigging;

namespace Features.TentacleModule.Scripts.View {
    // One tentacle as a peer shows it (PLACEHOLDER art), an active ragdoll: a chain of physical segments that chase the
    // animated pose (Appear, then the chain IK reaching for the grip on the deck edge). Its first segment is pinned to
    // the root point beside the ship; its tip is pulled onto the grip and, once it has reached it, pinned there exactly
    // while it holds. The segments are solid (players
    // bump into them and push them), are the weapon targets and the parts of its slap Target: a slap anywhere on it
    // counts and knocks the touched segment away. A jerk snaps its root back for a moment; when it lets go it sinks
    // away with the Disappear animation and stops colliding. No gravity: it floats in the void.
    [DefaultExecutionOrder(-200)]
    public sealed class TentacleBody : MonoBehaviour {
        private const string APPEAR_LAYER = "Appear";
        private const string APPEAR_STATE = "Appear";
        private const string DISAPPEAR_STATE = "Disappear";
        private const string SIDE_PARAMETER = "TentacleSide";

        [SerializeField] private Animator _animator;
        [SerializeField] private RagdollBody _body;
        [SerializeField] private AnimatedPoseSampler _sampler;
        [Tooltip("The chain IK's weight (the rig is built into the animator's graph by the pose sampler).")]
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
        [Tooltip("The tip is pinned to the grip once the reach is this far done (the IK weight).")]
        [SerializeField, Range(0f, 1f)] private float _pinAtReach = 0.95f;
        [Tooltip("The pull of the tip onto the grip before it is pinned (acceleration per metre) and its damping.")]
        [SerializeField, Min(0f)] private float _gripPull = 80f;
        [SerializeField, Min(0f)] private float _gripDamping = 12f;
        [Tooltip("The velocity change a slap gives the touched segment, as a share of the hand's speed.")]
        [SerializeField, Min(0f)] private float _slapPushShare = 0.6f;
        [Tooltip("At most this velocity change from one slap, m/s.")]
        [SerializeField, Min(0f)] private float _maxSlapPush = 6f;

        private RagdollLimb _rootLimb;
        private RagdollLimb _tipLimb;
        private Vector3 _rootLimbLocalPosition;
        private Quaternion _rootLimbLocalRotation;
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
        public bool IsHolding => _releaseAge < 0f;

        // A slap landed on it on this peer.
        public event Action<TentacleBody> Slapped;

        private void Awake() {
            if (_target != null)
                _target.Hit += OnHit;

            if (_sampler != null)
                _sampler.RigEvaluating += OnRigEvaluating;

            if (_body.Limbs.Count == 0)
                return;

            _rootLimb = _body.Root;
            _tipLimb = _body.Limbs[_body.Limbs.Count - 1];
            _rootLimbLocalPosition = transform.InverseTransformPoint(_rootLimb.transform.position);
            _rootLimbLocalRotation = Quaternion.Inverse(transform.rotation) * _rootLimb.transform.rotation;
            foreach (RagdollLimb limb in _body.Limbs)
                limb.Rigidbody.useGravity = false;

            _rootLimb.Rigidbody.isKinematic = true;
        }

        private void OnDestroy() {
            if (_target != null)
                _target.Hit -= OnHit;

            if (_sampler != null)
                _sampler.RigEvaluating -= OnRigEvaluating;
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
            PlaceSegments();
            IgnoreShipColliders(ship);
            _tipLimb.Rigidbody.isKinematic = false;
            foreach (TentacleHitbox hitbox in _hitboxes)
                hitbox.Arm(targetId);

            if (_target != null)
                _target.enabled = true;

            _animator.SetFloat(SIDE_PARAMETER, side > 0f ? 1f : 0f);
            PlayOnAppearLayer(APPEAR_STATE);
        }

        public void Jerk() =>
            _jerkAge = 0f;

        public void Release(float goneSeconds) {
            if (!IsHolding)
                return;

            _releaseAge = 0f;
            _releaseWeight = _rig.weight;
            if (_tipLimb != null)
                _tipLimb.Rigidbody.isKinematic = false;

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
            if (!IsHolding) {
                _releaseAge += dt;
                _rig.weight = _goneSeconds > 0f ? Mathf.Lerp(_releaseWeight, 0f, _releaseAge / Mathf.Min(_goneSeconds, 0.4f)) : 0f;
            } else {
                _rig.weight = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((_age - _reachDelaySeconds) / _grabSeconds));
            }

            _jerkAge += dt;
            float snap = _jerkAge < _jerkSeconds ? Mathf.Sin(Mathf.Clamp01(_jerkAge / _jerkSeconds) * Mathf.PI) : 0f;
            transform.localPosition = _rootLocal + _jerkAway * (_jerkMeters * snap);
        }

        // Before the pose sampler and every force: the pinned segment moves with the root point (the ship carries it),
        // and while holding the tip is pulled onto the grip.
        private void FixedUpdate() {
            if (_rootLimb == null)
                return;

            PinRoot();
            if (!IsHolding || transform.parent == null)
                return;

            Rigidbody tip = _tipLimb.Rigidbody;
            Vector3 grip = transform.parent.TransformPoint(_gripLocal);
            if (_rig.weight >= _pinAtReach) {
                PinTip(tip, grip);
                return;
            }

            float pull = _gripPull * Mathf.Clamp01(_rig.weight);
            if (pull > 0f)
                _tipLimb.AddAcceleration((grip - tip.position) * pull - tip.linearVelocity * _gripDamping);
        }

        // Point to point on the grip: the tip turns to keep pointing along the chain, its position does not move.
        private void PinTip(Rigidbody tip, Vector3 grip) {
            Vector3 along = _tipLimb.Parent != null ? tip.position - _tipLimb.Parent.Rigidbody.position : Vector3.zero;
            Vector3 wanted = _tipLimb.Parent != null ? grip - _tipLimb.Parent.Rigidbody.position : Vector3.zero;
            Quaternion rotation = along.sqrMagnitude > 0.0001f && wanted.sqrMagnitude > 0.0001f
                ? Quaternion.FromToRotation(along, wanted) * tip.rotation
                : tip.rotation;
            tip.isKinematic = true;
            tip.position = grip;
            tip.rotation = rotation;
            _tipLimb.transform.SetPositionAndRotation(grip, rotation);
        }

        // The animated pose stands shifted from the pinned root by this much (the Appear animation moves the root
        // bone): the grip target moves with it, so the reach ends on the real grip, not above it.
        private void OnRigEvaluating(Vector3 animatedPoseShift) {
            if (transform.parent != null)
                _ikTarget.position = transform.parent.TransformPoint(_gripLocal) + animatedPoseShift;
        }

        private void PinRoot() {
            Rigidbody root = _rootLimb.Rigidbody;
            Vector3 position = transform.TransformPoint(_rootLimbLocalPosition);
            Quaternion rotation = transform.rotation * _rootLimbLocalRotation;
            root.position = position;
            root.rotation = rotation;
            _rootLimb.transform.SetPositionAndRotation(position, rotation);
        }

        // Spawned in the bind pose at the root point: every segment starts where it hangs, still.
        private void PlaceSegments() {
            foreach (RagdollLimb limb in _body.Limbs) {
                limb.Rigidbody.position = limb.transform.position;
                limb.Rigidbody.rotation = limb.transform.rotation;
                if (!limb.Rigidbody.isKinematic) {
                    limb.Rigidbody.linearVelocity = Vector3.zero;
                    limb.Rigidbody.angularVelocity = Vector3.zero;
                }
            }
        }

        // The hull, the deck and the ship's fixed parts would fight the grip. Only the ship's own colliders: players,
        // items and anything else with its own network identity on board still bump into it.
        private void IgnoreShipColliders(Transform ship) {
            NetworkIdentity shipIdentity = ship.GetComponentInParent<NetworkIdentity>();
            foreach (Collider shipCollider in ship.GetComponentsInChildren<Collider>(true)) {
                if (shipCollider.isTrigger || shipCollider.transform.IsChildOf(transform))
                    continue;

                if (shipCollider.GetComponentInParent<NetworkIdentity>() != shipIdentity || shipCollider.GetComponentInParent<RagdollLimb>() != null)
                    continue;

                _body.IgnoreCollisionsWith(shipCollider, true);
            }
        }

        private void PlayOnAppearLayer(string state) {
            int layer = _animator.GetLayerIndex(APPEAR_LAYER);
            if (layer >= 0)
                _animator.Play(state, layer, 0f);
        }

        // The hand that slapped is near the aim point minus the offset; the segment nearest to it is knocked away.
        private void OnHit(TargetHit hit) {
            Vector3 hand = _target.AimPoint.position - hit.LimbToAimPoint;
            RagdollLimb nearest = null;
            float best = float.MaxValue;
            foreach (RagdollLimb limb in _body.Limbs) {
                if (limb.Rigidbody.isKinematic)
                    continue;

                float distance = (limb.Rigidbody.position - hand).sqrMagnitude;
                if (distance < best) {
                    best = distance;
                    nearest = limb;
                }
            }

            if (nearest != null)
                nearest.Rigidbody.AddForce(Vector3.ClampMagnitude(hit.LimbVelocity * _slapPushShare, _maxSlapPush), ForceMode.VelocityChange);

            Slapped?.Invoke(this);
        }
    }
}
