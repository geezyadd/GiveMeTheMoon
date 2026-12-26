using UnityEngine;

namespace Features.PlaneModule {
    // The rockets hanging under the wings. They leave in turn, left and right; the place of the launched one is empty for a
    // moment, then the next rocket hangs there.
    public sealed class PlaneRocketRack : MonoBehaviour {
        [Tooltip("The hanging rockets in the order they leave. A rocket starts where its one hangs.")]
        [SerializeField] private Transform[] _rockets;
        [Tooltip("The place of a launched rocket is empty this long, seconds. Shorter than two launches, so there is always one to launch.")]
        [SerializeField, Min(0f)] private float _emptySeconds = 0.6f;

        private float[] _emptyLeft;

        private void Awake() =>
            _emptyLeft = new float[_rockets.Length];

        private void Update() {
            for (int i = 0; i < _rockets.Length; i++) {
                if (_emptyLeft[i] <= 0f)
                    continue;

                _emptyLeft[i] -= Time.deltaTime;
                if (_emptyLeft[i] <= 0f)
                    _rockets[i].gameObject.SetActive(true);
            }
        }

        public Vector3 GetOrigin(int shot) =>
            _rockets[shot % _rockets.Length].position;

        public void Launch(int shot) {
            int index = shot % _rockets.Length;
            _rockets[index].gameObject.SetActive(false);
            _emptyLeft[index] = _emptySeconds;
        }
    }
}
