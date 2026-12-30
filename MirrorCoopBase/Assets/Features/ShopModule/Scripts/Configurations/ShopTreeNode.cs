using System;
using System.Collections.Generic;
using Features.HandWeaponModule.Scripts;
using Features.UpgradeModule;
using UnityEngine;

namespace Features.ShopModule.Scripts.Configurations {
    // One thing a shop tree sells: a hand weapon, or one level of an upgrade.
    [Serializable]
    public sealed class ShopTreeNode {
        [Tooltip("The hand weapon this node sells; leave it empty for an upgrade's level.")]
        [SerializeField] private HandWeaponDefinition _handWeapon;
        [Tooltip("The upgrade this node sells a level of, when it sells no hand weapon.")]
        [SerializeField] private UpgradeDefinition _upgrade;
        [Tooltip("Which level of the upgrade: 1 is the first one that is bought.")]
        [SerializeField, Min(1)] private int _level = 1;
        [Tooltip("The tile's white icon, tinted by the node's state.")]
        [SerializeField] private Sprite _icon;
        [Tooltip("The colour of the branch the node is on.")]
        [SerializeField] private Color _accent = Color.white;
        [Tooltip("Where the node stands: column to the right, row down; negative is fine, the whole tree is centred.")]
        [SerializeField] private Vector2 _cell;
        [Tooltip("The nodes (their places in the list) that must all be bought before this one. A line is drawn from each.")]
        [SerializeField] private int[] _opensAfter = Array.Empty<int>();
        [Tooltip("The crew's level that opens the node in a dive: it stays hidden until the crew has the experience for it " +
            "(DiveProgress). 0: there from the start.")]
        [SerializeField, Min(0)] private int _tier;
        [Tooltip("The node stays hidden until the crew has found this many blueprints in a dive (the prizes of the television's " +
            "mini-games). 0: needs none.")]
        [SerializeField, Min(0)] private int _blueprint;
        [Tooltip("The nodes (their places in the list) that must all be bought before this one is shown at all. Empty: shown, locked or open, as soon as it is in stock.")]
        [SerializeField] private int[] _hiddenUntil = Array.Empty<int>();
        [Tooltip("A goal to save for: shown locked, with the shop level that opens it, already while the ones it opens after are in stock.")]
        [SerializeField] private bool _isGoal;

        public HandWeaponDefinition HandWeapon => _handWeapon;
        public UpgradeDefinition Upgrade => _upgrade;
        public int Level => _level;
        public Sprite Icon => _icon;
        public Color Accent => _accent;
        public Vector2 Cell => _cell;
        public IReadOnlyList<int> OpensAfter => _opensAfter;
        public bool IsHandWeapon => _handWeapon != null;
        public int Tier => _tier;
        public int Blueprint => _blueprint;
        public IReadOnlyList<int> HiddenUntil => _hiddenUntil;
        public bool IsGoal => _isGoal;

        public bool IsInStock(int openTier, int blueprints) =>
            _tier <= openTier && _blueprint <= blueprints;

        public bool SellsUpgrade(UpgradeDefinition upgrade) =>
            IsHandWeapon == false && _upgrade != null && _upgrade.Id == upgrade.Id;
    }
}
