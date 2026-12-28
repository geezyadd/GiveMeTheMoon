using UnityEngine;

namespace Features.PlaneModule {
    // The rockets hanging under the wings, as many as the pilot has bought. They leave in turn, left and right; the place of
    // the launched one is empty until the next rocket is loaded there.
    public sealed class PlaneRocketRack : MonoBehaviour {
        [Tooltip("The hanging rockets in the order they leave. A rocket starts where its one hangs.")]
        [SerializeField] private Transform[] _rockets;

        private float[] _emptyLeft;
        private bool[] _isGone;
        private int _mounted;
        private float _reloadSeconds;

        public bool HasRockets => IndexOf(0) >= 0;

        private void Awake() {
            _emptyLeft = new float[_rockets.Length];
            _isGone = new bool[_rockets.Length];
        }

        // Every peer, before the plane is seen.
        public void Mount(int count, float reloadSeconds) {
            _mounted = Mathf.Clamp(count, 0, _rockets.Length);
            _reloadSeconds = reloadSeconds;
            for (int i = 0; i < _rockets.Length; i++)
                _rockets[i].gameObject.SetActive(i < _mounted);
        }

        // The rocket this shot would launch hangs in its place.
        public bool IsLoaded(int shot) {
            int index = IndexOf(shot);
            return index >= 0 && _emptyLeft[index] <= 0f;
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
            _emptyLeft[index] = _reloadSeconds;
        }

        // Its wing is gone and takes the rocket along; the others are launched in its turn.
        public void Remove(Transform rocket) {
            int index = System.Array.IndexOf(_rockets, rocket);
            if (index >= 0)
                _isGone[index] = true;
        }

        // The rocket this shot is, or the next one still there; -1 with none left.
        private int IndexOf(int shot) {
            for (int i = 0; i < _mounted; i++) {
                int index = (shot + i) % _mounted;
                if (_isGone[index] == false)
                    return index;
            }

            return -1;
        }
    }
}
