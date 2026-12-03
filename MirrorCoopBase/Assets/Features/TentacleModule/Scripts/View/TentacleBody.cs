using System;
using Features.ActiveRagdollModule;
using Features.TargetModule;
using Mirror;
using UnityEngine;
using UnityEngine.Animations.Rigging;

namespace Features.TentacleModule.Scripts.View {
    // One tentacle as a peer shows it (PLACEHOLDER art), an active ragdoll: a chain of physical segments that chase the
    // animated pose (Appear, then the chain IK reaching for the grip on the ship). Its first segment is pinned to the
    // root point, fixed in the world (only a floating-origin shift moves it); its tip is pulled onto the grip and, once
    // it has reached it, pinned there exactly while it holds. The segments are solid (players
    // bump into them and push them), are the weapon targets and the parts of its slap Target: a slap anywhere on it
    // counts and knocks the touched segment away. A jerk snaps its root back for a moment; when it lets go it is
    // reeled back into the void along its own curve and stops colliding. No gravity: it floats in the void. It rises out of the
    // void on the root point and sinks back into it: its material (Tentacle/Portal Lit) presses whatever is below the
    // void flat onto it, and the void opens before it and closes after it.
    [DefaultExecutionOrder(-200)]
    public sealed class TentacleBody : MonoBehaviour {
        private const string APPEAR_LAYER = "Appear";
        private const string APPEAR_STATE = "Appear";
        private const string SIDE_PARAMETER = "TentacleSide";
        private static readonly int PORTAL_PLANE = Shader.PropertyToID("_PortalPlane");
        // The effect is built on planes lying in their local XZ, face up: unturned in the world, they lie flat.
        private static readonly Quaternion FLAT_EFFECT_ROTATION = Quaternion.identity;

        [SerializeField] private Animator _animator;
        [SerializeField] private RagdollBody _body;
        [SerializeField] private AnimatedPoseSampler _sampler;
        [Tooltip("The chain IK's weight (the rig is built into the animator's graph by the pose sampler).")]
        [SerializeField] private Rig _rig;
        [Tooltip("The chain IK's target: put on the grip point.")]
        [SerializeField] private Transform _ikTarget;
        [SerializeField] private TentacleHitbox[] _hitboxes = Array.Empty<TentacleHitbox>();
        [SerializeField] private Target _target;
        [Tooltip("The void it grows out of, on the root point: laid flat (horizontal, its face up) whichever way the tentacle faces.")]
        [SerializeField] private Transform _anchorEffect;
        [Tooltip("Seconds the void takes to open from nothing on the spawn, and to close once it has sunk back in.")]
        [SerializeField, Min(0.01f)] private float _portalSeconds = 0.25f;
        [Tooltip("Seconds it takes to rise out of the void (from its whole length below the hole) after the spawn.")]
        [SerializeField, Min(0.01f)] private float _riseSeconds = 0.35f;
        [Tooltip("Seconds it takes, when it lets go, to be reeled back into the void along its own curve.")]
        [SerializeField, Min(0.01f)] private float _sinkSeconds = 0.6f;
        [Tooltip("Risen out, how far below the void, metres, what is below is pressed flat: its thick base bending over the void stays round. Rising and sinking the press is on the void.")]
        [SerializeField, Min(0f)] private float _pressBelowMeters = 2f;
        [Tooltip("Seconds after the start of Appear before the tip starts reaching for the grip.")]
        [SerializeField, Min(0f)] private float _reachDelaySeconds = 0.1f;
        [Tooltip("How far a jerk snaps the root back, metres, and over how many seconds it eases back.")]
        [SerializeField, Min(0f)] private float _jerkMeters = 1.2f;
        [SerializeField, Min(0.05f)] private float _jerkSeconds = 0.5f;
        [Tooltip("The tip is pinned to the grip once the reach is this far done (the IK weight).")]
        [SerializeField, Range(0f, 1f)] private float _pinAtReach = 0.95f;
        [Tooltip("The pull of the tip onto the grip before it is pinned (acceleration per metre) and its damping.")]
        [SerializeField, Min(0f)] private float _gripPull = 80f;
        [SerializeField, Min(0f)] private float _gripDamping = 12f;
        [Tooltip("A slap's push, like a head's: the touched segment's velocity change is the hand's velocity times this.")]
        [SerializeField, Min(0f)] private float _slapSpeedScale = 6f;
        [Tooltip("The touched segment's velocity change is at least this, m/s, however slowly the hand moves.")]
        [SerializeField, Min(0f)] private float _minSlapSpeed = 14f;
        [Tooltip("The largest velocity change a slap gives the touched segment, m/s.")]
        [SerializeField, Min(0f)] private float _maxSlapSpeed = 40f;
        [Tooltip("Each next segment away from the touched one gets the previous one's push times this, so the slap bends the body around the hit instead of one segment alone.")]
        [SerializeField, Range(0f, 1f)] private float _slapSpread = 0.6f;
        [Tooltip("How many segments on each side of the touched one share the push.")]
        [SerializeField, Min(0)] private int _slapSpreadSegments = 3;

