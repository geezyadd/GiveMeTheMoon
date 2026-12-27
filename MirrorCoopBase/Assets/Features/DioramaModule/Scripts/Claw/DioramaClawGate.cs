using UnityEngine;

namespace Features.DioramaModule.Claw {
    // The bars round the shelf: down only while the claw holds a runner, so nobody gets to the prize over the toys.
    public sealed class DioramaClawGate : MonoBehaviour {
        [Tooltip("As high as the machine, unlike the bars that are seen.")]
        [SerializeField] private Collider[] _solids;
        [SerializeField] private Transform _bars;
        [Tooltip("How far the bars sink into the tower.")]
        [SerializeField, Min(0.1f)] private float _sinkDepth = 3f;
        [SerializeField, Min(0.1f)] private float _speed = 9f;

        private bool _isOpen;

        private void Update() {
            Vector3 place = _bars.localPosition;
            place.y = Mathf.MoveTowards(place.y, _isOpen ? -_sinkDepth : 0f, _speed * Time.deltaTime);
            _bars.localPosition = place;
        }

        // Every physics step.
        public void Step(bool isOpen) {
            _isOpen = isOpen;
            foreach (Collider solid in _solids)
                solid.enabled = isOpen == false;
        }
    }
}
