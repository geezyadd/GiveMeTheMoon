using Features.CameraModule.Contracts;
using Features.CharacterMovableModule.Scripts.Body;
using Features.DiveModule;
using Features.PlayerAnimationModule;
using Features.WeaponModule.Contracts;
using UnityEngine;
using Zenject;

namespace Features.GrappleModule {
    // On the owner's peer, a dive rock bursting near the player is felt: the burst pushes the body away from it, jolts
    // the view away from it, shakes the screen and, when the player's own drill broke it, holds the body's pose for a moment (a hit stop).
    // All of it fades with the distance and scales with the rock's size (the dive field's "Break feel" numbers).
    public sealed class GrappleRockBreakReaction : MonoBehaviour {
        // A drill bite this recent, this near the rock, counts as the blow that broke it.
        private const float OWN_BITE_SECONDS = 0.3f;
        private const float SIZE_SCALE_MIN = 0.5f;
        private const float SIZE_SCALE_MAX = 2f;
        private const float KICK_ROLL_SHARE = 0.5f;

        [SerializeField] private PlayerGrapple _grapple;
        [SerializeField] private PlayerAnimationDriver _animation;

        private DiveRockBreakModel _breakModel;
        private DiveAsteroidFieldConfiguration _configuration;
        private ICameraKickService _cameraKick;
        private ICameraShakeService _cameraShake;
        private ILocalViewDirectionSource _view;
        private LocalDrillBiteModel _biteModel;
        private Vector3 _lastBitePoint;
        private float _lastBiteTime = float.NegativeInfinity;

        [Inject]
        private void InjectDependencies(DiveRockBreakModel breakModel, DiveAsteroidFieldConfiguration configuration,
            ICameraKickService cameraKick, ILocalViewDirectionSource view, LocalDrillBiteModel biteModel,
            [InjectOptional] ICameraShakeService cameraShake) {
            _cameraShake = cameraShake;
            _breakModel = breakModel;
            _configuration = configuration;
            _cameraKick = cameraKick;
            _view = view;
            _biteModel = biteModel;
        }

        // After injection, which may come after OnEnable on a spawned player.
        private void Start() {
            if (_breakModel != null)
                _breakModel.Broke += OnBroke;
            if (_biteModel != null)
                _biteModel.Bitten += OnBitten;
        }

        private void OnDestroy() {
            if (_breakModel != null)
                _breakModel.Broke -= OnBroke;
            if (_biteModel != null)
                _biteModel.Bitten -= OnBitten;
        }

        private void OnBitten(Vector3 point, Vector3 normal) {
            _lastBitePoint = point;
            _lastBiteTime = Time.time;
        }

        private void OnBroke(DiveRockBreak rockBreak) {
            Vector3 point = rockBreak.Point;
            float size = rockBreak.Size;
            if (_grapple == null || _grapple.isOwned == false || _configuration == null)
                return;

            IMovableBody body = _grapple.Body;
            if (body == null)
                return;

            Vector3 away = body.Position - point;
            float distance = away.magnitude;
            float reach = _configuration.BreakReachPerMeter * size;
            if (reach <= 0f || distance > reach)
                return;

            float falloff = 1f - Mathf.SmoothStep(0f, 1f, distance / reach);
            float sizeScale = Mathf.Clamp(size / _configuration.BreakReferenceSize, SIZE_SCALE_MIN, SIZE_SCALE_MAX);
            float strength = falloff * sizeScale;
            Vector3 direction = distance > 0.0001f ? away / distance : Vector3.up;

            if (body.IsKinematic == false)
                body.AddVelocityChange(direction * (_configuration.BreakRecoilSpeed * strength));

            Kick(point - body.Position, strength);
            if (_cameraShake != null && _configuration.BreakShake != null)
                _cameraShake.AddShake(_configuration.BreakShake, strength);

            bool isOwnBlow = Time.time - _lastBiteTime <= OWN_BITE_SECONDS
                             && (_lastBitePoint - point).magnitude <= size;
            if (isOwnBlow && _animation != null)
                _animation.HoldPose(_configuration.BreakHitStopSeconds);
        }

        // The view jolts away from the break: up when it is in front, to the side it is not on, with a little roll.
        private void Kick(Vector3 toBreak, float strength) {
            if (_cameraKick == null || _view == null || strength <= 0f)
                return;

            Vector3 toward = toBreak.sqrMagnitude > 0.0001f ? toBreak.normalized : _view.Forward;
            float ahead = Vector3.Dot(toward, _view.Forward);
            float side = Vector3.Dot(toward, _view.Right);
            float degrees = _configuration.BreakKickDegrees * strength;
            var euler = new Vector3(-Mathf.Max(ahead, 0.35f) * degrees, -side * degrees,
                side * degrees * KICK_ROLL_SHARE);
            _cameraKick.AddKick(euler, _configuration.BreakKickSeconds);
        }
    }
}
