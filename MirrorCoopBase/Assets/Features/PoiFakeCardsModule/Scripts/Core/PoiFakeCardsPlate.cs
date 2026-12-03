using System;

namespace Features.PoiFakeCardsModule.Core {
    // One plate of a set: the catalog constellation its chart shows and how far the chart is turned about the plate's
    // normal. Public fields: Mirror sends it as it is.
    [Serializable]
    public struct PoiFakeCardsPlate {
        public string ConstellationId;
        public float TurnDegrees;

        public PoiFakeCardsPlate(string constellationId, float turnDegrees) {
            ConstellationId = constellationId;
            TurnDegrees = turnDegrees;
        }
    }
}
