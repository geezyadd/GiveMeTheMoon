using System;
using System.Collections.Generic;
using Features.ActiveRagdollModule;
using Features.ExplosionModule.Contracts;
using Features.TargetModule;
using Mirror;
using UnityEngine;
using UnityEngine.Animations.Rigging;
using Zenject;

namespace Features.TentacleModule.Scripts.View {
    // The base of every tentacle kind (PLACEHOLDER art), as a peer shows it: an active ragdoll, a chain of physical
    // segments that chase the animated pose (Appear, then the chain IK reaching for the grip). What it reaches for and
    // what it does with it is the kind's own component next to it (TentacleAnchorGrip holds a point on the ship,
    // TentacleGrabberHand catches a player); a new kind is a prefab variant of the base with its own component. Its first
    // segment is pinned to the root point, fixed in the world (only a floating-origin shift moves it); its tip is pulled
    // onto the grip and, when the kind asks for it (PinsTipOnGrip), pinned there exactly once it has reached it. The
    // segments are solid (players
    // bump into them and push them), are the weapon targets (a shot striking one is told on every peer that fires or
    // replays it: Shot) and the parts of its slap Target: a slap anywhere on it counts and knocks the touched segment away.
    // An explosion's wave reaches it at its segment nearest the blast, on every peer (an explosion receiver while it
    // holds): its segments are thrown by a share of the wave and Exploded tells how hard the wave hit it there. A jerk snaps its root back for a moment; when it lets go it is
    // reeled back into the void along its own curve and stops colliding. No gravity: it floats in the void. It unreels out of the
    // void on the root point, tip first, and is reeled back into it; its material (Tentacle/Portal Lit) presses
    // whatever is below the void flat onto it, and the void opens as it comes out and closes after it has gone in.
    [DefaultExecutionOrder(-200)]
    public sealed class TentacleBody : MonoBehaviour, IExplosionReceiver, IExplosionReachPoint {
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
        [Tooltip("Seconds it takes to unreel out of the void, tip first, along the pose it reaches for the grip with.")]
        [SerializeField, Min(0.01f)] private float _riseSeconds = 0.5f;
        [Tooltip("Seconds it takes, when it lets go, to be reeled back into the void along its own curve.")]
        [SerializeField, Min(0.01f)] private float _sinkSeconds = 0.6f;
        [Tooltip("Out and holding, how far below the void, metres, what is below is pressed flat: its thick base bending over the void stays round. Coming out and going in the press is on the void.")]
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
        [Tooltip("Sticking the tip to a grip, its velocity is at most this, m/s.")]
        [SerializeField, Min(1f)] private float _maxStickSpeed = 80f;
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
        [Tooltip("An explosion throws every segment by this share of the wave's velocity change at it.")]
        [SerializeField, Range(0f, 1f)] private float _explosionPushShare = 0.5f;

