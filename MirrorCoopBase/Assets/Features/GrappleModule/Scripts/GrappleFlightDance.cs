using Features.PlayerAnimationModule;
using UnityEngine;
using Zenject;

namespace Features.GrappleModule {
    // Every frame on every peer: tells the player's animation how long the rope still has to pull the player to its rock,
    // so a long flight shows a flight pose from its start, and which hook it flies on, so each gets a random pose; let go of the rope, it flies on in the usual pose.
    public sealed class GrappleFlightDance : MonoBehaviour {
        [SerializeField] private PlayerGrapple _grapple;
        [SerializeField] private PlayerAnimationDriver _animation;

        private GrappleConfiguration _configuration;

        [Inject]
        private void InjectDependencies(GrappleConfiguration configuration) =>
            _configuration = configuration;

        private void OnDisable() {
            _animation.FlightSecondsLeft = 0f;
            _animation.IsFlightPoseHeldBack = false;
        }

        private void Update() {
            if (_configuration == null)
                return;

            _animation.FlightSecondsLeft = _grapple.FlightSecondsLeft;
            _animation.FlightSeed = _grapple.Anchor.PullTime.GetHashCode();
            RockFlightPlan plan = _grapple.FlightPlan;
            _animation.IsFlightPoseHeldBack = _grapple.TryGetPlant(out _, out _)
                                              && (plan.IsFor(_grapple.Anchor.PullTime) == false || plan.HasPose == false
                                                  || _grapple.FlightSecondsLeft <= _configuration.PlantLandingTurnSeconds
                                                  + _configuration.PoseEndBeforeFeetSeconds);
        }
    }
}
