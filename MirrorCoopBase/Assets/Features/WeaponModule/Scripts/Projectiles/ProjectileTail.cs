using UnityEngine;

namespace Features.WeaponModule.Scripts.Projectiles {
    // The trails and sparks of a projectile. Its strands wind round the flight while it turns, and when the projectile ends
    // they stay where they are and fade instead of vanishing with it.
    public sealed class ProjectileTail : MonoBehaviour {
        [Tooltip("What turns round the flight (the strands' trails are off its axis), degrees a second.")]
        [SerializeField] private Transform _strands;
        [SerializeField] private float _strandDegreesPerSecond = 1400f;
        [SerializeField] private ParticleSystem[] _sparks;
        [Tooltip("How long it stays behind, seconds: at least the longest trail and spark.")]
        [SerializeField, Min(0f)] private float _fadeSeconds = 0.8f;

        private float _fadeLeft;
        private bool _isLeftBehind;

        public void Attach(Transform projectile) {
            _isLeftBehind = false;
            transform.SetParent(projectile, false);
            transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
            gameObject.SetActive(true);
            foreach (ParticleSystem sparks in _sparks) {
                sparks.Clear();
                sparks.Play();
            }
        }

        public void LeaveBehind(Transform parent, Vector3 point) {
            _isLeftBehind = true;
            _fadeLeft = _fadeSeconds;
            transform.SetParent(parent, true);
            transform.position = point;
            foreach (ParticleSystem sparks in _sparks)
                sparks.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }

        private void Update() {
            if (_isLeftBehind == false) {
                _strands.Rotate(0f, 0f, _strandDegreesPerSecond * Time.deltaTime, Space.Self);
                return;
            }

            _fadeLeft -= Time.deltaTime;
            if (_fadeLeft <= 0f)
                gameObject.SetActive(false);
        }
    }
}
