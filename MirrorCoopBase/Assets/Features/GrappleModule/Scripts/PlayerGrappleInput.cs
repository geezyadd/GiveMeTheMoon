using Features.CameraModule.Scripts.Models;
using Features.CameraModule.Scripts.Services;
using Features.CharacterMovableModule.Scripts.Models;
using Features.DiveModule;
using Features.InputModule.Realization.Scripts.Generated;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.GrappleModule {
    // On the owner's peer. The grapple button (the right mouse button) casts a ray from the camera: a hit hooks the
    // rope there, over the old hook if there was one; a miss does nothing. A click only hooks: the rope pulls.
    // Held for Plant Hold Seconds on a rock, it also plants the feet at the hook: the player flies there fast and stands
    // on the rock. The release button (Q) lets go of the rope whose hook the player looks at (GrappleReleaseAim), or of
    // the rock its feet are planted on wherever it looks; while it would, it claims the button, so the inventory does not
    // drop the item in the hand. Refused while the controls are blocked or the cursor is free. While the
    // grapple button stays held and the rope is gone (the hooked rock broke), the hook goes to whatever the crosshair
    // finds next, without a new press; letting go of the rope with the release button stops that until the next press.
    public sealed class PlayerGrappleInput : MonoBehaviour {
        // The aim ray has no length limit, so it may pass many rocks: enough room to keep the nearest.
        private const int MAX_HITS = 64;
        // After a hook is asked for, the server's answer is awaited this long before another is asked for, seconds.
        private const float REHOOK_WAIT_SECONDS = 0.25f;

        [SerializeField] private PlayerGrapple _grapple;

        private readonly RaycastHit[] _hits = new RaycastHit[MAX_HITS];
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
            if (TryAim(view, out RaycastHit hit) == false)
                return;

            NetworkIdentity target = hit.collider.GetComponentInParent<NetworkIdentity>();
            Vector3 point = target != null ? target.transform.InverseTransformPoint(hit.point) : hit.point;
            _grapple.RequestHook(target, point);
            bool isRock = target != null && target.TryGetComponent(out DiveAsteroid _);
            _plantRock = isRock ? target : null;
            _plantPoint = point;
            _plantNormal = isRock ? target.transform.InverseTransformDirection(hit.normal) : Vector3.zero;
            _plantTime = Time.time + _configuration.PlantHoldSeconds;
            _nextHookTime = Time.time + REHOOK_WAIT_SECONDS;
        }

        // The nearest solid hit in the aim mask that is not the player's own body, on the exact aim line; or, nearer
        // than it, what a sphere of Aim Assist Radius swept along the line touches closest to the crosshair (a small
        // rock the line barely misses), at most Aim Assist Max Degrees off it, so a rock the player stands next to,
        // grazed by the sphere far off the crosshair, does not steal the hook.
        private bool TryAim(Transform view, out RaycastHit nearest) {
            int count = Physics.RaycastNonAlloc(view.position, view.forward, _hits, Mathf.Infinity,
                _configuration.AimMask, QueryTriggerInteraction.Ignore);
            bool isFound = TryNearest(count, out nearest);
            if (_configuration.AimAssistRadius <= 0f)
                return isFound;

            count = Physics.SphereCastNonAlloc(view.position, _configuration.AimAssistRadius, view.forward, _hits,
                Mathf.Infinity, _configuration.AimMask, QueryTriggerInteraction.Ignore);
            float limit = isFound ? nearest.distance : Mathf.Infinity;
            if (TryClosestToAim(count, view, limit, out RaycastHit assisted)) {
                nearest = assisted;
                isFound = true;
            }

            return isFound;
        }

        private bool TryNearest(int count, out RaycastHit nearest) {
            nearest = default;
            bool isFound = false;
            for (int i = 0; i < count; i++) {
                RaycastHit hit = _hits[i];
                if ((isFound && hit.distance >= nearest.distance) || IsUsable(hit) == false)
                    continue;

                nearest = hit;
                isFound = true;
            }

            return isFound;
        }

        private bool TryClosestToAim(int count, Transform view, float maxDistance, out RaycastHit closest) {
            closest = default;
            float bestAngle = _configuration.AimAssistMaxDegrees;
            bool isFound = false;
            for (int i = 0; i < count; i++) {
                RaycastHit hit = _hits[i];
                if (hit.distance >= maxDistance || IsUsable(hit) == false)
                    continue;

                float angle = Vector3.Angle(view.forward, hit.point - view.position);
                if (angle > bestAngle)
                    continue;

                closest = hit;
                bestAngle = angle;
                isFound = true;
            }

            return isFound;
        }

        // A hit at distance 0 is a collider a sweep started inside: it has no point. The player's own body is skipped,
        // and so is an object that is no longer spawned here (a rock that just burst keeps its colliders until the end
        // of the frame its destroy message arrived in).
        private bool IsUsable(RaycastHit hit) {
            if (hit.distance <= 0f)
                return false;

            NetworkIdentity owner = hit.collider.GetComponentInParent<NetworkIdentity>();
            if (owner == null)
                return true;

            return owner != _grapple.netIdentity && owner.netId != 0 && NetworkClient.spawned.ContainsKey(owner.netId);
        }
    }
}
