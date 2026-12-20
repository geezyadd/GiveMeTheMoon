using System;
using Features.AudioModule;
using Features.ConstellationSearchModule.Data;
using Features.ConstellationSearchModule.Data.Generated;
using Features.DangerModule.Data;
using Features.GameFlowStateMachineModule.Scripts;
using Features.GameFlowStateMachineModule.Scripts.States;
using UnityEngine;
using Zenject;

namespace Features.AmbienceModule {
    // The music of the session. The idle and the tension music start together and play while SessionMusicModel is on (not in
    // the lobby, in the dive after its opening); the danger near the player moves their intensities smoothly from one to the other. During a
    // constellation search StarFindingMusic mutes them and plays its own; the same mute is held
    // while MusicMuteModel asks for it (a dance floor plays its music), and a part of it while it asks for quiet (a cutscene). The background ambience plays under all of it, in the lobby too,
    // never muted, and starts over when its event ends. Local on each peer, from its own game flow and
    // danger; the search is the synced one.
    public sealed class AmbienceSystem : IInitializable, IDisposable, ITickable {
        private readonly IGameFlowStateMachineService _gameFlow;
        private readonly AmbienceConfiguration _configuration;
        private readonly DangerModel _dangerModel;
        private readonly IReadOnlyConstellationSearchModel _constellationSearchModel;
        private readonly MusicMuteModel _musicMuteModel;
        private readonly SessionMusicModel _sessionMusicModel;
        private readonly IntensityTrack _idle;
        private readonly IntensityTrack _tension;
        private readonly StarFindingMusic _starFinding;
        private readonly SoundInstance _ambience;

        private bool _isInSession;

        public AmbienceSystem(IGameFlowStateMachineService gameFlow, IAudioService audioService, AmbienceConfiguration configuration,
                              DangerModel dangerModel, IReadOnlyConstellationSearchModel constellationSearchModel,
                              MusicMuteModel musicMuteModel, SessionMusicModel sessionMusicModel) {
            _sessionMusicModel = sessionMusicModel;
            _gameFlow = gameFlow;
            _configuration = configuration;
            _dangerModel = dangerModel;
            _constellationSearchModel = constellationSearchModel;
            _musicMuteModel = musicMuteModel;
            _ambience = audioService.CreateInstance(configuration.Ambience);
            _idle = new IntensityTrack(audioService.CreateInstance(configuration.IdleMusic));
            _tension = new IntensityTrack(audioService.CreateInstance(configuration.TensionMusic));
            _starFinding = new StarFindingMusic(
                new IntensityTrack(audioService.CreateInstance(configuration.SearchMuteSnapshot)),
                new IntensityTrack(audioService.CreateInstance(configuration.StarFindingMusic)));
        }

        // The whole search event, the time a found constellation is lit included.
        private bool IsSearchOn =>
            _constellationSearchModel.IsAvailable && _constellationSearchModel.Phase != ConstellationSearchPhase.None;

        public void Initialize() {
            _gameFlow.StateEntered += OnStateEntered;
            _gameFlow.StateExited += OnStateExited;
        }

        public void Dispose() {
            _gameFlow.StateEntered -= OnStateEntered;
            _gameFlow.StateExited -= OnStateExited;
            _ambience.Dispose();
            _idle.Dispose();
            _tension.Dispose();
            _starFinding.Dispose();
        }

        public void Tick() {
            if (_isInSession == false)
                return;

            if (_ambience.IsPlaying == false)
                _ambience.Start();

            PlaySessionMusic();
            bool isSearchOn = IsSearchOn;
            float mute = MuteIntensity(isSearchOn);
            _starFinding.Advance(isSearchOn, mute,
                MaxDelta(mute > 0f ? _configuration.SearchFadeSeconds : _configuration.SearchEndFadeSeconds));
        }

        private float MuteIntensity(bool isSearchOn) {
            if (isSearchOn || _musicMuteModel.IsMuted)
                return 1f;

            return _musicMuteModel.IsQuiet ? _configuration.QuietIntensity : 0f;
        }

        private void PlaySessionMusic() {
            if (_sessionMusicModel.IsOn == false) {
                _idle.Stop();
                _tension.Stop();
                return;
            }

            _idle.Start();
            _tension.Start();
            float danger = _dangerModel.Danger;
            float maxDelta = MaxDelta(_configuration.IntensityFadeSeconds);
            _idle.MoveIntensity(1f - danger, maxDelta);
            _tension.MoveIntensity(danger, maxDelta);
        }

        // How far an intensity moves this frame when all the way takes these seconds.
        private static float MaxDelta(float fadeSeconds) =>
            fadeSeconds > 0f ? Time.unscaledDeltaTime / fadeSeconds : 1f;

        private void OnStateEntered(Type stateType) {
            if (stateType == typeof(SessionGameFlowState))
                _isInSession = true;
        }

        private void OnStateExited(Type stateType) {
            if (stateType != typeof(SessionGameFlowState))
                return;

            // Muted music is cut at once: its own fade-out would be heard when the snapshot lets go.
            bool fadeOut = _starFinding.IsMuting == false;
            _isInSession = false;
            _ambience.Stop();
            _idle.Stop(fadeOut);
            _tension.Stop(fadeOut);
            _starFinding.End();
        }
    }
}
