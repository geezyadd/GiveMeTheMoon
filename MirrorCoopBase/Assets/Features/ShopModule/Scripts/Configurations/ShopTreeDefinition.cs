using System;
using System.Collections.Generic;
using Features.HandWeaponModule.Scripts;
using Features.UpgradeModule;
using UnityEngine;

namespace Features.ShopModule.Scripts.Configurations {
    // A shop tab's tree: what it sells, where each node stands and what has to be bought before it. A new node is a new
    // entry here, no code; what it sells must be in the shop's catalog too.
    [CreateAssetMenu(fileName = "ShopTree", menuName = "Configurations/ShopModule/" + nameof(ShopTreeDefinition))]
    public sealed class ShopTreeDefinition : ScriptableObject {
        [SerializeField] private ShopTreeNode[] _nodes = Array.Empty<ShopTreeNode>();

        public IReadOnlyList<ShopTreeNode> Nodes => _nodes;

        // The level of the crew that opens the first of its nodes.
        public int FirstTier {
            get {
                int first = int.MaxValue;
                foreach (ShopTreeNode node in _nodes)
                    first = Mathf.Min(first, node.Tier);

                return first;
            }
        }

        public bool SellsHandWeapon(HandWeaponDefinition handWeapon) {
            foreach (ShopTreeNode node in _nodes)
                if (node.HandWeapon == handWeapon)
                    return true;

            return false;
        }

        public bool SellsUpgrade(UpgradeDefinition upgrade) {
            foreach (ShopTreeNode node in _nodes)
                if (node.SellsUpgrade(upgrade))
                    return true;

            return false;
        }
    }
}
