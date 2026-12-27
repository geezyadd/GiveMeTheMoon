using UnityEngine;

namespace Features.MenuSkitModule {
    // Keeps the television behind the menu alive: a slow sway and the shake of a hit, on top of its place or of what the
    // skit's timeline does with it. One for the standing television and the skits' ones, so a swap of them is not seen.
    // Before everything that looks at where the television is in this frame.
    [DefaultExecutionOrder(-100)]
    public sealed class MenuTelevisionMotion : MonoBehaviour {
        [Tooltip("How far it sways, metres.")]
        [SerializeField] private Vector3 _swayDistance = new Vector3(0.035f, 0.03f, 0f);
        [Tooltip("How far it sways, degrees.")]
        [SerializeField] private Vector3 _swayDegrees = new Vector3(2f, 3.5f, 2.5f);
        [SerializeField] private TelevisionWobble _wobble = new TelevisionWobble();

        private Transform _television;
        private bool _isMoved;
        private Vector3 _place;
        private Quaternion _facing;
        private Vector3 _size;

        public Transform Television => _television;

        // Another television takes over in the middle of whatever the last one was doing.
        public void Take(Transform television) {
            PutBack();
            _television = television;
        }

        // Point: in the television's own space.
        public void Hit(Vector3 point) =>
            _wobble.Hit(point, Random.value < 0.5f ? -1f : 1f);

        private void Update() =>
            PutBack();

        private void LateUpdate() {
            _wobble.Advance(Time.deltaTime);
            if (_television == null)
                return;

            _television.GetLocalPositionAndRotation(out _place, out _facing);
            _size = _television.localScale;
            _isMoved = true;

            float time = Time.time;
            Vector3 sway = new Vector3(Mathf.Sin(time * 1.1f), Mathf.Sin(time * 1.7f), 0f);
            Vector3 degrees = new Vector3(Mathf.Sin(time * 1.3f), Mathf.Sin(time * 0.8f + 1f), Mathf.Sin(time * 1.05f));
            _television.SetLocalPositionAndRotation(
                _place + Vector3.Scale(sway, _swayDistance) + _facing * Vector3.back * _wobble.Back,
                _facing * Quaternion.Euler(Vector3.Scale(degrees, _swayDegrees) + _wobble.Degrees));
            _television.localScale = _size * (1f + _wobble.Size);
        }

        private void PutBack() {
            if (_isMoved && _television != null) {
                _television.SetLocalPositionAndRotation(_place, _facing);
                _television.localScale = _size;
            }

            _isMoved = false;
        }
    }
}