        private RagdollLimb _rootLimb;
        private RagdollLimb _tipLimb;
        private Vector3 _rootLimbLocalPosition;
        private Quaternion _rootLimbLocalRotation;
        private Transform _gripSpace;
        private bool _hasGrip;
        private Vector3 _rootWorld;
        private Vector3 _gripLocal;
        private Vector3 _jerkAway;
        private float _age;
        private float _grabSeconds = 1f;
        private float _jerkAge = float.MaxValue;
        private float _releaseAge = -1f;
        private float _releaseWeight;
        private float _goneSeconds;
        private Vector3 _anchorEffectScale = Vector3.one;
        private Renderer[] _renderers = Array.Empty<Renderer>();
        private MaterialPropertyBlock _portalBlock;
        private Vector3[] _posePoints = Array.Empty<Vector3>();
        private Quaternion[] _poseRotations = Array.Empty<Quaternion>();
        private float[] _poseArc = Array.Empty<float>();
        private bool _isRising;
        private bool _isReeling;
        private Vector3[] _reelPoints = Array.Empty<Vector3>();
        private Quaternion[] _reelRotations = Array.Empty<Quaternion>();
        private float[] _reelArc = Array.Empty<float>();
        private Vector3[] _bindLocalPositions = Array.Empty<Vector3>();
        private float _reachMeters;
        private bool _isPinned;
        private IExplosionReceiverRegistry _explosionRegistry;
        private bool _isExplosionReceiver;
        private Rigidbody[] _parts = Array.Empty<Rigidbody>();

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
        // Out of the void (unreeled) and holding: physics has the segments.
        public bool IsOut => IsHolding && !_isRising;
        // The tip sits exactly on the grip once it has reached it (the anchor); otherwise it is only pulled onto it.
        public bool PinsTipOnGrip { get; set; }
        // The tip is driven onto the grip every step by its velocity (reaches it in one step unless the chain holds it
        // back), not pinned: the joints keep their limits, so a fast moving grip does not wind the segments up (a
        // carried player it sticks to).
        public bool SticksTipToGrip { get; set; }
        // How much harder than usual the tip is pulled onto the grip (a grabber's swing: the tip keeps up with a fast
        // moving grip instead of trailing it).
        public float GripPullScale { get; set; } = 1f;
        public Vector3 TipPosition => _tipLimb != null ? _tipLimb.Rigidbody.position : transform.position;
        public Vector3 TipVelocity => _tipLimb != null && !_tipLimb.Rigidbody.isKinematic ? _tipLimb.Rigidbody.linearVelocity : Vector3.zero;
        public Vector3 RootPosition => _rootWorld;
        // The IK's reach toward the grip, 0..1.
        public float Reach => _rig.weight;

        // A slap landed on it on this peer.
        public event Action<TentacleBody> Slapped;
        // A weapon's shot struck it on this peer (the shooter's own or a replayed one).
        public event Action<TentacleBody> Shot;
        // An explosion's wave reached it on this peer.
        public event Action<TentacleBody, ExplosionHit> Exploded;

        public Vector3 Center => TipPosition;
        public IReadOnlyList<Rigidbody> Parts => _parts;

        [Inject]
        private void Construct(IExplosionReceiverRegistry explosionRegistry) =>
            _explosionRegistry = explosionRegistry;

        private void Awake() {
            if (_target != null)
                _target.Hit += OnHit;

            if (_sampler != null)
                _sampler.RigEvaluating += OnRigEvaluating;

            foreach (TentacleHitbox hitbox in _hitboxes)
                hitbox.Struck += OnStruck;

            if (_body.Limbs.Count == 0)
                return;

            _rootLimb = _body.Root;
            _tipLimb = _body.Limbs[_body.Limbs.Count - 1];
            _rootLimbLocalPosition = transform.InverseTransformPoint(_rootLimb.transform.position);
            _rootLimbLocalRotation = Quaternion.Inverse(transform.rotation) * _rootLimb.transform.rotation;
            foreach (RagdollLimb limb in _body.Limbs)
                limb.Rigidbody.useGravity = false;

            _rootLimb.Rigidbody.isKinematic = true;
            _parts = new Rigidbody[_body.Limbs.Count];
            for (int i = 0; i < _parts.Length; i++)
                _parts[i] = _body.Limbs[i].Rigidbody;

            _bindLocalPositions = new Vector3[_body.Limbs.Count];
            for (int i = 0; i < _body.Limbs.Count; i++)
                _bindLocalPositions[i] = _body.Limbs[i].transform.localPosition;
            if (_anchorEffect != null)
                _anchorEffectScale = _anchorEffect.localScale;

            _renderers = GetComponentsInChildren<SkinnedMeshRenderer>(true);
            // The skin's bounds follow the bones every frame: the stored ones are the bind pose around the root, so with
            // the chain reached out and only its tip in view the camera culled the whole tentacle.
            foreach (SkinnedMeshRenderer skin in _renderers)
                skin.updateWhenOffscreen = true;
            _portalBlock = new MaterialPropertyBlock();
        }

