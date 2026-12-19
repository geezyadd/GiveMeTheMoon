using System.Collections.Generic;
using UnityEngine;

namespace Features.ShopModule.Scripts.UI {
    // Where a tree's node stands (column, row) and the nodes lines come to it from.
    public readonly struct ShopTreeNodePlace {
        public Vector2 Cell { get; }
        public IReadOnlyList<int> OpensAfter { get; }

        public ShopTreeNodePlace(Vector2 cell, IReadOnlyList<int> opensAfter) {
            Cell = cell;
            OpensAfter = opensAfter;
        }
    }
}
