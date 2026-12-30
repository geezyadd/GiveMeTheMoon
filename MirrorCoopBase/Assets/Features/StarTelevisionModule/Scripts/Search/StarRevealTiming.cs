using Features.ConstellationModule.Scripts.Core;
using Features.ConstellationModule.Scripts.Definitions;
using Features.ConstellationSearchModule.Scripts.Configurations;

namespace Features.StarTelevisionModule.Search {
    // When a found constellation lights up on the sky and when it has been looked at, on the server's clock.
    public sealed class StarRevealTiming {
        private readonly ConstellationCatalog _catalog;
        private readonly ConstellationSearchConfiguration _configuration;
        private readonly IConstellationRevealTimelineFactory _timelines;

        public StarRevealTiming(ConstellationCatalog catalog, ConstellationSearchConfiguration configuration, IConstellationRevealTimelineFactory timelines) {
            _catalog = catalog;
            _configuration = configuration;
            _timelines = timelines;
        }

        public double RevealsAt(StarSearchEntry entry) =>
            entry.FoundAt + _configuration.FoundRevealDelaySeconds;

        public bool IsLookedAt(StarSearchEntry entry, double now) =>
            entry.IsFound && _catalog.TryFindIndex(entry.ConstellationId, out int index)
            && now >= RevealsAt(entry) + _timelines.Create(_catalog.Constellations[index]).DurationSeconds + _configuration.AfterRevealSeconds;
    }
}
