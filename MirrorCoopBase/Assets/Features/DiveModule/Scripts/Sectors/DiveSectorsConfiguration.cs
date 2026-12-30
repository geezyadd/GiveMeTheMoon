using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Features.DiveModule.Sectors {
    // The dive's balance as belts round the platform, from the nearest out: what each holds and when its goods open. Set for
    // a crew of one; a bigger crew gets more rocks. The experience is one player's, whatever the crew.
    [CreateAssetMenu(fileName = nameof(DiveSectorsConfiguration) + "_Default",
        menuName = "Configurations/DiveModule/" + nameof(DiveSectorsConfiguration))]
    public sealed class DiveSectorsConfiguration : ScriptableObject {
        [Tooltip("What every player after the first adds to the rocks: 1 is as much as the first one has.")]
        [SerializeField, Min(0f)] private float _sharePerExtraPlayer = 1f;
        [SerializeField] private DiveSector[] _sectors = Array.Empty<DiveSector>();

        public IReadOnlyList<DiveSector> Sectors => _sectors;

        // How many times more rocks than a crew of one this crew gets.
        public float CrewFactor(int players) =>
            1f + _sharePerExtraPlayer * Mathf.Max(players - 1, 0);

        // The experience of one player, the one who has the most, that opens each tier after the first one.
        public int[] TierExperience =>
            _sectors.SelectMany(sector => sector.Stock).Select(step => step.Experience).ToArray();
    }
}
