using System;
using System.Collections.Generic;
using UnityEngine;

namespace Features.BackpackModule {
    // The backpack's levels, in order: the first is the one every player starts with (not sold), every next one is
    // bought in turn, each only after the one before it.
    [CreateAssetMenu(fileName = nameof(BackpackCatalog) + "_Default",
        menuName = "Configurations/BackpackModule/" + nameof(BackpackCatalog))]
    public sealed class BackpackCatalog : ScriptableObject {
        [SerializeField] private BackpackTier[] _tiers = Array.Empty<BackpackTier>();

        public IReadOnlyList<BackpackTier> Tiers => _tiers;

        // The levels the shop sells: every one after the starting one.
        public int UpgradeCount => Mathf.Max(_tiers.Length - 1, 0);

        public float PullMultiplierOf(int tier) =>
            tier >= 0 && tier < _tiers.Length ? _tiers[tier].PullMultiplier : 1f;
    }
}
