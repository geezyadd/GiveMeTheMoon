using Features.CharacterMovableModule.Scripts;
using Features.FloatingControllerModule;
using Features.PlayerBodyModule;
using Features.ShipModule.Scripts.Riding;
using UnityEngine;

namespace Features.PlaneModule {
    // Keeps the player's own body for the ride: it sleeps and is not drawn, and the capsule goes along with the spot it is
    // given, so everything that looks at the player (the crew, the air, the rocks near them) finds them in the plane.
    public sealed class PlaneSeat {
        private readonly CharacterMovableBase _movable;
        private readonly PlayerRagdollBody _ragdollBody;
        private readonly ShipRideBody _rideBody;

        public PlaneSeat(CharacterMovableBase movable, PlayerRagdollBody ragdollBody, FloatingController floating) {
            _movable = movable;
            _ragdollBody = ragdollBody;
            _rideBody = new ShipRideBody(movable.transform, movable.Body, floating);
        }

        // The body falls asleep first: it hands the capsule back, and only then the seat takes it.
        public void Take(Transform seat) {
            _ragdollBody.SetSuspended(true);
            _rideBody.Attach(seat, Vector3.zero);
            _movable.SetHeld(true);
        }

        public void Follow(Transform seat) =>
            _rideBody.PlaceAt(seat, Vector3.zero);

        // A dead player's body stays asleep: the life state wakes it when they come back.
        public void Release(Vector3 velocity, bool wakesBody) {
            _rideBody.Detach(true, velocity);
            _movable.SetHeld(false);
            if (wakesBody)
                _ragdollBody.SetSuspended(false);
        }
    }
}
