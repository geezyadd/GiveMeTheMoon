using Features.DioramaModule.Level;
using UnityEngine;
using UnityEngine.Rendering;

namespace Features.DioramaModule.Claw {
    // A giant toy in the heap: it stands on its origin. Only the claw moves it. It is solid only while it lies, so it
    // pushes nobody around on its way.
    public sealed class DioramaClawToy : MonoBehaviour {
        private const float SIDE_SHARE_PER_SECOND = 12f;
        // While the fingers close it comes to the claw's middle; from then on it does not move in the claw at all.
        private const float CENTRE_SECONDS = 0.3f;

        [SerializeField] private Rigidbody _body;
        [SerializeField] private Collider[] _solids;
        [Tooltip("The box it takes up in the heap.")]
        [SerializeField] private Vector3 _size = Vector3.one * 3f;
        [Tooltip("What is seen of it: squashed by a landing.")]
        [SerializeField] private Transform _look;
        [SerializeField] private Renderer[] _renderers;
        [SerializeField, Min(1f)] private float _gravity = 26f;

        private readonly DioramaBounce _bounce = new();
        private Vector3 _place;
        private float _fallSpeed;
        private Vector3 _heldOffset;
        private float _heldSeconds;
        private bool _isHeld;

        public Vector2 HalfSize => new(_size.x * 0.5f, _size.z * 0.5f);
        public float Height => _size.y;
        public Transform Look => _look;

        private void Update() =>
            _look.localScale = _bounce.Step(Time.deltaTime);

        // At once. In its parent's axes, like the two below.
        public void Place(Vector3 place) {
            _place = place;
            _isHeld = false;
            SetShadow(true);
            _fallSpeed = 0f;
            transform.localPosition = place;
            _body.position = transform.position;
            SetSolid(true);
        }

        public void StepHeld(Vector3 place, float deltaTime) {
            if (_isHeld == false) {
                _isHeld = true;
                SetShadow(false);
                _heldSeconds = 0f;
                _heldOffset = _place - place;
            }

            SetSolid(false);
            _fallSpeed = 0f;
            _heldSeconds += deltaTime;
            Move(place + _heldOffset * (1f - Mathf.SmoothStep(0f, 1f, _heldSeconds / CENTRE_SECONDS)));
        }

        public void StepFree(Vector3 place, float deltaTime) {
            if (_isHeld) {
                _isHeld = false;
                SetShadow(true);
            }

            if (_place == place) {
                SetSolid(true);
                return;
            }

            SetSolid(false);
            _fallSpeed += _gravity * deltaTime;
            float height = Mathf.Max(place.y, _place.y - _fallSpeed * deltaTime);
            Vector3 next = Vector3.Lerp(_place, place, 1f - Mathf.Exp(-SIDE_SHARE_PER_SECOND * deltaTime));
            next.y = height;
            if (height <= place.y && (next - place).sqrMagnitude < 0.0004f) {
                next = place;
                _fallSpeed = 0f;
                _bounce.Kick();
            }

            Move(next);
        }

        // In the claw it throws none: the shadow on the wall would tell the watcher how deep it hangs.
        private void SetShadow(bool isThrown) {
            foreach (Renderer part in _renderers)
                part.shadowCastingMode = isThrown ? ShadowCastingMode.On : ShadowCastingMode.Off;
        }

        private void SetSolid(bool isSolid) {
            if (_solids[0].enabled == isSolid)
                return;

            foreach (Collider solid in _solids)
                solid.enabled = isSolid;
        }

        private void Move(Vector3 place) {
            _place = place;
            _body.MovePosition(transform.parent.TransformPoint(place));
        }
    }
}
