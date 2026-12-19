using System.Collections.Generic;

namespace Features.ShopModule.Scripts.Core {
    // What each buyer has bought and the trader has not thrown yet. Nothing is thrown while the buyer's shop window is
    // open; after it closes the items come one by one.
    public sealed class ShopThrowQueue<TOrder> {
        private readonly Dictionary<uint, Queue<TOrder>> _orders = new();
        private readonly Dictionary<uint, float> _nextTimes = new();
        private readonly HashSet<uint> _shopping = new();

        public void Add(uint buyer, TOrder order) {
            if (_orders.TryGetValue(buyer, out Queue<TOrder> orders) == false)
                _orders.Add(buyer, orders = new Queue<TOrder>());

            orders.Enqueue(order);
        }

        public void OpenShop(uint buyer) =>
            _shopping.Add(buyer);

        // The first item is thrown this long after the window closed.
        public void CloseShop(uint buyer, float time, float delaySeconds) {
            if (_shopping.Remove(buyer))
                _nextTimes[buyer] = time + delaySeconds;
        }

        // One item whose time has come; false when there is none now.
        public bool TryTake(float time, float gapSeconds, out TOrder order) {
            foreach ((uint buyer, Queue<TOrder> orders) in _orders) {
                if (_shopping.Contains(buyer) || (_nextTimes.TryGetValue(buyer, out float next) && time < next))
                    continue;

                order = orders.Dequeue();
                _nextTimes[buyer] = time + gapSeconds;
                if (orders.Count == 0)
                    _orders.Remove(buyer);

                return true;
            }

            order = default;
            return false;
        }

        public void Clear() {
            _orders.Clear();
            _nextTimes.Clear();
            _shopping.Clear();
        }
    }
}
