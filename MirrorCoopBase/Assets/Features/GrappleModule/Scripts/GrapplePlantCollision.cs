using Features.ActiveRagdollModule;
using Features.CharacterMovableModule.Scripts.Body;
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
        private RockGround _rock;

        // The body has landed on the rock its feet are planted on and stands there.
        public bool IsStanding => _rock.IsThere;

        [Inject]
        private void InjectDependencies(GrappleConfiguration configuration) =>
            _configuration = configuration;

        private void Awake() {
            _ownColliders = _grapple.GetComponentsInChildren<Collider>(true);
        }

        private void OnDisable() =>
            SetRock(RockGround.None);

        private void Update() =>
            SetRock(PlantedRock());

        private RockGround PlantedRock() {
            if (_grapple.TryGetPlant(out Vector3 point, out Vector3 normal) == false
                || _grapple.TryGetRock(out RockGround rock) == false)
                return RockGround.None;

            // Once off, the rock stays non-solid for the rest of the plant.
            if (rock.Equals(_rock) || (HasReachedSpot(point, normal) && HasSettled(rock)))
                return rock;

            return RockGround.None;
        }

        private bool HasReachedSpot(Vector3 point, Vector3 normal) {
            IMovableBody body = _grapple.Body;
            if (body == null || _configuration == null)
                return false;

            Vector3 spot = point + normal * _configuration.PlantStandHeight;
            return (body.Position - spot).sqrMagnitude <= _configuration.PlantCollisionOffDistance * _configuration.PlantCollisionOffDistance;
        }

        // The body no longer moves fast against the rock: it has hit the rock and stopped, so the impact played out.
        private bool HasSettled(RockGround rock) {
            IMovableBody body = _grapple.Body;
            return (body.Velocity - rock.VelocityAt(body.Position)).magnitude <= _configuration.PlantCollisionOffSpeed;
        }

        private void SetRock(RockGround rock) {
            if (rock.Equals(_rock))
                return;

            Ignore(false);
            _rock = rock;
            _rockColliders = rock.IsThere ? rock.Colliders() : null;
            Ignore(true);
        }

        private void Ignore(bool ignore) {
            if (_rockColliders == null)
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
