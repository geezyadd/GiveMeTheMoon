using Features.PlayerAnimationModule;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.GrappleModule {
    // Every frame on every peer: tells the player's animation how long the rope still has to pull the player to its rock,
    // so a long flight dances from its start; let go of the rope, it flies on in the usual pose.
    public sealed class GrappleFlightDance : MonoBehaviour {
        [SerializeField] private PlayerGrapple _grapple;
        [SerializeField] private PlayerAnimationDriver _animation;

        private GrappleRope _rope;

        [Inject]
        private void InjectDependencies(GrappleRope rope) =>
            _rope = rope;

        private void OnDisable() =>
            _animation.FlightSecondsLeft = 0f;

        private void Update() =>
            _animation.FlightSecondsLeft = ReadSecondsLeft();

        private float ReadSecondsLeft() {
            if (_grapple.IsPulling == false || _grapple.TryGetAnchorPoint(out Vector3 point, out NetworkIdentity rock) == false || rock == null)
                return 0f;

            Vector3 toAnchor = point - _grapple.Origin;
            float closingSpeed = Vector3.Dot(_grapple.Body.Velocity, toAnchor.normalized);
            return GrappleRope.FlightSeconds(toAnchor.magnitude, closingSpeed, _rope.ReelSpeedOf(_grapple.Reach));
        }
    }
}
