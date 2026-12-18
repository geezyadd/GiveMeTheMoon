using System.Collections.Generic;
using UnityEngine;

namespace Features.GrappleModule {
    // A rock's solid surface a player walks on: its convex colliders, at the pose the rock has now. The body's centre
    // slides at a fixed height over the surface and the feet are the nearest point under it, so round an edge the normal
    // turns smoothly instead of jumping from face to face.
    public sealed class RockWalkSurface {
        private readonly List<Collider> _colliders = new();

        public IReadOnlyList<Collider> Colliders => _colliders;
        public bool IsWalkable => _colliders.Count > 0;

        public void Set(GameObject rock) {
            _colliders.Clear();
            if (rock == null)
                return;

            foreach (Collider rockCollider in rock.GetComponentsInChildren<Collider>())
                if (rockCollider.isTrigger == false && (rockCollider is not MeshCollider mesh || mesh.convex))
                    _colliders.Add(rockCollider);
        }

        // Moves the standing place by a step along the surface; false when there is no surface under it (it stays).
        public bool TryStep(ref Vector3 point, ref Vector3 normal, Vector3 step, float standHeight) {
            Vector3 centre = point + normal * standHeight + step;
            float nearest = float.MaxValue;
            Vector3 foot = point;
            foreach (Collider rockCollider in _colliders) {
                if (rockCollider == null || rockCollider.enabled == false)
                    continue;

                Transform pose = rockCollider.transform;
                Vector3 candidate = Physics.ClosestPoint(centre, rockCollider, pose.position, pose.rotation);
                float distance = Vector3.Distance(candidate, centre);
                if (distance >= nearest)
                    continue;

                nearest = distance;
                foot = candidate;
            }

            // A centre inside the rock is its own nearest point: no normal to stand along.
            if (nearest < 0.01f || nearest > standHeight * 3f)
                return false;

            point = foot;
            normal = (centre - foot) / nearest;
            return true;
        }
    }
}
