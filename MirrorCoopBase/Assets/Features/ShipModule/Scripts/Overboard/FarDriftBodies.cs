using System.Collections.Generic;
using UnityEngine;

namespace Features.ShipModule.Scripts.Overboard {
    // The marked loose bodies that drift far from every overboard area: nothing happens to them until a zone sees them
    // come near, so each is looked at only once in a while, in its turn (one too far away is removed then).
    public sealed class FarDriftBodies {
        private readonly Dictionary<uint, Rigidbody> _bodies = new();
        private readonly List<uint> _gone = new();
        private int _turn;

        public int Count => _bodies.Count;

        // The body may be skipped now: known as far, in no zone, and not its turn.
        public bool CanSkip(uint netId, ISet<Rigidbody> nearBodies, int turns) {
            if (_bodies.TryGetValue(netId, out Rigidbody body) == false || nearBodies.Contains(body))
                return false;

            return netId % (uint)Mathf.Max(1, turns) != _turn;
        }

        public void Set(uint netId, Rigidbody body, bool isFar) {
            if (isFar)
                _bodies[netId] = body;
            else
                _bodies.Remove(netId);
        }

        public void NextTurn(int turns) {
            _turn = (_turn + 1) % Mathf.Max(1, turns);
            foreach (KeyValuePair<uint, Rigidbody> far in _bodies)
                if (OverboardDriftBody.IsGone(far.Value))
                    _gone.Add(far.Key);

            for (int i = 0; i < _gone.Count; i++)
                _bodies.Remove(_gone[i]);
            _gone.Clear();
        }

        public void Clear() =>
            _bodies.Clear();
    }
}
