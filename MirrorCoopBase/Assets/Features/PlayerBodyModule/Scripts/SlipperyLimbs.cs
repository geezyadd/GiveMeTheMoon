using System;
using System.Collections.Generic;
using Features.ActiveRagdollModule;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Features.PlayerBodyModule {
    // Takes the limbs' friction away while the body slides over the floor: lying on it they would grip it and stop the
    // body at once. The landing's own soft brake slows it instead.
    public sealed class SlipperyLimbs : IDisposable {
        private readonly List<Collider> _colliders = new();
        private readonly List<PhysicsMaterial> _ownMaterials = new();
        private readonly PhysicsMaterial _slippery = new("SlipperyLimb") {
            dynamicFriction = 0f,
            staticFriction = 0f,
            bounciness = 0f,
            frictionCombine = PhysicsMaterialCombine.Minimum,
            bounceCombine = PhysicsMaterialCombine.Minimum
        };

        private bool _isSlippery;

        public SlipperyLimbs(RagdollBody body) {
            foreach (RagdollLimb limb in body.Limbs)
                foreach (Collider limbCollider in limb.Colliders) {
                    _colliders.Add(limbCollider);
                    _ownMaterials.Add(limbCollider.sharedMaterial);
                }
        }

        public void Set(bool isSlippery) {
            if (isSlippery == _isSlippery)
                return;

            _isSlippery = isSlippery;
            for (int i = 0; i < _colliders.Count; i++)
                if (_colliders[i] != null)
                    _colliders[i].sharedMaterial = isSlippery ? _slippery : _ownMaterials[i];
        }

        public void Dispose() =>
            Object.Destroy(_slippery);
    }
}
