using System.Collections.Generic;
using Features.SonarModule.Contracts;
using UnityEngine;

namespace Features.ContractModule.Scripts.Configurations {
    // One kind of POI: its sonar icon, its platform, how its slots are filled, what the crew must do there and how
    // much room the field clears around it. The platform prefab and the sonar kind are filled in with the field stage.
    [CreateAssetMenu(fileName = "PoiVariant_", menuName = "Configurations/ContractModule/" + nameof(PoiVariantDefinition))]
    public sealed class PoiVariantDefinition : ScriptableObject {
        [SerializeField] private string _id;
        [SerializeField] private SonarContactKind _sonarKind;
        [SerializeField] private GameObject _platformPrefab;
        [SerializeField] private List<PoiSlotFillRule> _slotFillRules = new();
        [SerializeField] private PoiObjectiveDefinition _objective;
        [SerializeField, Min(0f)] private float _zoneRadius = 40f;
        [SerializeField, Min(0f)] private float _rockClearance = 20f;

        public string Id =>
            _id;

        public SonarContactKind SonarKind =>
            _sonarKind;

        public GameObject PlatformPrefab =>
            _platformPrefab;

        public IReadOnlyList<PoiSlotFillRule> SlotFillRules =>
            _slotFillRules;

        public PoiObjectiveDefinition Objective =>
            _objective;

        public float ZoneRadius =>
            _zoneRadius;

        public float RockClearance =>
            _rockClearance;
    }
}
