using Features.PlayerAnimationModule;
using Mirror;
using UnityEngine;

namespace Features.GrappleModule {
    // Every frame on every peer: the player may show the flight dance only while its rope pulls it to a rock; let go of
    // the rope, it flies on in the usual pose.
    public sealed class GrappleFlightDance : MonoBehaviour {
        [SerializeField] private PlayerGrapple _grapple;
        [SerializeField] private PlayerAnimationDriver _animation;

        private void OnDisable() =>
            _animation.CanDanceInFlight = false;

        private void Update() =>
            _animation.CanDanceInFlight = _grapple.TryGetAnchorPoint(out _, out NetworkIdentity rock) && rock != null;
    }
}