        private void OnDestroy() {
            if (_target != null)
                _target.Hit -= OnHit;

            if (_sampler != null)
                _sampler.RigEvaluating -= OnRigEvaluating;

            foreach (TentacleHitbox hitbox in _hitboxes)
                hitbox.Struck -= OnStruck;

            SetExplosionReceiver(false);
        }

        // Comes out of the void at rootWorld, facing rootRotation, and reaches for the grip: gripLocal in gripSpace's
        // space, or a world point when gripSpace is null.
        public void Show(int id, ulong targetId, Transform gripSpace, Vector3 gripLocal, Vector3 rootWorld, Quaternion rootRotation, float grabSeconds) {
            Id = id;
            _grabSeconds = Mathf.Max(0.05f, grabSeconds);
            _rootWorld = rootWorld;
            SetGrip(gripSpace, gripLocal);
            transform.SetPositionAndRotation(rootWorld, rootRotation);
            if (_anchorEffect != null)
                _anchorEffect.rotation = FLAT_EFFECT_ROTATION;
            _ikTarget.position = Grip;
            _ikTarget.rotation = transform.rotation;
            _jerkAway = rootRotation * Vector3.back;
            _rig.weight = 0f;
            PlaceSegments();
            _reachMeters = ReachMeters;
            StartRise();
            PinRoot();
            PlaceUnreeling();
            ApplyDepth();
            foreach (TentacleHitbox hitbox in _hitboxes)
                hitbox.Arm(targetId);

            if (_target != null)
                _target.enabled = true;

            SetExplosionReceiver(true);
            _animator.SetFloat(SIDE_PARAMETER, 1f);
            PlayOnAppearLayer(APPEAR_STATE);
        }

        // A new grip to reach for: gripLocal in gripSpace's space, or a world point when gripSpace is null. A pinned tip
        // lets go of the old one and takes the new one once it has reached it.
        public void SetGrip(Transform gripSpace, Vector3 gripLocal) {
            _gripSpace = gripSpace;
            _gripLocal = gripLocal;
            _hasGrip = true;
            if (_isPinned && _tipLimb != null && IsOut)
                _tipLimb.Rigidbody.isKinematic = false;

            _isPinned = false;
        }

        // Moves a world grip without letting a pinned tip go: the tip follows it (a carried body it sticks to).
        public void MoveGrip(Vector3 world) {
            _gripSpace = null;
            _gripLocal = world;
            _hasGrip = true;
        }

        public Vector3 Grip =>
            _gripSpace != null ? _gripSpace.TransformPoint(_gripLocal) : _gripLocal;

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

            SetExplosionReceiver(false);
        }

        public Vector3 NearestPointTo(Vector3 center) {
            Vector3 nearest = transform.position;
            float best = float.MaxValue;
            foreach (Rigidbody part in _parts) {
                float distance = (part.position - center).sqrMagnitude;
                if (distance < best) {
                    best = distance;
                    nearest = part.position;
                }
            }

            return nearest;
        }

        public void ReceiveExplosion(ExplosionHit hit) {
            if (!IsHolding)
                return;

            foreach (Rigidbody part in _parts) {
                if (!part.isKinematic)
                    part.AddForce(hit.VelocityAt(part.worldCenterOfMass) * _explosionPushShare, ForceMode.VelocityChange);
            }

            Exploded?.Invoke(this, hit);
        }

