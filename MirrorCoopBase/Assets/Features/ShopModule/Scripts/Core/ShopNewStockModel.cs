using System.Collections.Generic;

namespace Features.ShopModule.Scripts.Core {
    // Which shop nodes that a new tier opened this player has already looked at; the others blink. Local to the peer.
    public sealed class ShopNewStockModel {
        private readonly HashSet<string> _seen = new();

        public bool IsSeen(string tree, int node) =>
            _seen.Contains(Key(tree, node));

        public void MarkSeen(string tree, int node) =>
            _seen.Add(Key(tree, node));

        public void Clear() =>
            _seen.Clear();

        private static string Key(string tree, int node) =>
            tree + "/" + node;
    }
}