        private RagdollLimb _rootLimb;
        private RagdollLimb _tipLimb;
        private Vector3 _rootLimbLocalPosition;
        private Quaternion _rootLimbLocalRotation;
        private Transform _ship;
        private Vector3 _rootWorld;
        private Vector3 _gripLocal;
        private Vector3 _jerkAway;
        private float _age;
        private float _grabSeconds = 1f;
        private float _jerkAge = float.MaxValue;
        private float _releaseAge = -1f;
        private float _releaseWeight;
        private float _goneSeconds;
        private float _depthMeters;
        private Vector3 _anchorEffectScale = Vector3.one;
        private Renderer[] _renderers = Array.Empty<Renderer>();
        private MaterialPropertyBlock _portalBlock;
        private float _belowMeters;
        private bool _isRising;
        private bool _isReeling;
        private Vector3[] _reelPoints = Array.Empty<Vector3>();
        private Quaternion[] _reelRotations = Array.Empty<Quaternion>();
        private float[] _reelArc = Array.Empty<float>();
        private Vector3[] _bindLocalPositions = Array.Empty<Vector3>();
        private float _carriedBelowMeters;
        private float _reachMeters;
        private bool _isPinned;

        public int Id { get; private set; }

        // The chain's length from the pinned root segment to the tip, metres: as far as it reaches when pulled straight
        // (read from the prefab too).
        public float ReachMeters {
            get {
                float length = 0f;
                for (int i = 1; i < _body.Limbs.Count; i++)
                    length += Vector3.Distance(_body.Limbs[i - 1].transform.position, _body.Limbs[i].transform.position);

                return length;
            }
        }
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
            _bindLocalPositions = new Vector3[_body.Limbs.Count];
            for (int i = 0; i < _body.Limbs.Count; i++)
                _bindLocalPositions[i] = _body.Limbs[i].transform.localPosition;
            if (_anchorEffect != null)
                _anchorEffectScale = _anchorEffect.localScale;

            _renderers = GetComponentsInChildren<SkinnedMeshRenderer>(true);
            _portalBlock = new MaterialPropertyBlock();
        }

        private void OnDestroy() {
            if (_target != null)
                _target.Hit -= OnHit;

            if (_sampler != null)
                _sampler.RigEvaluating -= OnRigEvaluating;
        }

