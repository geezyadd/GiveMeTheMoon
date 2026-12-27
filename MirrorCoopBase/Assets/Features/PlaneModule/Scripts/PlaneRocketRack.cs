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
        private bool[] _isGone;

        public bool HasRockets => IndexOf(0) >= 0;

        private void Awake() {
            _emptyLeft = new float[_rockets.Length];
            _isGone = new bool[_rockets.Length];
        }

        private void Update() {
            for (int i = 0; i < _rockets.Length; i++) {
                if (_isGone[i] || _emptyLeft[i] <= 0f)
                    continue;

                _emptyLeft[i] -= Time.deltaTime;
                if (_emptyLeft[i] <= 0f)
                    _rockets[i].gameObject.SetActive(true);
            }
        }

        public Vector3 GetOrigin(int shot) =>
            _rockets[IndexOf(shot)].position;

        public void Launch(int shot) {
            int index = IndexOf(shot);
            if (index < 0)
                return;

            _rockets[index].gameObject.SetActive(false);
            _emptyLeft[index] = _emptySeconds;
        }

        // Its wing is gone and takes the rocket along; the others are launched in its turn.
        public void Remove(Transform rocket) {
            int index = System.Array.IndexOf(_rockets, rocket);
            if (index >= 0)
                _isGone[index] = true;
        }

        // The rocket this shot is, or the next one still there; -1 with none left.
        private int IndexOf(int shot) {
            for (int i = 0; i < _rockets.Length; i++) {
                int index = (shot + i) % _rockets.Length;
                if (_isGone[index] == false)
                    return index;
            }

            return -1;
        }
    }
}
