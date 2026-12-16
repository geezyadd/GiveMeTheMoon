using Features.CharacterMovableModule.Scripts.Body;
using UnityEngine;
using Zenject;

namespace Features.GrappleModule {
    // Each physics step on the owner's peer, a player whose feet are planted on the hooked rock is held at its standing
    // spot: the planted point plus the stand height along the surface's normal, riding the rock as it drifts and turns
    // (GrapplePlantSpring). Copies follow their owner's packets.
    public sealed class GrapplePlantHold : MonoBehaviour {
        // How fast the planted point's measured speed settles, seconds (a client sees the rock move once a frame).
        private const float SPOT_SPEED_SECONDS = 0.1f;

        [SerializeField] private PlayerGrapple _grapple;

        private GrappleConfiguration _configuration;
        private Vector3 _lastSpot;
        private Vector3 _spotVelocity;
        private bool _hasSpot;

        [Inject]
        private void InjectDependencies(GrappleConfiguration configuration) =>
            _configuration = configuration;

        private void OnDisable() =>
            _hasSpot = false;

        private void FixedUpdate() {
            if (_configuration == null || _grapple.isOwned == false
                || _grapple.TryGetPlant(out Vector3 point, out Vector3 normal) == false) {
                _hasSpot = false;
                return;
            }

            IMovableBody body = _grapple.Body;
            if (body == null || body.IsKinematic) {
                _hasSpot = false;
                return;
            }

            Vector3 spot = point + normal * _configuration.PlantStandHeight;
            float deltaTime = Time.fixedDeltaTime;
            if (_hasSpot) {
                Vector3 measured = (spot - _lastSpot) / deltaTime;
                _spotVelocity = Vector3.Lerp(_spotVelocity, measured, 1f - Mathf.Exp(-deltaTime / SPOT_SPEED_SECONDS));
            } else {
                _spotVelocity = Vector3.zero;
            }

            _lastSpot = spot;
            _hasSpot = true;
            body.AddAcceleration(GrapplePlantSpring.Acceleration(body.Position, body.Velocity, spot, _spotVelocity,
                _configuration.PlantStiffness, _configuration.PlantDamping, _configuration.PlantMaxAcceleration));
        }
    }
}
