using Features.CameraModule.Scripts.Models;
using Features.CameraModule.Scripts.Services;
using Features.CharacterMovableModule.Scripts.Models;
using Features.DiveModule;
using Features.InputModule.Realization.Scripts.Generated;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.GrappleModule {
    // On the owner's peer. A press of the grapple button (the right mouse button) casts a ray from the camera: a hit
    // hooks the rope there, over the old hook if there was one; a miss, or a hit past the rope's reach, only throws the
    // rope out and back (GrappleMiss) and leaves the old hook. Every hook takes a press of its own. A click only hooks:
    // the rope pulls. Held for Plant Hold Seconds on a rock, it also plants the feet at the hook: the player flies there
    // fast and stands on the rock. The release button (R, the Reload action: nothing in the dive reloads) lets go of the
    // rope at once, wherever it is hooked and wherever the player looks. Refused while the controls are blocked or the
    // cursor is free.
    public sealed class PlayerGrappleInput : MonoBehaviour {
        // Where a shot into the empty is aimed along the view, metres: far enough for the rope to look straight.
        private const float EMPTY_AIM_DISTANCE = 500f;

        [SerializeField] private PlayerGrapple _grapple;
        [SerializeField] private GrappleMiss _miss;
        [SerializeField] private GrappleLaunch _launch;

        private GrappleAim _aim;
        private IInputService _inputService;
        private IGameCameraService _gameCameraService;
        private PlayerControlBlockModel _playerControlBlockModel;
        private CursorModel _cursorModel;
        private GrappleConfiguration _configuration;
        private bool _isGrappleHeld;
        // The last hook on a rock, which the button still held will plant the feet at (both in the rock's space).
        private NetworkIdentity _plantRock;
        private Vector3 _plantPoint;
        private Vector3 _plantNormal;
        private float _plantTime;

        [Inject]
        private void InjectDependencies(IInputService inputService, IGameCameraService gameCameraService,
            PlayerControlBlockModel playerControlBlockModel, CursorModel cursorModel, GrappleConfiguration configuration) {
            _inputService = inputService;
            _gameCameraService = gameCameraService;
            _playerControlBlockModel = playerControlBlockModel;
            _cursorModel = cursorModel;
            _configuration = configuration;
        }

        private void Start() {
            _aim = new GrappleAim(_configuration, _grapple.netIdentity);
            _inputService.HandHold.Started += OnGrapplePressed;
            _inputService.HandHold.Canceled += OnGrappleReleased;
            _inputService.Reload.Started += OnReleasePressed;
        }

        private void OnDestroy() {
            _inputService.HandHold.Started -= OnGrapplePressed;
            _inputService.HandHold.Canceled -= OnGrappleReleased;
            _inputService.Reload.Started -= OnReleasePressed;
        }

        // Still held long enough after the hook on a rock: fly there and stand on it. Once a hook.
        private void Update() {
            if (_grapple.isOwned == false || _plantRock == null || _isGrappleHeld == false || Time.time < _plantTime
                || IsInputAllowed() == false || _grapple.Anchor.TargetNetId != _plantRock.netId)
                return;

            _grapple.RequestPlant(_plantPoint, _plantNormal);
            _plantRock = null;
        }

        private static bool TryGetRock(RaycastHit hit, out NetworkIdentity rock) {
            rock = hit.collider.GetComponentInParent<NetworkIdentity>();
            return rock != null && rock.TryGetComponent(out DiveAsteroid _);
        }

        private bool IsInputAllowed() =>
            _playerControlBlockModel.IsBlocked == false && _cursorModel.IsFreeCursorRequested == false;

        private void OnReleasePressed() {
            if (_grapple.isOwned == false || IsInputAllowed() == false)
                return;

            _plantRock = null;
            _grapple.RequestRelease();
        }

        private void OnGrapplePressed() {
            if (_grapple.isOwned == false)
                return;

            _isGrappleHeld = true;
            Camera camera = _gameCameraService.OutputCamera;
            if (IsInputAllowed() && camera != null && _miss.IsOut == false)
                Shoot(camera.transform);
        }

        private void OnGrappleReleased() {
            _isGrappleHeld = false;
            _plantRock = null;
        }

        private void Shoot(Transform view) {
            bool isAimed = _aim.TryAim(view, out RaycastHit hit);
            if (isAimed && _grapple.IsInReach(hit.point)) {
                Hook(hit);
                return;
            }

            Vector3 target = isAimed ? hit.point : view.position + view.forward * EMPTY_AIM_DISTANCE;
            _miss.Shoot((target - _grapple.Origin).normalized);
        }

        // Hooks the rope there; on a rock the feet are planted too once the button has stayed held for the delay.
        private void Hook(RaycastHit hit) {
            bool isRock = TryGetRock(hit, out NetworkIdentity target);
            Vector3 point = target != null ? target.transform.InverseTransformPoint(hit.point) : hit.point;
            _grapple.RequestHook(target, point, _launch.HopsTo(target, hit.point));
            _plantRock = isRock ? target : null;
            _plantPoint = point;
            _plantNormal = isRock ? target.transform.InverseTransformDirection(hit.normal) : Vector3.zero;
            _plantTime = Time.time + _configuration.PlantHoldSeconds;
        }
    }
}
