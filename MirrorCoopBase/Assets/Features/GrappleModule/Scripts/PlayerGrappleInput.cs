using Features.CameraModule.Scripts.Models;
using Features.CameraModule.Scripts.Services;
using Features.CharacterMovableModule.Scripts.Models;
using Features.DiveModule;
using Features.InputModule.Realization.Scripts.Generated;
using Features.RunLogModule.Contracts;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.GrappleModule {
    // On the owner's peer. The rope holds only while the grapple button (the right mouse button) is held: a press casts a
    // ray from the camera and a hit hooks the rope there; a miss, or a hit past the rope's reach, only throws the rope out
    // and back (GrappleMiss). Every hook takes a press of its own. Held for Plant Hold Seconds on a rock, it also plants
    // the feet at the hook: the player flies there fast and stands on the rock. Letting go of the button in flight lets go
    // of the rope; standing on the rock the player stays and walks, and a new press hooks the next target from there. The
    // jump key on the rock pushes off it and lets go. Another player's visible body under the crosshair is hooked too (GrappleCrewmateAim): the
    // rope pulls the player to them, to bring air to one who fainted. A press is refused while the controls are blocked, the actions locked
    // or the cursor is free.
    public sealed class PlayerGrappleInput : MonoBehaviour {
        // Where a shot into the empty is aimed along the view, metres: far enough for the rope to look straight.
        private const float EMPTY_AIM_DISTANCE = 500f;
        // The mark on the crosshair asks anew this often, seconds.
        private const float REACH_CHECK_SECONDS = 0.05f;

        [SerializeField] private PlayerGrapple _grapple;
        [SerializeField] private GrappleMiss _miss;
        [SerializeField] private GrappleLaunch _launch;

        private GrappleAim _aim;
        private GrappleCrewmateAim _crewmateAim;
        private GrappleReachCheck _reachCheck;
        private GrappleReachModel _reachModel;
        private float _nextReachCheckTime;
        private IInputService _inputService;
        private IGameCameraService _gameCameraService;
        private PlayerControlBlockModel _playerControlBlockModel;
        private PlayerActionLockModel _actionLock;
        private CursorModel _cursorModel;
        private GrappleButtonClaim _buttonClaim;
        private GrappleConfiguration _configuration;
        private IRunLog _runLog;
        private bool _isGrappleHeld;
        // This press asked for a hook, and the anchor's pull time when it did: until the anchor changes the server has
        // not answered, and the old plant on a rock may still be the anchor.
        private bool _hasHookedThisPress;
        private double _pullTimeAtHook;
        // The last hook on a rock, which the button still held will plant the feet at (both in the rock's space, or in
        // world space on a still one).
        private RockGround _plantRock;
        private Vector3 _plantPoint;
        private Vector3 _plantNormal;
        private float _plantTime;

        // The last press of the jump key pushed the player off a rock: the press is spent, the backpack leaves it alone.
        public bool HasJumpPressLeftRock { get; private set; }

        [Inject]
        private void InjectDependencies(IInputService inputService, IGameCameraService gameCameraService,
            PlayerControlBlockModel playerControlBlockModel, PlayerActionLockModel actionLock, CursorModel cursorModel, GrappleConfiguration configuration,
            IRunLog runLog, GrappleButtonClaim buttonClaim, GrappleReachModel reachModel) {
            _reachModel = reachModel;
            _buttonClaim = buttonClaim;
            _runLog = runLog;
            _inputService = inputService;
            _gameCameraService = gameCameraService;
            _playerControlBlockModel = playerControlBlockModel;
            _actionLock = actionLock;
            _cursorModel = cursorModel;
            _configuration = configuration;
        }

        private void Start() {
            _aim = new GrappleAim(_configuration, _grapple.netIdentity);
            _crewmateAim = new GrappleCrewmateAim(_configuration, _grapple.netIdentity);
            _reachCheck = new GrappleReachCheck(_aim, _crewmateAim, _grapple);
            _inputService.HandHold.Started += OnGrapplePressed;
            _inputService.HandHold.Canceled += OnGrappleReleased;
            _inputService.Jump.Started += OnJumpPressed;
            _actionLock.OnChanged += OnActionLockChanged;
        }

        private void OnDestroy() {
            _inputService.HandHold.Started -= OnGrapplePressed;
            _inputService.HandHold.Canceled -= OnGrappleReleased;
            _inputService.Jump.Started -= OnJumpPressed;
            _actionLock.OnChanged -= OnActionLockChanged;
            if (_grapple.isOwned)
                _reachModel.Set(false);
        }

        // Still held long enough after the hook on a rock: fly there and stand on it. Once a hook.
        private void Update() {
            RefreshReach();
            if (_grapple.isOwned == false || _plantRock.IsThere == false || _isGrappleHeld == false || Time.time < _plantTime
                || IsInputAllowed() == false || IsHookedToPlantRock() == false)
                return;

            _grapple.RequestPlant(_plantPoint, _plantNormal);
            _plantRock = RockGround.None;
        }

        // The mark on the crosshair: whether a press now would hook something.
        private void RefreshReach() {
            if (_grapple.isOwned == false || Time.unscaledTime < _nextReachCheckTime)
                return;

            _nextReachCheckTime = Time.unscaledTime + REACH_CHECK_SECONDS;
            Camera camera = _gameCameraService.OutputCamera;
            _reachModel.Set(camera != null && _buttonClaim.IsTaken == false && IsInputAllowed()
                && _reachCheck.WouldHook(camera.transform, _launch.IsOnFloor));
        }

        private static RockGround RockOf(RaycastHit hit, NetworkIdentity target) {
            if (target != null)
                return target.TryGetComponent(out DiveAsteroid _) ? new RockGround(target) : RockGround.None;

            return RockGround.TryGetStill(hit.collider, out MeshCollider still) ? new RockGround(still) : RockGround.None;
        }

        // The rope of this press has come to that rock; a still rock has no id to tell, only the new hook does.
        private bool IsHookedToPlantRock() =>
            _plantRock.Rock != null
                ? _grapple.Anchor.TargetNetId == _plantRock.Rock.netId
                : _grapple.Anchor.IsHooked && _grapple.Anchor.TargetNetId == GrappleAnchor.NO_TARGET
                  && IsHookOfThisPressConfirmed();

        private bool IsInputAllowed() =>
            _playerControlBlockModel.IsBlocked == false && _actionLock.IsLocked == false && _cursorModel.IsFreeCursorRequested == false;

        // Standing on the rock this very press flew to (or a press that hooked nothing new): the player stays. A hook
        // still on its way is let go, or it would hold the player with the button up once it arrives.
        private bool IsHookOfThisPressConfirmed() =>
            _hasHookedThisPress == false || _grapple.Anchor.PullTime.Equals(_pullTimeAtHook) == false;

        // Locked with the rope out: it is let go, or it would hold the player to a place they were taken from.
        private void OnActionLockChanged() {
            if (_actionLock.IsLocked == false || _grapple.isOwned == false)
                return;

            _plantRock = RockGround.None;
            if (_grapple.Anchor.IsHooked)
                _grapple.LetGo();
        }

        private void OnJumpPressed() {
            HasJumpPressLeftRock = false;
            if (_grapple.isOwned == false || IsInputAllowed() == false || _grapple.Anchor.IsHooked == false)
                return;

            bool isPlanted = _grapple.Anchor.IsPlanted;
            bool isStanding = _grapple.IsStandingOnRock;
            float distance = _grapple.TryGetSpotDistance(out float toSpot) ? toSpot : -1f;
            float speed = _grapple.Body.Velocity.magnitude;
            HasJumpPressLeftRock = _grapple.TryJumpOff();
            _runLog.Write("rope_jump_pressed", $"pushed_off={HasJumpPressLeftRock} standing={isStanding} planted={isPlanted} spot_distance={distance:0.00} speed={speed:0.0}");
            if (HasJumpPressLeftRock)
                _plantRock = RockGround.None;
        }

        private void OnGrapplePressed() {
            if (_grapple.isOwned == false || _buttonClaim.IsTaken)
                return;

            _isGrappleHeld = true;
            _hasHookedThisPress = false;
            Camera camera = _gameCameraService.OutputCamera;
            if (IsInputAllowed() && camera != null && _miss.IsOut == false)
                Shoot(camera.transform);
        }

        private void OnGrappleReleased() {
            // The press was not the rope's (GrappleButtonClaim).
            if (_isGrappleHeld == false)
                return;

            _isGrappleHeld = false;
            _plantRock = RockGround.None;
            if (_grapple.isOwned == false || (_grapple.IsLandingOnRock && IsHookOfThisPressConfirmed()))
                return;

            // A hook asked for a moment ago may not have reached this peer yet: the server gets the release after it.
            if (_grapple.Anchor.IsHooked)
                _grapple.LetGo();
            else
                _grapple.RequestRelease();
        }

        private void Shoot(Transform view) {
            bool isAimed = _aim.TryAim(view, out RaycastHit hit);
            if (_crewmateAim.TryAim(view, isAimed ? hit.distance : Mathf.Infinity, out NetworkIdentity crewmate,
                    out Vector3 touched)) {
                ShootAt(crewmate, touched);
                return;
            }

            RopeHandle handle = isAimed ? hit.collider.GetComponentInParent<RopeHandle>() : null;
            if (handle != null && handle.Rider != null && handle.Top != null) {
                ShootAtTop(handle, hit.point);
                return;
            }

            if (handle != null && handle.Rider != null) {
                ShootAt(handle.Rider, hit.point);
                return;
            }

            if (isAimed && _grapple.IsInReach(hit.point)) {
                Hook(hit);
                return;
            }

            Vector3 target = isAimed ? hit.point : view.position + view.forward * EMPTY_AIM_DISTANCE;
            _miss.Shoot((target - _grapple.Origin).normalized);
        }

        // A crewmate in reach is hooked by the visible body; the rope holds their chest wherever they drift, or what they
        // ride (RopeHandle).
        private void ShootAt(NetworkIdentity crewmate, Vector3 touched) {
            if (_grapple.IsInReach(touched) == false) {
                _miss.Shoot((touched - _grapple.Origin).normalized);
                return;
            }

            _grapple.RequestHook(crewmate, Vector3.zero, GrappleHopKind.None);
            MarkHookedThisPress();
            _plantRock = RockGround.None;
        }

        // Wherever it is hit, the rope takes the player up to its top and plants the feet there.
        private void ShootAtTop(RopeHandle handle, Vector3 touched) {
            if (_grapple.IsInReach(touched) == false) {
                _miss.Shoot((touched - _grapple.Origin).normalized);
                return;
            }

            Vector3 point = handle.Top.LandingFor(touched, _grapple.Body.Position);
            HookAndPlant(new RockGround(handle.Rider), handle.Rider, point, Vector3.up, touched);
        }

        private void MarkHookedThisPress() {
            _hasHookedThisPress = true;
            _pullTimeAtHook = _grapple.Anchor.PullTime;
        }

        // Hooks the rope there; on a rock the feet are planted too once the button has stayed held for the delay.
        private void Hook(RaycastHit hit) {
            var target = hit.collider.GetComponentInParent<NetworkIdentity>();
            RockGround rock = RockOf(hit, target);
            Vector3 point = target != null ? target.transform.InverseTransformPoint(hit.point) : hit.point;
            HookAndPlant(rock, target, point, rock.ToLocalDirection(hit.normal), hit.point);
        }

        // Point and normal in the rock's space.
        private void HookAndPlant(RockGround rock, NetworkIdentity target, Vector3 point, Vector3 normal, Vector3 touched) {
            _grapple.RequestHook(target, point, _launch.HopFor(rock, touched));
            MarkHookedThisPress();
            _plantRock = rock;
            _plantPoint = point;
            _plantNormal = normal;
            _plantTime = Time.time + _configuration.PlantHoldSeconds;
        }
    }
}
