using System;
using Features.AudioModule;
using Features.ConstellationSearchModule.Data;
using Features.ConstellationSearchModule.Scripts.Configurations;
using Zenject;

namespace Features.ConstellationSearchModule.Scripts.Systems {
    // Tells the player who lined their view up with the constellation that they did it right: a sound only they hear,
    // at once, without waiting for the server.
    public sealed class ConstellationMatchSoundSystem : IInitializable, IDisposable {
        private readonly ConstellationSearchRequests _constellationSearchRequests;
        private readonly ConstellationSearchConfiguration _constellationSearchConfiguration;
        private readonly IAudioService _audioService;

        public ConstellationMatchSoundSystem(ConstellationSearchRequests constellationSearchRequests,
                                             ConstellationSearchConfiguration constellationSearchConfiguration, IAudioService audioService) {
            _constellationSearchRequests = constellationSearchRequests;
            _constellationSearchConfiguration = constellationSearchConfiguration;
            _audioService = audioService;
        }

        public void Initialize() =>
            _constellationSearchRequests.OnFound += OnFound;

        public void Dispose() =>
            _constellationSearchRequests.OnFound -= OnFound;

        private void OnFound(string constellationId) =>
            _audioService.PlayOneShot2D(_constellationSearchConfiguration.MatchSound);
    }
}
