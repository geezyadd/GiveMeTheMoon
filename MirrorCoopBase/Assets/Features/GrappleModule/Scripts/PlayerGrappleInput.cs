using Features.CameraModule.Scripts.Models;
using Features.CameraModule.Scripts.Services;
using Features.CharacterMovableModule.Scripts.Models;
using Features.InputModule.Realization.Scripts.Generated;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.GrappleModule {
    // On the owner's peer. The grapple button (the right mouse button) casts a ray from the camera: a hit hooks the
    // rope there, over the old hook if there was one; a miss does nothing. The release button (Q) lets go of the rope
    // whose hook the player looks at (GrappleReleaseAim); while one is aimed at it claims the button, so the inventory
    // does not drop the item in the hand. Refused while the controls are blocked or the cursor is free.
    public sealed class PlayerGrappleInput : MonoBehaviour {
        // The aim ray has no length limit, so it may pass many rocks: enough room to keep the nearest.
        private const int MAX_HITS = 64;

        [SerializeField] private PlayerGrapple _grapple;

        private readonly RaycastHit[] _hits = new RaycastHit[MAX_HITS];
        private IInputService _inputService;
        private IGameCameraService _gameCameraService;
        private PlayerControlBlockModel _playerControlBlockModel;
        private ReleaseButtonClaimModel _releaseButtonClaimModel;
        private CursorModel _cursorModel;
        private GrappleConfiguration _configuration;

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
            _inputService.HandHold.Started += OnGrapplePressed;
            _inputService.Release.Started += OnReleasePressed;
        }

        private void OnDestroy() {
            _inputService.HandHold.Started -= OnGrapplePressed;
            _inputService.Release.Started -= OnReleasePressed;
            SetReleaseAimed(false);
        }

        private void Update() {
            if (_grapple.isOwned == false)
                return;

            Camera camera = _gameCameraService.OutputCamera;
            bool isAimed = IsInputAllowed() && camera != null &&
                _grapple.TryGetAnchorPoint(out Vector3 anchorPoint, out NetworkIdentity _) &&
                GrappleReleaseAim.IsAimed(camera.transform.position, camera.transform.forward, anchorPoint,
                    _configuration.ReleaseAimAngle);
            SetReleaseAimed(isAimed);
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
            if (_grapple.isOwned && IsReleaseAimed)
                _grapple.RequestRelease();
        }

        private void OnGrapplePressed() {
            if (_grapple.isOwned == false || IsInputAllowed() == false)
                return;

            Camera camera = _gameCameraService.OutputCamera;
            if (camera == null || TryAim(camera.transform, out RaycastHit hit) == false)
                return;

            NetworkIdentity target = hit.collider.GetComponentInParent<NetworkIdentity>();
            Vector3 point = target != null ? target.transform.InverseTransformPoint(hit.point) : hit.point;
            _grapple.RequestHook(target, point);
        }

        // The nearest solid hit in the aim mask that is not the player's own body.
        private bool TryAim(Transform view, out RaycastHit nearest) {
            nearest = default;
            int count = Physics.RaycastNonAlloc(view.position, view.forward, _hits, Mathf.Infinity,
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