        private void SetExplosionReceiver(bool isReceiver) {
            if (_explosionRegistry == null || _isExplosionReceiver == isReceiver)
                return;

            _isExplosionReceiver = isReceiver;
            if (isReceiver)
                _explosionRegistry.Add(this);
            else
                _explosionRegistry.Remove(this);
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


        // The void sits on the root point (snapped back by a jerk) and the root stays on it; the tentacle unreels out of it
        // and is reeled back into it (FixedUpdate), and its material presses whatever is below the void flat onto it.
        // The void opens as it comes out and closes after it has gone in.
        private void ApplyDepth() {
            float snap = _jerkAge < _jerkSeconds ? Mathf.Sin(Mathf.Clamp01(_jerkAge / _jerkSeconds) * Mathf.PI) : 0f;
            Vector3 hole = _rootWorld + _jerkAway * (_jerkMeters * snap);
            float open;
            if (IsHolding) {
                open = Mathf.Clamp01(_age / _portalSeconds);
            } else {
                // Reeled in (FixedUpdate), then the void closes: squeezed to fit when it has less time than that.
                float share = GoneShare;
                float closeStart = _sinkSeconds * share;
                open = _goneSeconds > 0f ? 1f - Mathf.Clamp01((_releaseAge - closeStart) / (_portalSeconds * share)) : 0f;
            }

            transform.position = hole;
            if (_anchorEffect != null) {
                _anchorEffect.position = hole;
                _anchorEffect.localScale = _anchorEffectScale * Mathf.SmoothStep(0f, 1f, open);
            }

            // Gone into the closed void: nothing of it shows any more.
            bool isShown = IsHolding || open > 0f;
            float pressY = IsHolding && !_isRising ? hole.y - _pressBelowMeters : hole.y;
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

            PinRoot();
            if (_isRising) {
                if (_age < _riseSeconds) {
                    PlaceUnreeling();
                    return;
                }

                EndRise();
            }

            if (!IsHolding || !_hasGrip)
                return;

            Rigidbody tip = _tipLimb.Rigidbody;
            Vector3 grip = Grip;
            // Reached out, it takes hold once the grip comes within the chain's length and keeps it from then on; a
            // grip that never comes that close it only reaches for, until the server says it missed.
            if (PinsTipOnGrip && !_isPinned && _rig.weight >= _pinAtReach && Vector3.Distance(_rootLimb.Rigidbody.position, grip) <= _reachMeters)
                _isPinned = true;

            if (_isPinned) {
                PinTip(tip, grip);
                return;
            }

            if (SticksTipToGrip && _rig.weight >= _pinAtReach) {
                tip.linearVelocity = Vector3.ClampMagnitude((grip - tip.position) / Time.fixedDeltaTime, _maxStickSpeed);
                return;
            }

            float pull = _gripPull * GripPullScale * Mathf.Clamp01(_rig.weight);
            if (pull > 0f)
                _tipLimb.AddAcceleration((grip - tip.position) * pull - tip.linearVelocity * (_gripDamping * Mathf.Sqrt(GripPullScale)));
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
            if (_hasGrip)
                _ikTarget.position = Grip + animatedPoseShift;
        }

        // The share of the straighten-sink-close times that fits in the time it has to be gone.
        private float GoneShare =>
            Mathf.Min(1f, _goneSeconds / (_sinkSeconds + _portalSeconds));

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
            for (int i = 0; i <= last; i++)
                PlaceOnCurve(_body.Limbs[i], _reelPoints, _reelRotations, _reelArc, _reelArc[i] - reeled);
        }

        // Coming out of the void it is unreeled, tip first, like a hose off a reel: the segments are kinematic and do not
        // chase the animated pose (they would lag behind and wind up against their joint limits); the pose it reaches
        // the grip with (each segment on its parent at its bind offset, turned by the pose) is the curve, and the chain
        // slides out along it from the hole below the root, fast first, slowing down. Out, physics takes them.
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

