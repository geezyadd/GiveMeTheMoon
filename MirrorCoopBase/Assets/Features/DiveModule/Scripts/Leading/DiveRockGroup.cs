using System.Collections.Generic;
using Features.ExplosionModule.Contracts;
using UnityEngine;

namespace Features.DiveModule.Leading {
    // Server: rocks something leads together (the black hole, the binding bomb). While they are in the group they pass
    // through each other and no explosion's wave throws them (the group is their receiver and ignores the hit).
    public sealed class DiveRockGroup : IExplosionReceiver {
        // Rocks that overlap when the group ends part softly, m/s.
        private const float PART_SPEED = 1.5f;

        private readonly List<Rigidbody> _bodies = new();
        private readonly Dictionary<Rigidbody, List<Collider>> _colliders = new();
        private readonly IExplosionReceiverRegistry _receivers;

        public DiveRockGroup(Vector3 center, IExplosionReceiverRegistry receivers) {
            Center = center;
            _receivers = receivers;
        }

        public Vector3 Center { get; }
        public IReadOnlyList<Rigidbody> Parts => _bodies;

        public void ReceiveExplosion(ExplosionHit hit) {
        }

        public void Add(Rigidbody body) {
            List<Collider> colliders = new();
            foreach (Collider collider in body.GetComponentsInChildren<Collider>())
                if (collider.isTrigger == false)
                    colliders.Add(collider);

            foreach (List<Collider> others in _colliders.Values)
                SetPassing(colliders, others, true);

            // The registry reads the parts when a receiver is added.
            _receivers.Remove(this);
            _colliders.Add(body, colliders);
            _bodies.Add(body);
            _receivers.Add(this);
        }

        // For a rock that is gone. Its object comes back as another rock, solid to these ones.
        public void Forget(Rigidbody body) {
            if (_colliders.Remove(body, out List<Collider> gone))
                foreach (List<Collider> others in _colliders.Values)
                    SetPassing(gone, others, false);
            _bodies.Remove(body);
        }

        public void End() {
            _receivers.Remove(this);
            for (int i = 0; i < _bodies.Count; i++) {
                if (_bodies[i] == null)
                    continue;

                if (_bodies[i].gameObject.activeInHierarchy)
                    _bodies[i].maxDepenetrationVelocity = PART_SPEED;
                for (int other = 0; other < i; other++)
                    SetPassing(_colliders[_bodies[i]], _colliders[_bodies[other]], false);
            }

            _bodies.Clear();
            _colliders.Clear();
        }

        private static void SetPassing(List<Collider> one, List<Collider> other, bool isPassing) {
            for (int i = 0; i < one.Count; i++)
                for (int j = 0; j < other.Count; j++)
                    if (one[i] != null && other[j] != null)
                        Physics.IgnoreCollision(one[i], other[j], isPassing);
        }
    }
}
