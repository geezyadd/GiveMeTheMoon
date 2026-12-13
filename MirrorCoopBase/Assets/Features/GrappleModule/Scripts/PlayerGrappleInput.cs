using Features.CameraModule.Scripts.Models;
using Features.CameraModule.Scripts.Services;
using Features.CharacterMovableModule.Scripts.Models;
using Features.InputModule.Realization.Scripts.Generated;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.GrappleModule {
    // On the owner's peer: a press of the grapple button (the right mouse button) casts a ray from the camera. A hit
    // hooks the rope there, over the old hook if there was one; a miss lets go. Refused while the controls are
    // blocked or the cursor is free.
    public sealed class PlayerGrappleInput : MonoBehaviour {
        private const int MAX_HITS = 16;

        [SerializeField] private PlayerGrapple _grapple;

        private readonly RaycastHit[] _hits = new RaycastHit[MAX_HITS];
        private IInputService _inputService;
        private IGameCameraService _gameCameraService;
        private PlayerControlBlockModel _playerControlBlockModel;
        private CursorModel _cursorModel;
        private GrappleConfiguration _configuration;

        [Inject]
        private void InjectDependencies(IInputService inputService, IGameCameraService gameCameraService,
            PlayerControlBlockModel playerControlBlockModel, CursorModel cursorModel,
            GrappleConfiguration configuration) {
            _inputService = inputService;
            _gameCameraService = gameCameraService;
            _playerControlBlockModel = playerControlBlockModel;
            _cursorModel = cursorModel;
            _configuration = configuration;
        }

        private void Start() =>
            _inputService.HandHold.Started += OnGrapplePressed;

        private void OnDestroy() =>
            _inputService.HandHold.Started -= OnGrapplePressed;

        private void OnGrapplePressed() {
            if (_grapple.isOwned == false || _playerControlBlockModel.IsBlocked || _cursorModel.IsFreeCursorRequested)
                return;

            Camera camera = _gameCameraService.OutputCamera;
            if (camera == null)
                return;

            if (TryAim(camera.transform, out RaycastHit hit) == false) {
                _grapple.RequestRelease();
                return;
            }

            NetworkIdentity target = hit.collider.GetComponentInParent<NetworkIdentity>();
            Vector3 point = target != null ? target.transform.InverseTransformPoint(hit.point) : hit.point;
            _grapple.RequestHook(target, point);
        }

        // The nearest solid hit in the aim mask that is not the player's own body.
        private bool TryAim(Transform view, out RaycastHit nearest) {
            nearest = default;
            int count = Physics.RaycastNonAlloc(view.position, view.forward, _hits, _configuration.AimRange,
                _configuration.AimMask, QueryTriggerInteraction.Ignore);
            bool isFound = false;
            for (int i = 0; i < count; i++) {
                RaycastHit hit = _hits[i];
                if (isFound && hit.distance >= nearest.distance)
                    continue;

                NetworkIdentity owner = hit.collider.GetComponentInParent<NetworkIdentity>();
                if (owner != null && owner == _grapple.netIdentity)
                    continue;

                nearest = hit;
                isFound = true;
            }

            return isFound;
        }
    }
}
