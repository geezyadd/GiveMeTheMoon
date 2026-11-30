using UnityEngine;

namespace Features.ContractModule.Scripts.Configurations {
    // How a contract's chain guides the crew by the sky: how long a player must look at the named constellation for its
    // lines to show, and how fast the sky turns so that constellation stays toward the next point from the ship.
    [CreateAssetMenu(fileName = "ContractSkyConfiguration_", menuName = "Configurations/ContractModule/" + nameof(ContractSkyConfiguration))]
    public sealed class ContractSkyConfiguration : ScriptableObject {
        [Tooltip("The view's middle must be within this angle of the constellation's middle to count as looking at it, degrees.")]
        [SerializeField, Range(1f, 45f)] private float _sightAngleDegrees = 15f;
        [Tooltip("How long a player must keep looking at the constellation for its lines to show for everyone, seconds.")]
        [SerializeField, Min(0.1f)] private float _sightSeconds = 5f;
        [Tooltip("Within this angle of the sought constellation's middle its stars start to pulse, stronger toward the sight angle, degrees.")]
        [SerializeField, Range(1f, 90f)] private float _beckonAngleDegrees = 30f;
        [Tooltip("The fastest the sky turns to keep the constellation toward the next point, degrees per second (slow: the stars hardly seem to move).")]
        [SerializeField, Min(0.01f)] private float _maxSkyTurnDegreesPerSecond = 1.5f;

        public float SightAngleDegrees => _sightAngleDegrees;
        public float SightSeconds => _sightSeconds;
        public float BeckonAngleDegrees => _beckonAngleDegrees;
        public float MaxSkyTurnDegreesPerSecond => _maxSkyTurnDegreesPerSecond;
    }
}
