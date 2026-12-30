using UnityEngine;

namespace Features.CompassModule {
    [CreateAssetMenu(fileName = nameof(CompassConfiguration) + "_Default", menuName = "Configurations/CompassModule/" + nameof(CompassConfiguration))]
    public sealed class CompassConfiguration : ScriptableObject {
        [Tooltip("How far the line reaches to each side of straight ahead, degrees. What is farther to the side waits at its end.")]
        [SerializeField, Range(20f, 180f)] private float _halfSpanDegrees = 90f;
        [Tooltip("A target steeper above or below the player than this gets the up or down arrow, degrees.")]
        [SerializeField, Range(0f, 90f)] private float _heightArrowDegrees = 15f;
        [Tooltip("A target right over the head or under the feet has no side to turn to: from the first steepness to the second its mark slides to the middle, degrees.")]
        [SerializeField] private Vector2 _overheadDegrees = new(70f, 85f);

        public float HalfSpanDegrees => _halfSpanDegrees;
        public float HeightArrowDegrees => _heightArrowDegrees;
        public Vector2 OverheadDegrees => _overheadDegrees;
    }
}
