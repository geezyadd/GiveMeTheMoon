using System.Collections.Generic;
using UnityEngine;

namespace Features.CameraModule.Scripts.Models {
    // The solid convex colliders the third-person camera must not enter or stand behind: those of the rock the local
    // player walks on (GrappleModule's GrappleRockWalk sets them). Empty by default. Local.
    public sealed class CameraObstacleModel {
        private readonly List<Collider> _colliders = new();

        public IReadOnlyList<Collider> Colliders => _colliders;

        public void Set(IReadOnlyList<Collider> colliders) {
            _colliders.Clear();
            _colliders.AddRange(colliders);
        }

        public void Clear() =>
            _colliders.Clear();
    }
}
