using UnityEngine;

namespace Features.DioramaModule.Claw {
    // The mouth of the money box the prize lies in: open only for a runner who comes in the claw, so nobody gets to the
    // prize over the toys. It snaps shut behind them.
    public sealed class DioramaClawMouth : MonoBehaviour {
        [Tooltip("Round the mouth and as high as the machine: solid while it is shut.")]
        [SerializeField] private Collider[] _solids;
        [Tooltip("Its origin is the hinge.")]
        [SerializeField] private Transform _lid;
        [SerializeField] private float _openDegrees = -112f;
        [SerializeField, Min(1f)] private float _openSpeed = 260f;
        [SerializeField, Min(1f)] private float _shutSpeed = 620f;
        [Tooltip("Stays open that long after the claw has let go: they are still falling.")]
        [SerializeField, Min(0f)] private float _fallSeconds = 1.1f;

        private float _openSeconds;
        private float _degrees;

        private void Update() {
            bool isOpen = _openSeconds > 0f;
            _degrees = Mathf.MoveTowards(_degrees, isOpen ? _openDegrees : 0f, (isOpen ? _openSpeed : _shutSpeed) * Time.deltaTime);
            _lid.localRotation = Quaternion.Euler(0f, 0f, _degrees);
        }

        // Every physics step.
        public void Step(bool hasRunner, float deltaTime) {
            _openSeconds = hasRunner ? _fallSeconds : Mathf.Max(0f, _openSeconds - deltaTime);
            foreach (Collider solid in _solids)
                solid.enabled = _openSeconds <= 0f;
        }
    }
}
