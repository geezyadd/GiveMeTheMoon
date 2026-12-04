using Features.DirectorModule.Data;
using Features.DirectorModule.Scripts.Configuration;

namespace Features.DirectorModule.Scripts.Core {
    // Whether the current phase may still bring its one positive card: only a relief, by the configured chance rolled
    // once when it begins; a started card uses the relief's turn up.
    public sealed class PositiveCardPacing {
        private readonly DirectorConfiguration _directorConfiguration;

        public bool IsDue { get; private set; }

        public PositiveCardPacing(DirectorConfiguration directorConfiguration) =>
            _directorConfiguration = directorConfiguration;

        // The roll is 0..1 (Random.value in play).
        public void BeginPhase(TensionPhase phase, float roll) =>
            IsDue = phase == TensionPhase.Relief && roll < _directorConfiguration.PositiveCardChancePerRelief;

        public void MarkStarted() =>
            IsDue = false;
    }
}
