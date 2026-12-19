using Features.CameraModule.Scripts.Models;
using Features.CameraModule.Scripts.Services;
using Features.CharacterMovableModule.Scripts.Models;
using Features.DiveModule;
using Features.InputModule.Realization.Scripts.Generated;
using Features.WeaponModule.Scripts.Core;
using Features.WeaponModule.Scripts.Network;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.GrappleModule {
    // On the owner's peer. The grapple button (the right mouse button) casts a ray from the camera: a hit hooks the
    // rope there, over the old hook if there was one; a miss, or a hit past the rope's reach, does nothing. A click only hooks: the rope pulls.
    // Held for Plant Hold Seconds on a rock, it also plants the feet at the hook: the player flies there fast and stands
    // on the rock. The release button (Q) lets go of the rope whose hook the player looks at (GrappleReleaseAim), or of
    // the rock its feet are planted on wherever it looks; while it would, it claims the button, so the inventory does not
    // drop the item in the hand. Standing on a rock with the grapple button still held and a drill running, the player
    // hops to another rock kept under the crosshair (GrappleHopAim); the rock it bores is under the crosshair itself.
    // Refused while the controls are blocked or the cursor is free. While the grapple button stays held and the rope is
    // gone (the hooked rock broke), the hook goes to whatever the crosshair finds next, without a new press; letting go
    // of the rope with the release button stops that until the next press.
    public sealed class PlayerGrappleInput : MonoBehaviour {
        // After a hook is asked for, the server's answer is awaited this long before another is asked for, seconds.
        private const float REHOOK_WAIT_SECONDS = 0.25f;

        [SerializeField] private PlayerGrapple _grapple;
        [SerializeField] private GrapplePlantCollision _plant;
        [SerializeField] private WeaponHolderSync _weaponHolder;

        private readonly GrappleHopAim _hopAim = new();
        private GrappleAim _aim;
        private IInputService _inputService;
        private IGameCameraService _gameCameraService;
        private PlayerControlBlockModel _playerControlBlockModel;
        private ReleaseButtonClaimModel _releaseButtonClaimModel;
        private CursorModel _cursorModel;
        private GrappleConfiguration _configuration;
        private bool _isGrappleHeld;
        private float _nextHookTime;
        // The last hook on a rock, which the button still held will plant the feet at (both in the rock's space).
        private NetworkIdentity _plantRock;
        private Vector3 _plantPoint;
        private Vector3 _plantNormal;
        private float _plantTime;

        // The release button would let go of this player's rope now (only ever true on the owner's peer).
        public bool IsReleaseAimed { get; private set; }

        [Inject]
        private void InjectDependencies(IInputService inputService, IGameCameraService gameCameraService,
            PlayerControlBlockModel playerControlBlockModel, ReleaseButtonClaimModel releaseButtonClaimModel,
            CursorModel cursorModel, GrappleConfiguration configuration) {
            _inputService = inputService;
            _gameCameraService = gameCameraService;
            _playerControlBlockModel = playerControlBlockModel;
            _releaseButtonClaimModel = releaseButtonClaimModel;
            _cursorModel = cursorModel;
            _configuration = configuration;
        }

        private void Start() {
            _aim = new GrappleAim(_configuration, _grapple.netIdentity);
            _inputService.HandHold.Started += OnGrapplePressed;
            _inputService.HandHold.Canceled += OnGrappleReleased;
            _inputService.Release.Started += OnReleasePressed;
        }

        private void OnDestroy() {
            _inputService.HandHold.Started -= OnGrapplePressed;
            _inputService.HandHold.Canceled -= OnGrappleReleased;
            _inputService.Release.Started -= OnReleasePressed;
            SetReleaseAimed(false);
        }

        private void Update() {
            if (_grapple.isOwned == false)
                return;

            Camera camera = _gameCameraService.OutputCamera;
            bool isAimed = IsInputAllowed() && camera != null &&
                _grapple.TryGetAnchorPoint(out Vector3 anchorPoint, out NetworkIdentity _) &&
                (_grapple.Anchor.IsPlanted || GrappleReleaseAim.IsAimed(camera.transform.position,
                    camera.transform.forward, anchorPoint, _configuration.ReleaseAimAngle));
            SetReleaseAimed(isAimed);
            RehookWhileHeld(camera);
            HopWhileDrilling(camera);
            PlantWhileHeld();
        }

        // Still held long enough after the hook on a rock: fly there and stand on it. Once a hook.
        private void PlantWhileHeld() {
            if (_plantRock == null || _isGrappleHeld == false || Time.time < _plantTime || IsInputAllowed() == false
                || _grapple.Anchor.TargetNetId != _plantRock.netId)
                return;

            _grapple.RequestPlant(_plantPoint, _plantNormal);
            _plantRock = null;
        }

        // The rope is gone with the button still held: hook what the crosshair finds now.
        private void RehookWhileHeld(Camera camera) {
            if (_isGrappleHeld == false || _grapple.Anchor.IsHooked || Time.time < _nextHookTime
                || IsInputAllowed() == false || camera == null)
                return;

            TryHook(camera.transform);
        }

        private void HopWhileDrilling(Camera camera) {
            if (_isGrappleHeld == false || _plant.IsStanding == false || IsDrillRunning() == false
                || IsInputAllowed() == false || camera == null) {
                _hopAim.Reset();
                return;
            }

            // The exact line first: the aim assist must not pull the crosshair onto the rock underfoot, nor off it.
            Transform view = camera.transform;
            bool isAimed = _aim.TryExact(view, out RaycastHit hit) || _aim.TryAim(view, out hit);
            uint aimedRock = isAimed && TryGetRock(hit, out NetworkIdentity rock) ? rock.netId : 0;
            if (isAimed && _grapple.IsInReach(hit.point) == false)
                aimedRock = 0;
            if (_hopAim.Step(_grapple.Anchor.TargetNetId, aimedRock, Time.deltaTime, _configuration.HopAimSeconds))
                Hook(hit, 0f);
        }

        private bool IsDrillRunning() {
            IWeapon weapon = _weaponHolder.Weapon;
            return weapon != null && weapon.Definition.HopsToAimedRock && _weaponHolder.OwnerIsTriggerHeld;
        }

        private static bool TryGetRock(RaycastHit hit, out NetworkIdentity rock) {
            rock = hit.collider.GetComponentInParent<NetworkIdentity>();
            return rock != null && rock.TryGetComponent(out DiveAsteroid _);
        }

        private bool IsInputAllowed() =>
            _playerControlBlockModel.IsBlocked == false && _cursorModel.IsFreeCursorRequested == false;

        private void SetReleaseAimed(bool isAimed) {
            if (isAimed == IsReleaseAimed)
                return;

            IsReleaseAimed = isAimed;
            _releaseButtonClaimModel.SetClaimed(isAimed);
        }

        private void OnReleasePressed() {
            if (_grapple.isOwned == false || IsReleaseAimed == false)
                return;

            _grapple.RequestRelease();
            _isGrappleHeld = false;
            _plantRock = null;
        }

        private void OnGrapplePressed() {
            if (_grapple.isOwned == false)
                return;

            _isGrappleHeld = true;
            Camera camera = _gameCameraService.OutputCamera;
            if (IsInputAllowed() && camera != null)
                TryHook(camera.transform);
        }

        private void OnGrappleReleased() {
            _isGrappleHeld = false;
            _plantRock = null;
        }

        private void TryHook(Transform view) {
            if (_aim.TryAim(view, out RaycastHit hit) && _grapple.IsInReach(hit.point))
                Hook(hit, _configuration.PlantHoldSeconds);
        }

        // Hooks the rope there; on a rock the feet are planted too once the button has stayed held for the delay.
        private void Hook(RaycastHit hit, float plantDelay) {
            bool isRock = TryGetRock(hit, out NetworkIdentity target);
            Vector3 point = target != null ? target.transform.InverseTransformPoint(hit.point) : hit.point;
            _grapple.RequestHook(target, point);
            _plantRock = isRock ? target : null;
            _plantPoint = point;
            _plantNormal = isRock ? target.transform.InverseTransformDirection(hit.normal) : Vector3.zero;
            _plantTime = Time.time + plantDelay;
            _nextHookTime = Time.time + REHOOK_WAIT_SECONDS;
        }
    }
}
