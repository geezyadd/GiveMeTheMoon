using System;
using System.Collections.Generic;
using UnityEngine;

namespace Features.ContractModule.Scripts.Configurations {
    // How a contract mixes its POI variants: whether a variant may repeat, the variants of which at least one must
    // appear, and how often one variant may appear at most (0 = no limit).
    [Serializable]
    public sealed class PoiMixingRules {
        [SerializeField] private bool _isRepeatForbidden;
        [SerializeField] private List<PoiVariantDefinition> _guaranteedVariants = new();
        [SerializeField, Min(0)] private int _maxPerVariant;

        public bool IsRepeatForbidden =>
            _isRepeatForbidden;

        public IReadOnlyList<PoiVariantDefinition> GuaranteedVariants =>
            _guaranteedVariants;

        public int MaxPerVariant =>
            _maxPerVariant;

        public PoiMixingRules(bool isRepeatForbidden, List<PoiVariantDefinition> guaranteedVariants, int maxPerVariant) {
            _isRepeatForbidden = isRepeatForbidden;
            _guaranteedVariants = guaranteedVariants;
            _maxPerVariant = maxPerVariant;
        }
    }
}
