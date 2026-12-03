namespace Features.PoiPathModule.Core {
    // The tolerances of the walk check: how long a walker may be out of the zone before the mark goes, and how deep
    // into a new section the feet must be before the step counts (no jitter on a border).
    public readonly struct PoiPathRuleSettings {
        public float OutsideGraceSeconds { get; }
        public float BorderMargin { get; }

        public PoiPathRuleSettings(float outsideGraceSeconds, float borderMargin) {
            OutsideGraceSeconds = outsideGraceSeconds;
            BorderMargin = borderMargin;
        }
    }
}
