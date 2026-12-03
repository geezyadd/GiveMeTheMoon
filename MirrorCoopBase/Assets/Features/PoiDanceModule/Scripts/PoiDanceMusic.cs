using Features.AudioModule;
using Features.PlayerLifeModule.Scripts;
using Features.PoiDanceModule.Core;
using UnityEngine;
using Zenject;

namespace Features.PoiDanceModule {
    // Every peer: the dance music (2D) for a local player within the music radius of the floor. It starts with a round
    // when nothing plays yet, goes on between the rounds and fades out once the dance stops or is over. While it plays the session music is muted. A player who
    // comes near during a round hears it from the next round on. No event set: silence.
    public sealed class PoiDanceMusic : MonoBehaviour {
        [SerializeField] private PoiDanceFloor _floor;

        private PoiDanceConfiguration _poiDanceConfiguration;
        private IAudioService _audioService;
        private IPlayerBodyRegistry _playerBodyRegistry;
        private MusicMuteModel _musicMuteModel;
        private SoundInstance _music;
        private PoiDancePhase _lastPhase = PoiDancePhase.None;

        [Inject]
        private void InjectDependencies(PoiDanceConfiguration poiDanceConfiguration, IAudioService audioService, IPlayerBodyRegistry playerBodyRegistry,
                                        MusicMuteModel musicMuteModel) {
            _poiDanceConfiguration = poiDanceConfiguration;
            _audioService = audioService;
            _playerBodyRegistry = playerBodyRegistry;
            _musicMuteModel = musicMuteModel;
        }

        private void OnDisable() =>
            StopMusic();

        private void Update() {
            PoiDancePhase phase = _floor.Phase;
            if (phase == _lastPhase)
                return;

            _lastPhase = phase;
            if (phase is PoiDancePhase.Waiting or PoiDancePhase.Completed)
                StopMusic();
            else if (phase == PoiDancePhase.Round && _music == null && IsNear())
                StartMusic();
        }

        private bool IsNear() {
            PlayerLifeBody local = _playerBodyRegistry.LocalBody;
            if (local == null)
                return false;

            float radius = _poiDanceConfiguration.MusicRadius;
            return (local.transform.position - _floor.Area.Center).sqrMagnitude <= radius * radius;
        }

        private void StartMusic() {
            if (_poiDanceConfiguration.Music.IsNull)
                return;

            _music = _audioService.CreateInstance(_poiDanceConfiguration.Music);
            _music.Start();
            _musicMuteModel.Hold(this);
        }

        private void StopMusic() {
            if (_music == null)
                return;

            _music.Dispose();
            _music = null;
            _musicMuteModel.Release(this);
        }
    }
}
