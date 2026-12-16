using Features.ActiveRagdollModule;
using Mirror;
using UnityEngine;

namespace Features.GrappleModule {
    // Every frame on every peer: while a player's feet are planted on a rock, the player's body (its own colliders and
    // the ragdoll's limbs) does not collide with that rock; the plant's hold keeps the body there. The limbs pressed on
    // the rock by the hold kept spinning it (about 9 deg/s past a 2 deg/s cap, 2026-12-17). Put back once the plant ends.
    public sealed class GrapplePlantCollision : MonoBehaviour {
        [SerializeField] private PlayerGrapple _grapple;
        [SerializeField] private RagdollBody _ragdoll;

        private Collider[] _ownColliders;
        private Collider[] _rockColliders;
        private NetworkIdentity _rock;

        private void Awake() =>
            _ownColliders = _grapple.GetComponentsInChildren<Collider>(true);

        private void OnDisable() =>
            SetRock(null);

        private void Update() =>
            SetRock(PlantedRock());

        private NetworkIdentity PlantedRock() {
            if (_grapple.TryGetPlant(out _, out _) == false
                || _grapple.TryGetAnchorPoint(out _, out NetworkIdentity target) == false)
                return null;

            return target;
        }

        private void SetRock(NetworkIdentity rock) {
            if (rock == _rock)
                return;

            Ignore(false);
            _rock = rock;
            _rockColliders = rock != null ? rock.GetComponentsInChildren<Collider>() : null;
            Ignore(true);
        }

        private void Ignore(bool ignore) {
            if (_rock == null || _rockColliders == null)
                return;

            foreach (Collider rockCollider in _rockColliders) {
                if (rockCollider == null || rockCollider.isTrigger)
                    continue;

                if (_ragdoll != null)
                    _ragdoll.IgnoreCollisionsWith(rockCollider, ignore);

                foreach (Collider own in _ownColliders)
                    if (own != null && own.isTrigger == false)
                        Physics.IgnoreCollision(own, rockCollider, ignore);
            }
        }
    }
}
