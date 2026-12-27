using UnityEngine;

namespace Features.DioramaModule.Claw {
    // The bulbs round the window: they run round while the claw works, blink all together for a win, else they are all lit.
    public sealed class DioramaClawBulbs : MonoBehaviour {
        [Tooltip("Each has every third bulb.")]
        [SerializeField] private Renderer[] _groups;
        [SerializeField] private Material _lit;
        [SerializeField] private Material _dark;
        [SerializeField, Min(0.02f)] private float _runSeconds = 0.16f;
        [SerializeField, Min(0.02f)] private float _blinkSeconds = 0.2f;

        private bool _isWon;
        private bool _isRunning;

        private void Update() {
            int step = Mathf.FloorToInt(Time.time / (_isWon ? _blinkSeconds : _runSeconds));
            for (int i = 0; i < _groups.Length; i++)
                _groups[i].sharedMaterial = IsLit(i, step) ? _lit : _dark;
        }

        public void Play(bool isWon, bool isRunning) {
            _isWon = isWon;
            _isRunning = isRunning;
        }

        private bool IsLit(int group, int step) {
            if (_isWon)
                return step % 2 == 0;
            return _isRunning == false || step % _groups.Length == group;
        }
    }
}
