using System;
using UnityEngine;

namespace Features.PlayerAnimationModule.Eyes {
    // The eyelids change their pose now and then (wide open, squinting, half shut ...) and the top lids blink.
    // Only the look: nothing goes over the network, so every peer picks its own poses for every body it shows. Runs
    // late in the frame, after the animation and the ragdoll placed the head, and sets every lid from its rest turn.
    [DefaultExecutionOrder(100)]
    public sealed class EyelidExpressions : MonoBehaviour {
        [Tooltip("The bones that move the lids over the top of the eyes. On Hero they are named LeftLowerEyelid and RightLowerEyelid.")]
        [SerializeField] private Transform[] _topLids = Array.Empty<Transform>();
        [Tooltip("The bones that move the lids under the eyes. On Hero they are named LeftUpperEyelid and RightUpperEyelid.")]
        [SerializeField] private Transform[] _bottomLids = Array.Empty<Transform>();
        [Tooltip("The character's facing in its saved pose (the humanoid's root): its right is the lids' turn axis.")]
        [SerializeField] private Transform _facing;
        [SerializeField] private EyelidPose[] _poses = {
            new("Wide open", -25f, 0f),
            new("Squint", 0f, 55f),
            new("Top lids to the pupil", 6f, 0f),
            new("Bottom lids up", -10f, 55f)
        };
        [Tooltip("A pose is held this long at least, s.")]
        [SerializeField, Min(0f)] private float _minHoldSeconds = 3f;
        [Tooltip("A pose is held this long at most, s.")]
        [SerializeField, Min(0f)] private float _maxHoldSeconds = 7f;
        [Tooltip("The lids move from one pose to the next in this time, s.")]
        [SerializeField, Min(0f)] private float _changeSeconds = 0.25f;

        [Header("Blink")]
        [Tooltip("The top lid's turn when shut, degrees.")]
        [SerializeField] private float _shutTop = 50f;
        [Tooltip("The time between blinks is picked between these, s.")]
        [SerializeField, Min(0f)] private float _minBlinkInterval = 2f;
        [SerializeField, Min(0f)] private float _maxBlinkInterval = 6f;
        [SerializeField, Min(0f)] private float _blinkCloseSeconds = 0.06f;
        [SerializeField, Min(0f)] private float _blinkHoldSeconds = 0.04f;
        [SerializeField, Min(0f)] private float _blinkOpenSeconds = 0.1f;

        private Lid[] _lids = Array.Empty<Lid>();
        private bool _ready;
        private int _poseIndex = -1;
        private EyelidPose _from;
        private float _changeElapsed;
        private float _holdLeft;
        private float _blinkElapsed = -1f;
        private float _nextBlinkIn;

        private void Awake() =>
            CaptureRest();

        private void OnEnable() {
            _poseIndex = -1;
            _holdLeft = 0f;
            _blinkElapsed = -1f;
            _nextBlinkIn = UnityEngine.Random.Range(_minBlinkInterval, _maxBlinkInterval);
        }

        private void OnDisable() {
            if (_ready == false)
                return;

            foreach (Lid lid in _lids)
                lid.Bone.localRotation = lid.RestLocal;
        }

        private void LateUpdate() {
            if (_ready == false || _poses.Length == 0)
                return;

            float deltaTime = Time.deltaTime;
            EyelidPose pose = StepPose(deltaTime);
            float blink = StepBlink(deltaTime);
            pose.Top = Mathf.Lerp(pose.Top, _shutTop, blink);
            Apply(pose);
        }

        private EyelidPose StepPose(float deltaTime) {
            _holdLeft -= deltaTime;
            if (_poseIndex < 0 || _holdLeft <= 0f) {
                _from = _poseIndex < 0 ? new EyelidPose() : Current();
                _poseIndex = EyelidRule.PickNext(_poseIndex, _poses.Length, UnityEngine.Random.value);
                _changeElapsed = 0f;
                _holdLeft = UnityEngine.Random.Range(_minHoldSeconds, _maxHoldSeconds);
            }

            _changeElapsed += deltaTime;
            return Current();
        }

        // The pose shown now: on its way from the last one to the picked one.
        private EyelidPose Current() {
            float t = _changeSeconds <= 0f ? 1f : Mathf.Clamp01(_changeElapsed / _changeSeconds);
            return EyelidPose.Lerp(_from, _poses[_poseIndex], Mathf.SmoothStep(0f, 1f, t));
        }

        private float StepBlink(float deltaTime) {
            if (_blinkElapsed < 0f) {
                _nextBlinkIn -= deltaTime;
                if (_nextBlinkIn > 0f)
                    return 0f;

                _blinkElapsed = 0f;
            }

            _blinkElapsed += deltaTime;
            if (EyelidRule.BlinkOver(_blinkElapsed, _blinkCloseSeconds, _blinkHoldSeconds, _blinkOpenSeconds)) {
                _blinkElapsed = -1f;
                _nextBlinkIn = UnityEngine.Random.Range(_minBlinkInterval, _maxBlinkInterval);
                return 0f;
            }

            return EyelidRule.BlinkWeight(_blinkElapsed, _blinkCloseSeconds, _blinkHoldSeconds, _blinkOpenSeconds);
        }

        private void Apply(EyelidPose pose) {
            foreach (Lid lid in _lids) {
                Quaternion turn = lid.IsTop
                    ? Quaternion.AngleAxis(pose.Top, lid.Right)
                    : Quaternion.AngleAxis(-pose.Bottom, lid.Right);
                lid.Bone.localRotation = turn * lid.RestLocal;
            }
        }

        // The lids' rest turns and their turn axis in their parent's (the head's) space, from the saved pose.
        private void CaptureRest() {
            if (_facing == null || _topLids.Length + _bottomLids.Length == 0) {
                Debug.LogError($"EyelidExpressions on {name}: no facing or no lids set.", this);
                return;
            }

            _lids = new Lid[_topLids.Length + _bottomLids.Length];
            for (int i = 0; i < _lids.Length; i++) {
                bool isTop = i < _topLids.Length;
                Transform bone = isTop ? _topLids[i] : _bottomLids[i - _topLids.Length];
                if (bone == null || bone.parent == null) {
                    Debug.LogError($"EyelidExpressions on {name}: lid {i} is missing or has no parent.", this);
                    return;
                }

                Vector3 right = Quaternion.Inverse(bone.parent.rotation) * _facing.right;
                _lids[i] = new Lid(bone, isTop, bone.localRotation, right);
            }

            _ready = true;
        }

        private readonly struct Lid {
            public readonly Transform Bone;
            public readonly bool IsTop;
            public readonly Quaternion RestLocal;
            public readonly Vector3 Right;

            public Lid(Transform bone, bool isTop, Quaternion restLocal, Vector3 right) {
                Bone = bone;
                IsTop = isTop;
                RestLocal = restLocal;
                Right = right;
            }
        }
    }
}