        private void PlaceUnreeling() {
            int count = _body.Limbs.Count;
            if (_posePoints.Length != count) {
                _posePoints = new Vector3[count];
                _poseRotations = new Quaternion[count];
                _poseArc = new float[count];
            }

            for (int i = 0; i < count; i++) {
                RagdollLimb limb = _body.Limbs[i];
                RagdollLimb parent = limb.Parent;
                if (limb == _rootLimb || parent == null || i == 0) {
                    _posePoints[i] = limb.Rigidbody.position;
                    _poseRotations[i] = limb.Rigidbody.rotation;
                    _poseArc[i] = 0f;
                    continue;
                }

                int up = LimbIndex(parent, i);
                Quaternion inParent = limb.HasTarget ? limb.Target.RotationInParent : limb.BindRotationInParent;
                _poseRotations[i] = _poseRotations[up] * inParent;
                _posePoints[i] = _posePoints[up] + _poseRotations[up] * Vector3.Scale(_bindLocalPositions[i], parent.transform.lossyScale);
                _poseArc[i] = _poseArc[i - 1] + Vector3.Distance(_posePoints[i - 1], _posePoints[i]);
            }

            float t = Mathf.Clamp01(_age / _riseSeconds);
            float total = _poseArc[count - 1];
            float unreeled = (1f - (1f - t) * (1f - t)) * total;
            for (int i = 1; i < count; i++)
                PlaceOnCurve(_body.Limbs[i], _posePoints, _poseRotations, _poseArc, _poseArc[i] - total + unreeled);
        }

        // The parent's index: searched back from the child (the limbs run from the root to the tip).
        private int LimbIndex(RagdollLimb limb, int before) {
            for (int i = before - 1; i >= 0; i--) {
                if (_body.Limbs[i] == limb)
                    return i;
            }

            return 0;
        }

        // On a kept curve (points with their turns and arc lengths from the root): a segment this far along it, or, past
        // its start, that far down into the hole below the root.
        private static void PlaceOnCurve(RagdollLimb limb, Vector3[] points, Quaternion[] rotations, float[] arc, float along) {
            int last = points.Length - 1;
            Vector3 position;
            Quaternion rotation;
            if (along <= 0f || last < 1) {
                position = points[0] + Vector3.down * -along;
                rotation = rotations[0];
            } else {
                int k = 0;
                while (k < last - 1 && arc[k + 1] < along)
                    k++;

                float span = arc[k + 1] - arc[k];
                float share = span > 0.0001f ? Mathf.Clamp01((along - arc[k]) / span) : 0f;
                position = Vector3.Lerp(points[k], points[k + 1], share);
                rotation = Quaternion.Slerp(rotations[k], rotations[k + 1], share);
            }

            limb.Rigidbody.position = position;
            limb.Rigidbody.rotation = rotation;
            limb.transform.SetPositionAndRotation(position, rotation);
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

        // What it holds on to (the ship's hull, deck and fixed parts) would fight the grip. Only the holder's own colliders:
        // players, items and anything else with its own network identity on it still bump into it.
        public void IgnoreHolderColliders(Transform holder) {
            NetworkIdentity holderIdentity = holder.GetComponentInParent<NetworkIdentity>();
            foreach (Collider holderCollider in holder.GetComponentsInChildren<Collider>(true)) {
                if (holderCollider.isTrigger || holderCollider.transform.IsChildOf(transform))
                    continue;

                if (holderCollider.GetComponentInParent<NetworkIdentity>() != holderIdentity || holderCollider.GetComponentInParent<RagdollLimb>() != null)
                    continue;

                _body.IgnoreCollisionsWith(holderCollider, true);
            }
        }

        // A body it carries (a caught player): their colliders stop fighting each other while it holds, and collide
        // again once let go.
        public void IgnoreParts(IReadOnlyList<Rigidbody> parts, bool ignore) {
            foreach (Rigidbody part in parts) {
                if (part == null)
                    continue;

                foreach (Collider partCollider in part.GetComponents<Collider>()) {
                    if (!partCollider.isTrigger)
                        _body.IgnoreCollisionsWith(partCollider, ignore);
                }
            }
        }

        private void OnStruck() =>
            Shot?.Invoke(this);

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
