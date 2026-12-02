using Features.PoiPathModule.Core;
using UnityEngine;

namespace Features.PoiPathModule {
    [CreateAssetMenu(fileName = nameof(PoiPathConfiguration) + "_Default", menuName = "Configurations/PoiPathModule/" + nameof(PoiPathConfiguration))]
    public sealed class PoiPathConfiguration : ScriptableObject {
        [Tooltip("How long a marked walker may be out of the path's zone (beside, under, above a jump) before the mark goes, s.")]
        [SerializeField, Min(0f)] private float _outsideGraceSeconds = 0.25f;
        [Tooltip("How deep into a new section the feet must be before the step counts, m (no jitter on a border).")]
        [SerializeField, Min(0f)] private float _borderMargin = 0.2f;
        [Tooltip("How far below the body's middle the server looks for the floor the body stands on, m (the player is scaled up).")]
        [SerializeField, Min(0.1f)] private float _floorProbeDistance = 4f;
        [Tooltip("How high above a marked player's follow target the mark's light hangs, m.")]
        [SerializeField] private float _markHeight = 1.5f;

        public PoiPathRuleSettings RuleSettings =>
            new(_outsideGraceSeconds, _borderMargin);

        public float FloorProbeDistance =>
            _floorProbeDistance;

        public float MarkHeight =>
            _markHeight;
    }
}
