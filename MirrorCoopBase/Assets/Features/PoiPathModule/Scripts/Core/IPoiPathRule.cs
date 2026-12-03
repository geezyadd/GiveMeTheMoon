namespace Features.PoiPathModule.Core {
    public interface IPoiPathRule {
        // The walker's state after one physics step on the path.
        public PoiPathWalkerState Step(IPoiPathShape shape, PoiPathWalkerState state, PoiPathObservation observation, float deltaSeconds,
                                       PoiPathRuleSettings settings);

        // The walk counts: the mark held all the way and the feet on the finish.
        public bool HasFinished(IPoiPathShape shape, PoiPathWalkerState state);
    }
}
