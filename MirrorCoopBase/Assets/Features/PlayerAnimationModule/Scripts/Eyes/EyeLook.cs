using System;
using Features.TargetModule;
using UnityEngine;
using Zenject;

namespace Features.PlayerAnimationModule.Eyes {
    // Turns the eye bones toward the nearest LookAt target in front of the head (TargetModule), as if the character
    // looks at it; with none, the eyes go back to rest. Only the look: nothing goes over the network, every peer turns
    // the eyes of every body it shows from its own targets. Runs late in the frame, after the animation and the ragdoll
    // have placed the head, and sets each eye from its rest turn, so whatever the animation left on the bone is replaced.
    [DefaultExecutionOrder(100)]
    public sealed class EyeLook : MonoBehaviour {
        [Tooltip("The eye bones (the humanoid's LeftEye and RightEye).")]
        [SerializeField] private Transform[] _eyes = Array.Empty<Transform>();
        [Tooltip("The character's facing in its saved pose (the humanoid's root): its forward is where the eyes look at rest.")]
        [SerializeField] private Transform _facing;
        [Tooltip("This character's own target, never looked at.")]
        [SerializeField] private Target _own;
        [Tooltip("Targets farther than this from the eyes are not noticed, m.")]
        [SerializeField, Min(0f)] private float _maxDistance = 8f;
        [Tooltip("Targets more than this to either side of the head's forward are not noticed, degrees.")]
        [SerializeField, Range(0f, 180f)] private float _noticeAngle = 75f;
        [Tooltip("How far the eyes turn to the side at most, degrees.")]
        [SerializeField, Range(0f, 90f)] private float _maxYaw = 45f;
        [Tooltip("How far the eyes turn up at most, degrees. Small: the top lids cover half the eye, and pupils turned up hide under them.")]
        [SerializeField, Range(0f, 90f)] private float _maxPitchUp = 5f;
        [Tooltip("How far the eyes turn down at most, degrees.")]
        [SerializeField, Range(0f, 90f)] private float _maxPitchDown = 30f;
        [Tooltip("The eyes close most of the gap to a new aim in this time, s. 0: at once.")]
        [SerializeField, Min(0f)] private float _smoothingSeconds = 0.08f;

        private TargetRegistry _registry;
        private Quaternion[] _restLocal = Array.Empty<Quaternion>();
        // The rest look of each eye in its parent's (the head's) space.
        private Vector3[] _restForward = Array.Empty<Vector3>();
        private Vector3[] _restUp = Array.Empty<Vector3>();
        private Vector2[] _shownAim = Array.Empty<Vector2>();
        private bool _ready;

        public Target LookedAt { get; private set; }

        [Inject]
        private void Construct(TargetRegistry registry) =>
            _registry = registry;

        private void Awake() =>
            CaptureRest();

        private void OnDisable() {
            LookedAt = null;
            for (int i = 0; i < _shownAim.Length; i++)
                _shownAim[i] = Vector2.zero;

            ApplyAims();
        }

        private void LateUpdate() {
            if (_ready == false)
                return;

            LookedAt = PickTarget();
            float deltaTime = Time.deltaTime;
            for (int i = 0; i < _eyes.Length; i++) {
                Transform eye = _eyes[i];
                Vector2 wanted = Vector2.zero;
                if (LookedAt != null) {
                    Vector3 direction = Quaternion.Inverse(eye.parent.rotation) * (LookedAt.AimPoint.position - eye.position);
                    wanted = EyeAimRule.Aim(direction, _restForward[i], _restUp[i], _maxYaw, _maxPitchUp, _maxPitchDown);
                }

                _shownAim[i] = EyeAimRule.Step(_shownAim[i], wanted, _smoothingSeconds, deltaTime);
            }

            ApplyAims();
        }

        // The eyes' rest turns, taken from the saved pose before any animation moves the bones.
        private void CaptureRest() {
            if (_facing == null || _eyes.Length == 0) {
                Debug.LogError($"EyeLook on {name}: no facing or no eyes set.", this);
                return;
            }

            int count = _eyes.Length;
            _restLocal = new Quaternion[count];
            _restForward = new Vector3[count];
            _restUp = new Vector3[count];
            _shownAim = new Vector2[count];
            for (int i = 0; i < count; i++) {
                Transform eye = _eyes[i];
                if (eye == null || eye.parent == null) {
                    Debug.LogError($"EyeLook on {name}: eye {i} is missing or has no parent.", this);
                    return;
                }

                Quaternion toParent = Quaternion.Inverse(eye.parent.rotation);
                _restLocal[i] = eye.localRotation;
                _restForward[i] = toParent * _facing.forward;
                _restUp[i] = toParent * _facing.up;
            }

            _ready = true;
        }

        private Target PickTarget() {
            if (_registry == null)
                return null;

            Vector3 origin = Vector3.zero;
            foreach (Transform eye in _eyes)
                origin += eye.position;

            origin /= _eyes.Length;
            Vector3 headForward = _eyes[0].parent.rotation * _restForward[0];
            return _registry.PickNearest(TargetKind.LookAt, origin, headForward, _maxDistance, _noticeAngle, _own);
        }

        private void ApplyAims() {
            if (_ready == false)
                return;

            for (int i = 0; i < _eyes.Length; i++)
                _eyes[i].localRotation = EyeAimRule.Turn(_shownAim[i], _restForward[i], _restUp[i]) * _restLocal[i];
        }
    }
}
