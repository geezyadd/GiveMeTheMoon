using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Features.DiveModule.Sectors {
    // The dive's balance as belts round the platform, from the nearest out: what each holds and when its goods open. Set for
    // a crew of one; a bigger crew gets more rocks and needs as much more experience.
    [CreateAssetMenu(fileName = nameof(DiveSectorsConfiguration) + "_Default",
        menuName = "Configurations/DiveModule/" + nameof(DiveSectorsConfiguration))]
    public sealed class DiveSectorsConfiguration : ScriptableObject {
        [Tooltip("What every player after the first adds, to the rocks and to the experience the goods need: 1 is as much as the first one has.")]
        [SerializeField, Min(0f)] private float _sharePerExtraPlayer = 1f;
        [SerializeField] private DiveSector[] _sectors = Array.Empty<DiveSector>();

        public IReadOnlyList<DiveSector> Sectors => _sectors;

        // How many times more than a crew of one this crew gets.
        public float CrewFactor(int players) =>
            1f + _sharePerExtraPlayer * Mathf.Max(players - 1, 0);

        // The experience that opens each tier after the first one, for this crew.
        public int[] TierExperience(int players) =>
            _sectors.SelectMany(sector => sector.Stock)
                .Select(step => Mathf.RoundToInt(step.Experience * CrewFactor(players)))
                .ToArray();
    }
}
