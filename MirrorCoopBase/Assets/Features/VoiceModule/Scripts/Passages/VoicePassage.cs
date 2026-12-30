using UnityEngine;
using Zenject;

namespace Features.VoiceModule.Passages {
    // On the root of a far place that is entered from elsewhere (the level behind a television): lets the voices through
    // while the place is there (VoicePassageRule).
    public sealed class VoicePassage : MonoBehaviour {
        [Tooltip("Where the place is entered from and looked into: the television's glass. Voices from inside come out here.")]
        [SerializeField] private Transform _entrance;
        [Tooltip("Who is this near to the entrance is heard inside and hears those inside, metres.")]
        [SerializeField, Min(0f)] private float _entranceReach = 8f;
        [Tooltip("Where inside the voices from the entrance come from: the view into the level.")]
        [SerializeField] private Transform _placeEntrance;
        [Tooltip("How far around this object the place reaches, the view into it included, metres.")]
        [SerializeField, Min(0f)] private float _placeRadius = 150f;

        private VoicePassagesModel _passages;

        public VoicePassageRule Rule =>
            new(_entrance.position, _entranceReach, _placeEntrance.position, transform.position, _placeRadius);

        [Inject]
        private void InjectDependencies(VoicePassagesModel passages) =>
            _passages = passages;

        private void OnEnable() =>
            _passages.Add(this);

        private void OnDisable() =>
            _passages.Remove(this);
    }
}
