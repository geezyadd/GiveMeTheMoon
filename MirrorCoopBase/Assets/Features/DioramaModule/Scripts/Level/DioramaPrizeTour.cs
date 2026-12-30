using UnityEngine;

namespace Features.DioramaModule.Level {
    // Shows the player who starts to look into a level what it is about: the camera goes round the level's middle to the
    // prize, wherever that is by now, stays a moment and comes back.
    public sealed class DioramaPrizeTour : MonoBehaviour {
        [Tooltip("The camera goes round this.")]
        [SerializeField] private Transform _middle;
        [Tooltip("Its up points away from the side it is on.")]
        [SerializeField] private Transform _prize;
        [Tooltip("From the camera to the prize, metres.")]
        [SerializeField, Min(1f)] private float _prizeDistance = 18f;
        [Tooltip("How much the view of the prize leans toward the level's own view; 0 = straight at its side.")]
        [SerializeField, Range(0.05f, 1f)] private float _lean = 0.35f;
        [SerializeField] private DioramaPrizeTourTiming _timing = new();

        private float _seconds;

        public bool IsOn { get; private set; }

        private float Weight => IsOn ? _timing.GetWeight(_seconds) : 0f;

        // Nothing while the prize is taken.
        public void Begin() {
            _seconds = 0f;
            IsOn = _prize.gameObject.activeInHierarchy;
        }

        public void Advance(float deltaTime) {
            _seconds += deltaTime;
            IsOn &= _seconds < _timing.WholeSeconds;
        }

        public void End() =>
            IsOn = false;

        public Pose GetView(Pose level) {
            if (IsOn == false)
                return level;

            Vector3 fromMiddle = level.position - _middle.position;
            Vector3 levelTarget = level.position + level.forward * fromMiddle.magnitude;
            Vector3 toLevelView = (level.position - levelTarget).normalized;
            Vector3 toPrizeView = (_prize.up + toLevelView * _lean).normalized;

            float weight = Weight;
            Vector3 target = Vector3.Lerp(levelTarget, _prize.position, weight);
            float distance = Mathf.Lerp(fromMiddle.magnitude, _prizeDistance, weight);
            Vector3 direction = Vector3.Slerp(toLevelView, toPrizeView, weight);
            return new Pose(target + direction * distance, Quaternion.LookRotation(-direction));
        }

        // What is sharp.
        public Vector3 GetFocus(Vector3 levelFocus) =>
            Vector3.Lerp(levelFocus, _prize.position, Weight);
    }
}
