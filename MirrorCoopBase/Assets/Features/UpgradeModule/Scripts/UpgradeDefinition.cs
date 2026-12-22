using System;
using System.Collections.Generic;
using UnityEngine;

namespace Features.UpgradeModule {
    // One thing a player can make better, as data: its levels in order, each bought after the one before it. Whoever
    // uses the value refers to this asset and asks that player's IUpgradeLevels for it, so what the value means is up to them.
    [CreateAssetMenu(menuName = "Game/Upgrade Definition", fileName = "UpgradeDefinition")]
    public sealed class UpgradeDefinition : ScriptableObject {
        [Tooltip("Stable id; a build may hold several copies of this asset, so upgrades are told apart by it.")]
        [SerializeField] private string _id;
        [SerializeField] private string _displayName;
        [SerializeField, TextArea] private string _description;
        [Tooltip("How the shop writes a value; {0} is the number.")]
        [SerializeField] private string _valueFormat = "{0:0.##}";
        [SerializeField] private Sprite _icon;
        [SerializeField] private UpgradeLevel[] _levels = Array.Empty<UpgradeLevel>();
        [Tooltip("Bought once for the whole crew (the radio tower): whoever buys a level, every player has it.")]
        [SerializeField] private bool _crewWide;

        public string Id => _id;
        public string DisplayName => _displayName;
        public string Description => _description;
        public Sprite Icon => _icon;
        public IReadOnlyList<UpgradeLevel> Levels => _levels;
        public bool IsCrewWide => _crewWide;

        public string FormatValue(int level) =>
            string.Format(_valueFormat, _levels[level].Value);
    }
}
