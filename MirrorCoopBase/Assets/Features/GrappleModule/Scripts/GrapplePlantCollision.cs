using Features.ActiveRagdollModule;
using Features.CharacterMovableModule.Scripts.Body;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.GrappleModule {
    // Every frame on every peer: while a player's feet are planted on a rock, the player's body (its own colliders and
    // the ragdoll's limbs) does not collide with that rock; the plant's hold keeps the body there. The limbs pressed on
    // the rock by the hold kept spinning it (about 9 deg/s past a 2 deg/s cap, 2026-12-17). Put back once the plant ends.
    // The rock turns non-solid only once the body has reached its standing spot: a plant made from afar (the drill
    // plants at any distance) would otherwise let the hold pull the body straight through the rock. It also waits until
    // the body moves slower than Plant Collision Off Speed against the rock, so a body flying in hits the rock first.
    public sealed class GrapplePlantCollision : MonoBehaviour {
        [SerializeField] private PlayerGrapple _grapple;
        [SerializeField] private RagdollBody _ragdoll;

        private GrappleConfiguration _configuration;
        private Collider[] _ownColliders;
        private Collider[] _rockColliders;
        private NetworkIdentity _rock;

        // The body has landed on the rock its feet are planted on and stands there.
        public bool IsStanding => _rock != null;

        [Inject]
        private void InjectDependencies(GrappleConfiguration configuration) =>
            _configuration = configuration;

        private void Awake() {
            _ownColliders = _grapple.GetComponentsInChildren<Collider>(true);
        }

        private void OnDisable() =>
            SetRock(null);

        private void Update() =>
            SetRock(PlantedRock());

        private NetworkIdentity PlantedRock() {
            if (_grapple.TryGetPlant(out Vector3 point, out Vector3 normal) == false
                || _grapple.TryGetAnchorPoint(out _, out NetworkIdentity target) == false)
                return null;

            // Once off, the rock stays non-solid for the rest of the plant.
            if (target == _rock || (HasReachedSpot(point, normal) && HasSettled(target)))
                return target;

            return null;
        }

        private bool HasReachedSpot(Vector3 point, Vector3 normal) {
            IMovableBody body = _grapple.Body;
            if (body == null || _configuration == null)
                return false;

            Vector3 spot = point + normal * _configuration.PlantStandHeight;
            return (body.Position - spot).sqrMagnitude <= _configuration.PlantCollisionOffDistance * _configuration.PlantCollisionOffDistance;
        }

        // The body no longer moves fast against the rock: it has hit the rock and stopped, so the impact played out.
        private bool HasSettled(NetworkIdentity target) {
            IMovableBody body = _grapple.Body;
            Rigidbody rock = target.GetComponent<Rigidbody>();
            Vector3 rockVelocity = rock != null ? rock.GetPointVelocity(body.Position) : Vector3.zero;
            return (body.Velocity - rockVelocity).magnitude <= _configuration.PlantCollisionOffSpeed;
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
