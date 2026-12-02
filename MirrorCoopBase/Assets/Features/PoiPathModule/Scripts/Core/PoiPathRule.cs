namespace Features.PoiPathModule.Core {
    // The walk check over any path shape, one physics step at a time. Only the start pad gives the mark, and only to
    // feet on it; standing on the start again starts over. A section counts only when the feet stand on it, at least
    // the border margin inside a new one; a step the shape does not allow (a skipped section) takes the mark at once.
    // Out of the zone (beside, under or above a jump) longer than the grace time, drifting weightless, death or
    // leaving take it too. Lying, sitting and the air count no section but take nothing either.
    public sealed class PoiPathRule : IPoiPathRule {
        public PoiPathWalkerState Step(IPoiPathShape shape, PoiPathWalkerState state, PoiPathObservation observation, float deltaSeconds,
                                       PoiPathRuleSettings settings) {
            if (observation.IsAlive == false || observation.IsDrifting)
                return PoiPathWalkerState.Unmarked;

            float outside = shape.IsInZone(observation.Local) ? 0f : state.OutsideSeconds + deltaSeconds;
            if (outside > settings.OutsideGraceSeconds)
                return new PoiPathWalkerState(false, PoiPathSections.OUTSIDE, outside);

            if (observation.IsOnFeet == false)
                return new PoiPathWalkerState(state.HasMark, state.Section, outside);

            int section = ResolveSection(shape, observation, state.Section, settings.BorderMargin);
            if (section == PoiPathSections.START)
                return new PoiPathWalkerState(true, section, outside);

            if (state.HasMark == false || section == state.Section)
                return new PoiPathWalkerState(state.HasMark, section, outside);

            bool isAllowed = shape.CanStep(state.Section, section);
            return new PoiPathWalkerState(isAllowed, section, outside);
        }

        public bool HasFinished(IPoiPathShape shape, PoiPathWalkerState state) =>
            state.HasMark && state.Section == shape.FinishSection;

        // A section the feet are only just in (within the border margin) does not count yet: the last one stays.
        private static int ResolveSection(IPoiPathShape shape, PoiPathObservation observation, int current, float margin) {
            if (shape.TryGetSection(observation.Local, out int section, out float depthInside) == false)
                return current;

            bool isFirmlyInside = section == current || depthInside >= margin || current == PoiPathSections.OUTSIDE;
            return isFirmlyInside ? section : current;
        }
    }
}
