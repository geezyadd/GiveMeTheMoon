using System.Collections.Generic;
using Mirror;
using UnityEngine;

namespace Features.FlybyModule.Scripts.Configuration {
    // The director's positive card "rest_flyby": a neon ship, picked at random, that passes the cruising ship straight
    // above or below it, only to be looked at. The path is relative to the ship, so it passes at the same distance whatever the ship's
    // speed. The space haze is clear up to 150 m and hides everything past 260 m: it comes out of the haze and goes
    // back into it.
    [CreateAssetMenu(fileName = nameof(FlybyConfiguration) + "_Default", menuName = "Configurations/Flyby/" + nameof(FlybyConfiguration))]
    public sealed class FlybyConfiguration : ScriptableObject {
        [Tooltip("The passing ships, one picked at random per pass: NetworkIdentity roots with FlybyShip and the model.")]
        [SerializeField] private List<NetworkIdentity> _shipPrefabs = new();
        [Tooltip("The gap between the ship and the passing ship's hull at the crossing (straight above or below it), at the least, meters. Its own half height (FlybyShip) is added, so a big ship crosses as far from the deck as a small one.")]
        [SerializeField, Min(0f)] private float _minCrossingGapMeters = 22f;
        [Tooltip("The gap between the ship and the passing ship's hull at the crossing (straight above or below it), at the most, meters.")]
        [SerializeField, Min(0f)] private float _maxCrossingGapMeters = 45f;
        [Tooltip("It appears this far from the crossing point on the ground plane and goes away as far on the other side, meters (past the haze's hidden distance it comes out of the haze and goes back into it).")]
        [SerializeField, Min(1f)] private float _passHalfLengthMeters = 250f;
        [Tooltip("Its speed relative to the ship, m/s.")]
        [SerializeField, Min(1f)] private float _relativeSpeed = 45f;
        [Tooltip("Chance that it crosses above the ship rather than below it.")]
        [SerializeField, Range(0f, 1f)] private float _aboveChance = 0.5f;

        public IReadOnlyList<NetworkIdentity> ShipPrefabs => _shipPrefabs;
        public float MinCrossingGapMeters => _minCrossingGapMeters;
        public float MaxCrossingGapMeters => Mathf.Max(_minCrossingGapMeters, _maxCrossingGapMeters);
        public float PassHalfLengthMeters => _passHalfLengthMeters;
        public float RelativeSpeed => _relativeSpeed;
        public float AboveChance => _aboveChance;
    }
}