        // ship: what it grips (gripLocal in its space); the root stays at rootWorld, facing rootRotation.
        public void Show(int id, ulong targetId, Transform ship, Vector3 gripLocal, Vector3 rootWorld, Quaternion rootRotation, float grabSeconds) {
            Id = id;
            _grabSeconds = Mathf.Max(0.05f, grabSeconds);
            _ship = ship;
            _rootWorld = rootWorld;
            _gripLocal = gripLocal;
            _isPinned = false;
            transform.SetPositionAndRotation(rootWorld, rootRotation);
            if (_anchorEffect != null)
                _anchorEffect.rotation = FLAT_EFFECT_ROTATION;
            _ikTarget.position = ship.TransformPoint(gripLocal);
            _ikTarget.rotation = transform.rotation;
            _jerkAway = rootRotation * Vector3.back;
            _rig.weight = 0f;
            PlaceSegments();
            _reachMeters = ReachMeters;
            _depthMeters = _reachMeters + 0.5f;
            ApplyDepth();
            PlaceSegments();
            _carriedBelowMeters = _belowMeters;
            IgnoreShipColliders(ship);
            StartRise();
            foreach (TentacleHitbox hitbox in _hitboxes)
                hitbox.Arm(targetId);

            if (_target != null)
                _target.enabled = true;

            _animator.SetFloat(SIDE_PARAMETER, 1f);
            PlayOnAppearLayer(APPEAR_STATE);
        }

        public void Jerk() =>
            _jerkAge = 0f;

        // A floating-origin shift: the root moves with the rest of the world.
        public void ShiftWorld(Vector3 delta) {
            _rootWorld += delta;
            for (int i = 0; i < _reelPoints.Length; i++)
                _reelPoints[i] += delta;

            transform.position += delta;
        }

        public void Release(float goneSeconds) {
            if (!IsHolding)
                return;

            EndRise();
            _releaseAge = 0f;
            _releaseWeight = _rig.weight;
            StartReel();

            _goneSeconds = goneSeconds;
            foreach (TentacleHitbox hitbox in _hitboxes)
                hitbox.Disarm();

            if (_target != null)
                _target.enabled = false;

        }

        private void Update() {
            float dt = Time.deltaTime;
            _age += dt;
            if (!IsHolding) {
                _releaseAge += dt;
                _rig.weight = _goneSeconds > 0f ? Mathf.Lerp(_releaseWeight, 0f, _releaseAge / (_sinkSeconds * GoneShare)) : 0f;
            } else {
                _rig.weight = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((_age - _reachDelaySeconds) / _grabSeconds));
            }

