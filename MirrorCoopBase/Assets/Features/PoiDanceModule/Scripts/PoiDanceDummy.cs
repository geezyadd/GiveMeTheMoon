using Features.PlayerAnimationModule;
using Features.PoiDanceModule.Core;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.PoiDanceModule {
    // Every peer: the dummy on the podium (the player's model and animator controller, nothing else: no ragdoll, input
    // or network body) dances the synced dance from the round's server start time; a late joiner starts it at once.
    // It stops when the dance stops.
    public sealed class PoiDanceDummy : MonoBehaviour {
        private const int NO_DANCE = -1;

        private static readonly int _emoteStop = Animator.StringToHash(PlayerAnimatorParameters.EmoteStopName);

        [SerializeField] private PoiDanceFloor _floor;
        [SerializeField] private Animator _animator;

        private IPoiDanceCatalog _poiDanceCatalog;
        private int _playing = NO_DANCE;

        [Inject]
        private void InjectDependencies(IPoiDanceCatalog poiDanceCatalog) =>
            _poiDanceCatalog = poiDanceCatalog;

        private void Update() {
            if (NetworkClient.active == false)
                return;

            int wanted = WantedDance();
            if (wanted == _playing)
                return;

            if (wanted == NO_DANCE)
                Stop();
            else
                Play(wanted);
        }

        private int WantedDance() {
            bool isDancing = _floor.Phase is PoiDancePhase.Round or PoiDancePhase.Passed or PoiDancePhase.Failed or PoiDancePhase.Chorus;
            if (isDancing == false || _floor.DanceIndex < 0)
                return NO_DANCE;

            return NetworkTime.time >= _floor.RoundStartsAt || _playing != NO_DANCE ? _floor.DanceIndex : _playing;
        }

        private void Play(int dance) {
            _animator.ResetTrigger(_emoteStop);
            _animator.SetTrigger(_poiDanceCatalog.TriggerOf(dance));
            _playing = dance;
        }

        private void Stop() {
            _animator.SetTrigger(_emoteStop);
            _playing = NO_DANCE;
        }
    }
}
