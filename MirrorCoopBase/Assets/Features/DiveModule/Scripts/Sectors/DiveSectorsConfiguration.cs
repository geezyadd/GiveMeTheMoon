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
        [Tooltip("What every player after the first adds, to the rocks and to the experience the goods and the cartridges need: 1 is as much as the first one has.")]
        [SerializeField, Min(0f)] private float _sharePerExtraPlayer = 1f;
        [Tooltip("A sector counts as cleared once this much of what its rocks pay is mined: the debug window says so. The sector's goods cost about as much.")]
        [SerializeField, Range(0.05f, 1f)] private float _clearedShare = 0.7f;
        [Tooltip("The yellow plane comes with the note about its next cartridge at this experience since the run began, for a crew of one; a bigger crew needs " +
            "as many times more as for the shop's goods. One for each cartridge, rising.")]
        [SerializeField] private int[] _cartridgeExperience = Array.Empty<int>();
        [SerializeField] private DiveSector[] _sectors = Array.Empty<DiveSector>();

        public IReadOnlyList<DiveSector> Sectors => _sectors;

        public float ClearedShare => _clearedShare;

        // For a crew of one.
        public IReadOnlyList<int> CartridgeExperience => _cartridgeExperience;

        // Which sector is this far from the platform: the next one begins at its own distance, for the places reach a little past their sector.
        public int SectorAt(float distance) {
            int sector = 0;
            while (sector < _sectors.Length - 1 && distance >= _sectors[sector + 1].Distance.x)
                sector++;

            return sector;
        }

        // How many times new goods open in the sectors before this one.
        public int StepsBefore(int sector) =>
            _sectors.Take(sector).Sum(before => before.Stock.Count);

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
