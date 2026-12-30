using Features.ActiveRagdollModule;
using Features.CameraModule.Scripts;
using Features.CameraModule.Scripts.Services;
using Features.CharacterMovableModule.Scripts;
using Features.CharacterMovableModule.Scripts.MovementControls;
using Features.FloatingControllerModule;
using Features.PlayerAnimationModule;
using UnityEngine;

namespace Features.PlayerBodyModule {
    // Where the player's body faces for the look it is shown with: standing, it comes round after the look (BodyTurn). Its
    // own player in first person sees it turn with the look: the hand and what it holds hang on the shoulders and
    // would fall behind the aim.
    public sealed class StandingBodyTurn {
        private readonly CharacterMovableBase _movable;
        private readonly RagdollGroundSensor _ground;
        private readonly IGameCameraService _cameras;
        private readonly PlayerAnimationConfiguration _configuration;
        private readonly BodyTurn _turn = new();

        private ICarrier _carrier;

        public StandingBodyTurn(CharacterMovableBase movable, RagdollGroundSensor ground, IGameCameraService cameras,
            PlayerAnimationConfiguration configuration) {
            _movable = movable;
            _ground = ground;
            _cameras = cameras;
            _configuration = configuration;
        }

        public float Step(float lookYaw, float deltaTime) {
            if (_movable.IsHeld || IsSeenFromInside()) {
                _turn.Reset();
                return lookYaw;
            }

            ICarrier carrier = _movable.DrivenBody?.Rider?.Carrier;
            if (carrier != _carrier)
                _turn.ForgetLook();

            _carrier = carrier;
            float carrierYaw = carrier != null ? carrier.DrawnRotation.eulerAngles.y : 0f;
            _turn.Step(lookYaw - carrierYaw, IsStanding(), _configuration.BodyTurn, deltaTime);
            return lookYaw + _turn.Behind;
        }

        private bool IsSeenFromInside() =>
            _movable.isLocalPlayer && _cameras.ActiveId == CameraIds.FPCamera;

        private bool IsStanding() {
            IMovementControls controls = _movable.ActiveControls;
            bool isWalking = controls != null && controls.ReadWish().magnitude > _configuration.ForwardIdleCutoff;
            return isWalking == false && _ground.IsGrounded && _movable.SurfaceStance.IsActive == false
                   && _movable.FloorLanding.IsActive == false;
        }
    }
}
