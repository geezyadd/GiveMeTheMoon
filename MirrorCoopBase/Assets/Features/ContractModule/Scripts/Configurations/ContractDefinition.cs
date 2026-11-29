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
    }
}
