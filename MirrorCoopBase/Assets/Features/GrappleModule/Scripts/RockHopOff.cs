using UnityEngine;

namespace Features.GrappleModule {
    // The small hop off the rock a player stands on, along its surface's normal, once the rope to another rock is out: the
    // rope pulls from about its top (GrappleAnchor.PullTime). The owner's peer, each physics step.
    public sealed class RockHopOff {
        private readonly GrappleHop _hop = new();

        private Vector3 _normal;
        private double _hookBefore;
        private bool _isAsked;
        private bool _isHopping;

        // Hooked from a rock just now; hookBefore: the hook the feet are planted by, the hop waits until the new one replaces it.
        public void Ask(Vector3 normal, double hookBefore) {
            _normal = normal;
            _hookBefore = hookBefore;
            _isAsked = true;
        }

        public void Cancel() {
            _isAsked = false;
            _isHopping = false;
        }

        public void Step(PlayerGrapple grapple, GrappleConfiguration configuration, float deltaTime) {
            if (_isAsked && grapple.Anchor.PullTime.Equals(_hookBefore) == false) {
                _isAsked = false;
                _isHopping = grapple.IsWaitingToPull;
                if (_isHopping)
                    grapple.Body.AddVelocityChange(_normal * _hop.Begin(configuration.RockHopOffHeight, configuration.LaunchHopBraking));
                return;
            }

            if (_isHopping == false)
                return;

            float taken = _hop.Step(configuration.LaunchHopBraking, deltaTime);
            _isHopping = taken > 0f;
            grapple.Body.AddVelocityChange(-_normal * taken);
        }
    }
}
