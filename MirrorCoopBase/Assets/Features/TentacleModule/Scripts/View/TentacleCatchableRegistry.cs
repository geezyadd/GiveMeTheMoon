using System.Collections.Generic;
using Features.TentacleModule.Contracts;
using UnityEngine;

namespace Features.TentacleModule.Scripts.View {
    // The bodies on this peer a grabber can catch and the rigidbodies they own, so a part found by physics (a trigger,
    // an overlap) leads to its body.
    public sealed class TentacleCatchableRegistry : ITentacleCatchableRegistry {
        private readonly List<ITentacleCatchable> _catchables = new();
        private readonly Dictionary<Rigidbody, ITentacleCatchable> _byPart = new();

        public IReadOnlyList<ITentacleCatchable> Catchables => _catchables;

        public void Add(ITentacleCatchable catchable) {
            if (catchable == null || _catchables.Contains(catchable))
                return;

            _catchables.Add(catchable);
            RebuildParts();
        }

        public void Remove(ITentacleCatchable catchable) {
            if (_catchables.Remove(catchable))
                RebuildParts();
        }

        public bool TryFindByPart(Rigidbody part, out ITentacleCatchable catchable) {
            catchable = null;
            return part != null && _byPart.TryGetValue(part, out catchable);
        }

        private void RebuildParts() {
            _byPart.Clear();
            foreach (ITentacleCatchable catchable in _catchables) {
                foreach (Rigidbody part in catchable.Parts) {
                    if (part != null)
                        _byPart[part] = catchable;
                }
            }
        }
    }
}
