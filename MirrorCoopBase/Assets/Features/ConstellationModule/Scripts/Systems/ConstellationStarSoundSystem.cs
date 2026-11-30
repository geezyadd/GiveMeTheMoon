using Features.AudioModule;
using Features.ConstellationModule.Data;
using Features.ConstellationModule.Scripts.Configurations;
using Features.ConstellationModule.Scripts.Core;
using Features.ConstellationModule.Scripts.Definitions;
using Zenject;

namespace Features.ConstellationModule.Scripts.Systems {
    // Every peer: a sound each time a star of the revealed constellation starts to light up, on the same clock as the
    // reveal that is drawn. The whole catalog at once (debug) is silent, and so are the stars a late joiner missed.
    public sealed class ConstellationStarSoundSystem : ITickable {
        // A reveal first seen this late or less (the network's delay) still sounds from its first star.
        private const float LATE_SECONDS = 0.5f;

        private readonly ConstellationRevealModel _constellationRevealModel;
        private readonly ConstellationCatalog _constellationCatalog;
        private readonly IConstellationRevealTimelineFactory _constellationRevealTimelineFactory;
        private readonly ConstellationHighlightConfiguration _constellationHighlightConfiguration;
        private readonly IAudioService _audioService;

        private int _constellation = ConstellationRevealModel.NO_CONSTELLATION;
        private ConstellationRevealTimeline _timeline;
        private float _heardSeconds;

        public ConstellationStarSoundSystem(ConstellationRevealModel constellationRevealModel, ConstellationCatalog constellationCatalog,
                                            IConstellationRevealTimelineFactory constellationRevealTimelineFactory,
                                            ConstellationHighlightConfiguration constellationHighlightConfiguration, IAudioService audioService) {
            _constellationRevealModel = constellationRevealModel;
            _constellationCatalog = constellationCatalog;
            _constellationRevealTimelineFactory = constellationRevealTimelineFactory;
            _constellationHighlightConfiguration = constellationHighlightConfiguration;
            _audioService = audioService;
        }

        public void Tick() {
            int shown = _constellationRevealModel.ShownConstellation;
            if (_constellationRevealModel.HasShown == false || ConstellationRevealModel.IsWholeCatalog(shown)) {
                _constellation = ConstellationRevealModel.NO_CONSTELLATION;
                return;
            }

            float seconds = _constellationRevealModel.ShownRevealSeconds;
            if (shown != _constellation || IsReplay(seconds))
                Begin(shown, seconds);
            // The network clock may step back a little: what was heard is not heard again.
            if (seconds <= _heardSeconds)
                return;

            if (_timeline.HasStarStartBetween(_heardSeconds, seconds))
                _audioService.PlayOneShot2D(_constellationHighlightConfiguration.StarSound);

            _heardSeconds = seconds;
        }

        // The same constellation picked again starts its reveal over.
        private bool IsReplay(float seconds) =>
            seconds < _heardSeconds - LATE_SECONDS;

        private void Begin(int constellation, float seconds) {
            _constellation = constellation;
            _timeline = _constellationRevealTimelineFactory.Create(_constellationCatalog.Constellations[constellation]);
            _heardSeconds = seconds <= LATE_SECONDS ? float.NegativeInfinity : seconds;
        }
    }
}
