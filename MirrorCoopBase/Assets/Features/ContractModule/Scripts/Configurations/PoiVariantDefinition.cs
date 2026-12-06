using System.Collections.Generic;
using Features.SonarModule.Contracts;
using UnityEngine;

namespace Features.ContractModule.Scripts.Configurations {
    // One kind of POI: its sonar icons (open and done), its platform and how far below the flight plane it stands, how
    // its slots are filled, what the crew must do there and how much room the field clears around it.
    [CreateAssetMenu(fileName = "PoiVariant_", menuName = "Configurations/ContractModule/" + nameof(PoiVariantDefinition))]
    public sealed class PoiVariantDefinition : ScriptableObject {
        [SerializeField] private string _id;
        [Tooltip("The sonar contact while the point is open (the parcel point: once it opens).")]
        [SerializeField] private SonarContactKind _sonarKind;
        [Tooltip("The sonar contact once the crew has done the point.")]
        [SerializeField] private SonarContactKind _doneSonarKind;
        [Tooltip("A Mirror prefab with a ContractPoiPlatform at its root, registered on every client from this asset.")]
        [SerializeField] private GameObject _platformPrefab;
        [Tooltip("Where the platform stands from the point on the flight plane, meters (below it: the ship passes over it).")]
        [SerializeField] private float _platformHeightOffset = -14f;
        [SerializeField] private List<PoiSlotFillRule> _slotFillRules = new();
        [SerializeField] private PoiObjectiveDefinition _objective;
        [SerializeField, Min(0f)] private float _zoneRadius = 40f;
        [SerializeField, Min(0f)] private float _rockClearance = 20f;
        [Tooltip("How far beyond the clear radius the director still counts the crew as at the point (no threat cards), m.")]
        [SerializeField, Min(0f)] private float _directorCalmMargin = 100f;
        [Tooltip("The fewest live players the point can be played with: it is never mixed into a contract for fewer.")]
        [SerializeField, Min(1)] private int _minPlayers = 1;
        [Tooltip("The first flight of a run (its LoopIndex, 0 = the first flight) the point may come up in.")]
        [SerializeField, Min(0)] private int _minLoopIndex;

        public string Id =>
            _id;

        public SonarContactKind SonarKind =>
            _sonarKind;

        public SonarContactKind DoneSonarKind =>
            _doneSonarKind;

        public GameObject PlatformPrefab =>
            _platformPrefab;

        public float PlatformHeightOffset =>
            _platformHeightOffset;

        // The radius the field keeps free of rocks around the point.
        public float ClearRadius =>
            _zoneRadius + _rockClearance;

        // The radius within which the director sends no threat cards: the clear radius and its calm margin.
        public float DirectorCalmRadius =>
            ClearRadius + _directorCalmMargin;

        public IReadOnlyList<PoiSlotFillRule> SlotFillRules =>
            _slotFillRules;

        public PoiObjectiveDefinition Objective =>
            _objective;

        public float ZoneRadius =>
            _zoneRadius;

        public float RockClearance =>
            _rockClearance;

        public int MinPlayers =>
            _minPlayers;

        public int MinLoopIndex =>
            _minLoopIndex;
    }
}
