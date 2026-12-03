using System.Collections.Generic;
using UnityEngine;

namespace Features.ContractModule.Scripts.Configurations {
    // A contract the board can offer: its texts, reward, how many regular POIs it has and how they are mixed, the
    // parcel point, the parcel and where it must be delivered.
    [CreateAssetMenu(fileName = "Contract_", menuName = "Configurations/ContractModule/" + nameof(ContractDefinition))]
    public sealed class ContractDefinition : ScriptableObject {
        [SerializeField] private string _id;
        [SerializeField] private string _displayName;
        [SerializeField, TextArea] private string _description;
        [SerializeField, Min(0)] private long _reward;
        [SerializeField] private ContractCountRange _regularPoiCount = new(3, 3);
        [SerializeField] private List<ContractWeightedEntry<PoiVariantDefinition>> _poiVariants = new();
        [SerializeField] private PoiMixingRules _mixingRules = new(false, new List<PoiVariantDefinition>(), 0);
        [SerializeField] private PoiVariantDefinition _parcelPointVariant;
        [SerializeField] private ParcelDefinition _parcel;
        [SerializeField] private DeliveryTargetDefinition _deliveryTarget;
        [Header("Observatories")]
        [Tooltip("Where the crew loads the cards from the regular points and finds their constellations; the parcel point opens after that. Not used in a constellation chain.")]
        [SerializeField] private PoiVariantDefinition _observatoryVariant;
        [Tooltip("How many observatories stand in different parts of the field (any of them will do). 0: the parcel point opens once every regular point is done.")]
        [SerializeField, Min(0)] private int _observatoryCount;
        [Header("Constellation chain")]
        [Tooltip("The points form a chain: the first is on the sonar, each hint names the constellation the next one lies toward. Off: every regular point is open at once.")]
        [SerializeField] private bool _isConstellationChain = true;
        [Tooltip("How far the next point of the chain lies from the one before, meters (min, max).")]
        [SerializeField] private Vector2 _hopMeters = new(400f, 700f);
        [Tooltip("A point found by its constellation shows on the sonar once the ship is this close, meters.")]
        [SerializeField, Min(1f)] private float _discoveryRadius = 300f;
        [Header("Tension")]
        [Tooltip("The lightest threat (its tension, 0..1) the director's peaks pick first in this contract's flights: lighter cards come only when no card this heavy can.")]
        [SerializeField, Range(0f, 1f)] private float _tensionFloor;
        [Tooltip("The heaviest threat (its tension, 0..1) the director may start in this contract's flights: a simple contract never gets heavy cards.")]
        [SerializeField, Range(0f, 1f)] private float _tensionCeiling = 1f;

        public string Id =>
            _id;

        public string DisplayName =>
            _displayName;

        public string Description =>
            _description;

        public long Reward =>
            _reward;

        public ContractCountRange RegularPoiCount =>
            _regularPoiCount;

        public IReadOnlyList<ContractWeightedEntry<PoiVariantDefinition>> PoiVariants =>
            _poiVariants;

        public PoiMixingRules MixingRules =>
            _mixingRules;

        public PoiVariantDefinition ParcelPointVariant =>
            _parcelPointVariant;

        public ParcelDefinition Parcel =>
            _parcel;

        public DeliveryTargetDefinition DeliveryTarget =>
            _deliveryTarget;

        public PoiVariantDefinition ObservatoryVariant =>
            _observatoryVariant;

        public int ObservatoryCount =>
            _observatoryCount;

        public bool HasObservatories =>
            _isConstellationChain == false && _observatoryVariant != null && _observatoryCount > 0;

        public bool IsConstellationChain =>
            _isConstellationChain;

        public Vector2 HopMeters =>
            _hopMeters;

        public float DiscoveryRadius =>
            _discoveryRadius;

        public float TensionFloor =>
            _tensionFloor;

        public float TensionCeiling =>
            _tensionCeiling;
    }
}