            _jerkAge += dt;
            ApplyDepth();
        }


        // The void sits on the root point (snapped back by a jerk); the tentacle stands as far below it as it has not
        // risen yet or has sunk again, and its material presses whatever is below the void flat onto it, so it grows
        // out of the hole and goes back into it. The void opens before it rises and closes after it has sunk.
        private void ApplyDepth() {
            float snap = _jerkAge < _jerkSeconds ? Mathf.Sin(Mathf.Clamp01(_jerkAge / _jerkSeconds) * Mathf.PI) : 0f;
            Vector3 hole = _rootWorld + _jerkAway * (_jerkMeters * snap);
            float below;
            float open;
            if (IsHolding) {
                float rise = Mathf.Clamp01(_age / _riseSeconds);
                below = 1f - (1f - (1f - rise) * (1f - rise));
                open = Mathf.Clamp01(_age / _portalSeconds);
            } else {
                // Reeled in (FixedUpdate), then the void closes: squeezed to fit when it has less time than that.
                float share = GoneShare;
                float closeStart = _sinkSeconds * share;
                below = 0f;
                open = _goneSeconds > 0f ? 1f - Mathf.Clamp01((_releaseAge - closeStart) / (_portalSeconds * share)) : 0f;
            }

            _belowMeters = _depthMeters * below;
            transform.position = hole + Vector3.down * _belowMeters;
            if (_anchorEffect != null) {
                _anchorEffect.position = hole;
                _anchorEffect.localScale = _anchorEffectScale * Mathf.SmoothStep(0f, 1f, open);
            }

            // Gone into the closed void: nothing of it shows any more.
            bool isShown = IsHolding || open > 0f;
            float pressY = IsHolding ? hole.y - _pressBelowMeters * Mathf.Clamp01(1f - below * 4f) : hole.y;
            _portalBlock.SetVector(PORTAL_PLANE, new Vector4(0f, 1f, 0f, -pressY));
            foreach (Renderer meshRenderer in _renderers) {
                meshRenderer.SetPropertyBlock(_portalBlock);
                meshRenderer.enabled = isShown;
            }
        }

        // Before the pose sampler and every force: the pinned segment stays on the root point, and while holding the tip
        // is pulled onto the grip.
        private void FixedUpdate() {
            if (_rootLimb == null)
                return;

            if (_isReeling) {
                PlaceOnReel();
                return;
            }

            CarryWithDepth();
            PinRoot();
            if (_isRising) {
                if (_age < _riseSeconds) {
                    PlaceOnPose();
                    return;
                }

                EndRise();
            }

            if (!IsHolding || _ship == null)
                return;

            Rigidbody tip = _tipLimb.Rigidbody;
            Vector3 grip = _ship.TransformPoint(_gripLocal);
            // Reached out, it takes hold once the grip comes within the chain's length and keeps it from then on; a
            // grip that never comes that close it only reaches for, until the server says it missed.
            if (!_isPinned && _rig.weight >= _pinAtReach && Vector3.Distance(_rootLimb.Rigidbody.position, grip) <= _reachMeters)
                _isPinned = true;

            if (_isPinned) {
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
            if (_ship != null)
                _ikTarget.position = _ship.TransformPoint(_gripLocal) + animatedPoseShift;
        }

        // The share of the straighten-sink-close times that fits in the time it has to be gone.
        private float GoneShare =>
            Mathf.Min(1f, _goneSeconds / (_sinkSeconds + _portalSeconds));

        // It rises and sinks as a whole: every segment moves up or down with the root, not only chasing it, so the
        // fast rise does not whip and wind it up and none is left hanging above the void when it closes.
        private void CarryWithDepth() {
            float moved = _belowMeters - _carriedBelowMeters;
            _carriedBelowMeters = _belowMeters;
            if (Mathf.Abs(moved) < 0.0001f)
                return;

            Vector3 delta = Vector3.down * moved;
            foreach (RagdollLimb limb in _body.Limbs) {
                if (limb != _rootLimb && !limb.Rigidbody.isKinematic)
                    limb.Rigidbody.position += delta;
            }
        }

        // Let go, it is reeled back into the void along its own curve, like a hose onto a reel: the segments turn
        // kinematic, the curve they stand on is kept, and each slides back along it (the one before it went that way)
        // and down into the hole below the root, faster and faster. Whatever its pose, all of it goes in through the
        // middle of the void, where the material presses it away.
        private void StartReel() {
            int count = _body.Limbs.Count;
            _reelPoints = new Vector3[count];
            _reelRotations = new Quaternion[count];
            _reelArc = new float[count];
            for (int i = 0; i < count; i++) {
                Rigidbody segment = _body.Limbs[i].Rigidbody;
                segment.isKinematic = true;
                _reelPoints[i] = segment.position;
                _reelRotations[i] = segment.rotation;
                _reelArc[i] = i == 0 ? 0f : _reelArc[i - 1] + Vector3.Distance(_reelPoints[i - 1], _reelPoints[i]);
            }

            _isReeling = count > 0;
        }

        private void PlaceOnReel() {
            int last = _reelPoints.Length - 1;
            float t = _goneSeconds > 0f ? Mathf.Clamp01(_releaseAge / (_sinkSeconds * GoneShare)) : 1f;
            float reeled = t * t * (_reelArc[last] + 0.5f);
            for (int i = 0; i <= last; i++) {
                float along = _reelArc[i] - reeled;
                Vector3 position;
                Quaternion rotation;
                if (along <= 0f) {
                    position = _reelPoints[0] + Vector3.down * -along;
                    rotation = _reelRotations[0];
                } else {
                    int k = 0;
                    while (k < last - 1 && _reelArc[k + 1] < along)
                        k++;

                    float span = _reelArc[k + 1] - _reelArc[k];
                    float share = span > 0.0001f ? Mathf.Clamp01((along - _reelArc[k]) / span) : 0f;
                    position = Vector3.Lerp(_reelPoints[k], _reelPoints[k + 1], share);
                    rotation = Quaternion.Slerp(_reelRotations[k], _reelRotations[k + 1], share);
                }

                Rigidbody segment = _body.Limbs[i].Rigidbody;
                segment.position = position;
                segment.rotation = rotation;
                _body.Limbs[i].transform.SetPositionAndRotation(position, rotation);
            }
        }

        // Rising out of the void the segments do not chase the animated pose (they lag behind the fast rise and the
        // Appear twist, hit their joint limits and unwind for seconds after): they stand exactly in it, kinematic, each
        // on its parent at its bind offset turned by the pose. Risen, physics takes them from there.
        private void StartRise() {
            _isRising = true;
            foreach (RagdollLimb limb in _body.Limbs)
                limb.Rigidbody.isKinematic = true;
        }

        private void EndRise() {
            if (!_isRising)
                return;

            _isRising = false;
            foreach (RagdollLimb limb in _body.Limbs) {
                if (limb == _rootLimb)
                    continue;

                limb.Rigidbody.isKinematic = false;
                limb.Rigidbody.linearVelocity = Vector3.zero;
                limb.Rigidbody.angularVelocity = Vector3.zero;
            }
        }

        private void PlaceOnPose() {
            for (int i = 0; i < _body.Limbs.Count; i++) {
                RagdollLimb limb = _body.Limbs[i];
                RagdollLimb parent = limb.Parent;
                if (limb == _rootLimb || parent == null)
                    continue;

                Quaternion inParent = limb.HasTarget ? limb.Target.RotationInParent : limb.BindRotationInParent;
                Quaternion rotation = parent.Rigidbody.rotation * inParent;
                Vector3 position = parent.Rigidbody.position + parent.Rigidbody.rotation * Vector3.Scale(_bindLocalPositions[i], parent.transform.lossyScale);
                limb.Rigidbody.position = position;
                limb.Rigidbody.rotation = rotation;
                limb.transform.SetPositionAndRotation(position, rotation);
            }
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

        // The hand that slapped is near the aim point minus the offset. The segment nearest to it is knocked away like a
        // slapped head (the hand's velocity scaled, at least a minimum, at most a maximum), its neighbours get a fading
        // share, so the body bends around the hit and the pose drive brings it back.
        // Slapped goes first: a slap that makes it let go frees the pinned tip before the push.
        private void OnHit(TargetHit hit) {
            Slapped?.Invoke(this);
            Vector3 hand = _target.AimPoint.position - hit.LimbToAimPoint;
            int nearest = -1;
            float best = float.MaxValue;
            for (int i = 0; i < _body.Limbs.Count; i++) {
                float distance = (_body.Limbs[i].Rigidbody.position - hand).sqrMagnitude;
                if (distance < best) {
                    best = distance;
                    nearest = i;
                }
            }

            if (nearest >= 0) {
                Vector3 push = Vector3.ClampMagnitude(SlapVelocity(hit.LimbVelocity, _body.Limbs[nearest].Rigidbody.position - hand), _maxSlapSpeed);
                PushSegment(nearest, push);
                float share = 1f;
                for (int step = 1; step <= _slapSpreadSegments; step++) {
                    share *= _slapSpread;
                    PushSegment(nearest - step, push * share);
                    PushSegment(nearest + step, push * share);
                }
            }
        }

        private Vector3 SlapVelocity(Vector3 handVelocity, Vector3 handToSegment) {
            Vector3 velocity = handVelocity * _slapSpeedScale;
            if (velocity.magnitude >= _minSlapSpeed)
                return velocity;

            Vector3 direction = velocity.sqrMagnitude > 0.0001f ? velocity : handToSegment;
            return direction.sqrMagnitude > 0.0001f ? direction.normalized * _minSlapSpeed : Vector3.zero;
        }

        private void PushSegment(int index, Vector3 velocity) {
            if (index < 0 || index >= _body.Limbs.Count)
                return;

            Rigidbody segment = _body.Limbs[index].Rigidbody;
            if (!segment.isKinematic)
                segment.AddForce(velocity, ForceMode.VelocityChange);
        }
    }
}
