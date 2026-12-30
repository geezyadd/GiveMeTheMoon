using Features.CameraModule.Scripts.Models;
using Features.CameraModule.Scripts.Services;
using Features.CharacterMovableModule.Scripts;
using Features.CharacterMovableModule.Scripts.Models;
using Features.GrabModule.Scripts.Held;
using Features.GrabModule.Scripts.Hold;
using Features.InputModule.Realization.Scripts.Generated;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.GrabModule.Scripts {
    // The local player's side of interaction: one aim per frame (right after the camera has moved, so it looks from where
    // this frame is drawn: before that, the camera still stands where the last frame left it and on the flying ship
    // everything else has already moved on), one highlight, and one handler for the interact
    // button, so a press either uses an interactable or grabs an item, never both. A hold target (a repair) is used with
    // the fire button instead, or with the release button when it asks for it (taking a module out of its socket) or the interact button (sharing air with a crewmate): held
    // until it is released or the crosshair leaves it; the interact button skips the others. A held control is moved by the mouse, with the view locked, until
    // the button is released, the player is blocked or the server gives the control away. The release button (drop or
    // throw) is the inventory's: it calls ReleaseHeld for a drop.
    public sealed class LocalPlayerInteraction : NetworkBehaviour {
        [SerializeField] private GrabController _grab;
        [SerializeField] private UseController _use;
        [SerializeField] private Transform _aimOrigin;

        private IInputService _input;
        private IGameCameraService _cameras;
        private PlayerControlBlockModel _controlBlock;
        private HoldUseModel _holdUseModel;
        private HeldItemModel _heldItemModel;
        private CharacterMovableBase _movable;
        private CameraLookLockModel _cameraLookLockModel;
        private InteractionAim _aim;
        private InteractionHighlight _highlight;
        private InteractionTarget _target;
        private IHeldControlDriver _heldControl;
        private Vector2 _heldControlLook;

        public InteractionTarget Target => _target;

        private Vector3 Eye => _aimOrigin != null ? _aimOrigin.position : transform.position;

        [Inject]
        private void InjectDependencies(
            IInputService input,
            IGameCameraService cameras,
            GrabConfiguration configuration,
            HoveredInteractableModel hoveredModel,
            PlayerControlBlockModel controlBlock,
            HoldUseModel holdUseModel,
            HeldItemModel heldItemModel,
            CameraLookLockModel cameraLookLockModel) {
            _input = input;
            _cameras = cameras;
            _controlBlock = controlBlock;
            _holdUseModel = holdUseModel;
            _heldItemModel = heldItemModel;
            _cameraLookLockModel = cameraLookLockModel;
            _aim = new InteractionAim(cameras, configuration);
            _highlight = new InteractionHighlight(hoveredModel);
        }

        public override void OnStartLocalPlayer() {
            _movable = GetComponent<CharacterMovableBase>();
            _input.Grab.Performed += Interact;
            _input.Grab.Canceled += EndInteract;
            _input.Fire.Started += BeginHoldUse;
            _input.Fire.Canceled += EndHandHoldUse;
            _input.Release.Started += BeginReleaseHoldUse;
            _input.Release.Canceled += EndHandHoldUse;
            _input.Look.VectorChangedPerformed += MoveHeldControl;
            _use.OnHoldProgressChanged += OnHoldProgressChanged;
            _cameras.CameraMoved += OnCameraMoved;
        }

        public override void OnStopLocalPlayer() {
            _input.Grab.Performed -= Interact;
            _input.Grab.Canceled -= EndInteract;
            _input.Fire.Started -= BeginHoldUse;
            _input.Fire.Canceled -= EndHandHoldUse;
            _input.Release.Started -= BeginReleaseHoldUse;
            _input.Release.Canceled -= EndHandHoldUse;
            _input.Look.VectorChangedPerformed -= MoveHeldControl;
            _use.OnHoldProgressChanged -= OnHoldProgressChanged;
            _cameras.CameraMoved -= OnCameraMoved;
            _use.RequestEndHold();
            EndHeldControl();
            _holdUseModel.SetProgress(0f);
            _target = default;
            _highlight.Clear();
            _heldItemModel.SetItem(null);
        }

        public void Interact() {
            if (_controlBlock.IsBlocked)
                return;

            if (IsHoldTarget(_target.Usable)) {
                if (_target.Usable.IsHeldWithInteract)
                    _use.RequestUse(_target.Usable);
                return;
            }

            if (_target.Usable is IHeldControlDriver heldControl)
                BeginHeldControl(heldControl, _target.Usable);
            else if (_target.Usable != null)
                _use.RequestUse(_target.Usable);
            else if (_target.Grabbable != null)
                _grab.RequestGrab(_target.Grabbable);
        }

        public void EndInteract() {
            EndHeldControl();
            _use.RequestLetGoHeldControl();
            if (_use.RequestedHoldTarget != null && _use.RequestedHoldTarget.IsHeldWithInteract)
                EndHoldUse();
        }

        // The fire button on a hold target starts holding it (the server runs the progress).
        private void BeginHoldUse() {
            if (_controlBlock.IsBlocked == false && IsHoldTarget(_target.Usable) && _target.Usable.IsHeldWithRelease == false
                && _target.Usable.IsHeldWithInteract == false)
                _use.RequestUse(_target.Usable);
        }

        // The release button on a hold target that asks for it (a module to take out) starts holding it.
        private void BeginReleaseHoldUse() {
            if (_controlBlock.IsBlocked == false && IsHoldTarget(_target.ReleaseUsable))
                _use.RequestUse(_target.ReleaseUsable);
        }

        // Letting go of the fire or release button does not end a hold of the interact button.
        private void EndHandHoldUse() {
            if (_use.RequestedHoldTarget != null && _use.RequestedHoldTarget.IsHeldWithInteract == false)
                EndHoldUse();
        }

        private void EndHoldUse() =>
            _use.RequestEndHold();

        private bool IsHoldTarget(InteractableBase usable) =>
            usable != null && usable.TryGetHoldSeconds(_grab, out _);

        // The mouse's look input; while a control is held it moves the control instead of the view.
        public void MoveHeldControl(Vector2 look) {
            if (_heldControl != null)
                _heldControlLook += look;
        }

        public void ReleaseHeld() {
            if (_controlBlock.IsBlocked == false)
                _grab.RequestRelease();
        }

        private void Update() {
            if (isLocalPlayer)
                DriveHeldControl();
        }

        private void OnCameraMoved() {
            _target = FindTarget();
            _highlight.Show(_target);
            _heldItemModel.SetItem(CanUseHand() ? _grab.Held : null);
            if (IsHoldTargetLost())
                _use.RequestEndHold();
            if (IsHeldUseLost())
                _use.RequestLetGoHeldControl();
        }

        // A held use with nothing to move leaves the view free, so it ends when the crosshair leaves it.
        private bool IsHeldUseLost() =>
            _heldControl == null && _use.RequestedHeldControl != null && _use.RequestedHeldControl != _target.Usable;

        private bool CanUseHand() =>
            _controlBlock.IsBlocked == false && _movable.IsHeld == false && _movable.IsKnockedDown == false;

        private void BeginHeldControl(IHeldControlDriver heldControl, InteractableBase target) {
            EndHeldControl();
            _use.RequestUse(target);
            _heldControl = heldControl;
            _heldControlLook = Vector2.zero;
            _cameraLookLockModel.Request(this);
            heldControl.LocalBeginHold(netIdentity);
        }

        // The crosshair may leave a moving handle: a held control ends on release, a block or the server, not on aim.
        private void DriveHeldControl() {
            if (_heldControl == null)
                return;

            if (_controlBlock.IsBlocked || IsHeldControlGone()) {
                EndHeldControl();
                return;
            }

            HeldControlFrame frame = _heldControl.LocalDrive(_heldControlLook, Time.deltaTime);
            _heldControlLook = Vector2.zero;
            SendHeldControlPosition(frame);
            if (frame.IsLost)
                EndHeldControl();
        }

        private void EndHeldControl() {
            if (_heldControl == null)
                return;

            // A control destroyed with its map (the ship's throttle) has no last position to send.
            if (IsHeldControlGone() == false)
                SendHeldControlPosition(_heldControl.LocalEndHold());

            _heldControl = null;
            _heldControlLook = Vector2.zero;
            _cameraLookLockModel.Release(this);
            _use.RequestLetGoHeldControl();
        }

        private bool IsHeldControlGone() =>
            _heldControl is Object control && control == null;

        private void SendHeldControlPosition(HeldControlFrame frame) {
            if (frame.HasPositionToSend && frame.IsLost == false)
                _use.SendHeldControlPosition(frame.Position);
        }

        private bool IsHoldTargetLost() =>
            _use.RequestedHoldTarget != null && _use.RequestedHoldTarget != _target.Usable
            && _use.RequestedHoldTarget != _target.ReleaseUsable;

        private InteractionTarget FindTarget() {
            // From the pilot's far view of the ship nothing in reach is aimed at.
            if (_controlBlock.IsBlocked || _cameras.IsShipView)
                return default;

            if (_aim.TryGetLookedAt(transform, Eye, out Grabbable grabbable, out InteractableBase[] interactables) == false)
                return default;

            InteractableBase usable = null;
            InteractableBase lookedAt = null;
            InteractableBase releaseUsable = null;
            for (int i = 0; i < interactables.Length; i++) {
                InteractableBase interactable = interactables[i];
                if (interactable == null)
                    continue;

                if (lookedAt == null)
                    lookedAt = interactable;

                bool canUse = _use.CanUse(interactable);
                if (usable == null && canUse)
                    usable = interactable;
                if (releaseUsable == null && canUse && interactable.IsHeldWithRelease)
                    releaseUsable = interactable;
            }

            bool canGrab = grabbable != null && grabbable.CanBeGrabbed && _grab.CanTake(grabbable);
            bool isPlainObject = grabbable == null && interactables.Length == 0;
            return new InteractionTarget(canGrab ? grabbable : null, usable, lookedAt, releaseUsable,
                isPlainObject ? _aim.LookedAtCollider : null);
        }

        private void OnHoldProgressChanged() =>
            _holdUseModel.SetProgress(_use.HoldProgress);
    }
}
