using Features.AudioModule;
using UnityEngine;
using Zenject;

namespace Features.DiveModule.Opening {
    // The session's music starts on this peer only after the planet has blown up and the player has the controls.
    public sealed class DiveOpeningMusic : MonoBehaviour {
        [SerializeField] private DiveOpening _opening;

        private SessionMusicModel _sessionMusic;

        [Inject]
        private void InjectDependencies(SessionMusicModel sessionMusic) =>
            _sessionMusic = sessionMusic;

        private void Update() =>
            _sessionMusic.IsOn = _opening.IsOver;

        private void OnDisable() {
            if (_sessionMusic != null)
                _sessionMusic.IsOn = false;
        }
    }
}
