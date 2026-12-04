using Mirror;
using UnityEngine;

namespace Features.TraderModule.Scripts.Configuration {
    // The director's positive card "rest_trader": the trader's island, where it appears ahead of the ship and when it
    // goes away again.
    [CreateAssetMenu(fileName = nameof(TraderConfiguration) + "_Default", menuName = "Configurations/Trader/" + nameof(TraderConfiguration))]
    public sealed class TraderConfiguration : ScriptableObject {
        [Tooltip("The island with the shop kiosk, the shopkeeper and the neon: a NetworkIdentity root with TraderPlatform and OverboardArea.")]
        [SerializeField] private NetworkIdentity _platformPrefab;
        [Tooltip("The island appears this far ahead of the ship along its heading at the least, meters.")]
        [SerializeField, Min(0f)] private float _minAheadMeters = 250f;
        [Tooltip("The island appears this far ahead of the ship along its heading at the most, meters.")]
        [SerializeField, Min(0f)] private float _maxAheadMeters = 350f;
        [Tooltip("The island's height from the flight plane (the ship's height), meters: below it, so the ship passes over it like over a contract point.")]
        [SerializeField] private float _heightOffsetMeters = -14f;
        [Tooltip("No field rock may reach this close to the island's middle, meters (the island is about 21 x 20 m; debris floats everywhere in a field, so keep it near the island's own radius).")]
        [SerializeField, Min(0f)] private float _rockClearanceMeters = 15f;
        [Tooltip("How many distances along the heading are tried for a place clear of rocks before the card gives up.")]
        [SerializeField, Min(1)] private int _placementAttempts = 8;
        [Tooltip("The island goes away once it lies behind the ship and farther than this on the ground plane, meters.")]
        [SerializeField, Min(0f)] private float _despawnDistanceMeters = 300f;

        public NetworkIdentity PlatformPrefab => _platformPrefab;
        public float MinAheadMeters => _minAheadMeters;
        public float MaxAheadMeters => Mathf.Max(_minAheadMeters, _maxAheadMeters);
        public float HeightOffsetMeters => _heightOffsetMeters;
        public float RockClearanceMeters => _rockClearanceMeters;
        public int PlacementAttempts => _placementAttempts;
        public float DespawnDistanceMeters => _despawnDistanceMeters;
    }
}
