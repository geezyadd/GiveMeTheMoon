using Features.CameraModule.Scripts;
using Features.CameraModule.Scripts.Services;
using Features.WeaponModule.Scripts.Parts.Holding;
using UnityEngine;

namespace Features.HandWeaponModule.Scripts {
    // Keeps a held hand weapon in its holder's real right hand, the same for the holder in either view and for every
    // other peer: the grip in the palm (HandWeaponGrip), the barrel along the aim, while the arm reaches along it. On the
    // holder's own peer it is placed right after the look is applied, so it turns with the view on the same frame. A
    // weapon let go of gets its model back on the item. It rolls round its barrel with a tilted body (drifting head first),
    // smoothly; not in the holder's own first-person view, where the camera stays upright. Where the hand is drawn (any
    // view but the holder's own first person) the weapon is turned as the real hand holds it, so hand and weapon move as
    // one; the barrel may then lag the aim a little while the arm catches up. In the holder's own first person (no arm
    // drawn) a gun points exactly along the aim; a melee weapon still follows the hand there (its swing is the hand's).
    public sealed class HandWeaponPoseDriver {
        // How fast the roll follows the body, per second (exponential).
        private const float ROLL_FOLLOW_PER_SECOND = 6f;

        private readonly IGameCameraService _gameCameraService;
        private readonly HandWeaponGrip _grip;
        private readonly HandWeaponPose _pose = new HandWeaponPose();

        private HandWeaponItem _item;
        private Transform _arm;
        private IWeaponAim _aim;
        private bool _isOwner;
        private float _rollDegrees;

        public HandWeaponPoseDriver(IGameCameraService gameCameraService, HandWeaponGrip grip) {
            _gameCameraService = gameCameraService;
            _grip = grip;
        }

        public void Begin(HandWeaponItem item, Transform arm, IWeaponAim aim, bool isOwner) {
            _item = item;
            _arm = arm;
            _aim = aim;
            _isOwner = isOwner;
            _rollDegrees = 0f;
            _grip.Begin(aim, item.ArmSwing, item.HandDefinition.GripOffset, item.MuzzleOffset);
            if (isOwner)
                _gameCameraService.LookApplied += OnLookApplied;
        }

        // The item may already be gone (installed, destroyed with its scene) when the hand lets go.
        public void End() {
            if (_isOwner)
                _gameCameraService.LookApplied -= OnLookApplied;

            _grip.End();
            if (_item != null)
                _item.ResetPose();

            _isOwner = false;
            _item = null;
            _arm = null;
            _aim = null;
        }

        public void Advance() {
            if (_isOwner == false)
                Apply();
        }

        // The item may be gone between the hand's update and the camera's.
        private void OnLookApplied() {
            if (_item != null)
                Apply();
        }

        private bool IsOwnFirstPerson => _isOwner && _gameCameraService.ActiveId == CameraIds.FPCamera;

        private void Apply() {
            // A melee swing pitches the weapon with the arm in every view, the own first person too.
            Vector3 aim = _grip.ReachDirection;
            float target = IsOwnFirstPerson ? 0f : _pose.RollToward(aim, _grip.BodyRotation);
            float share = 1f - Mathf.Exp(-ROLL_FOLLOW_PER_SECOND * Time.deltaTime);
            _rollDegrees += Mathf.DeltaAngle(_rollDegrees, target) * share;
            _grip.RollDegrees = _rollDegrees;
            Vector3 gripOffset = _item.HandDefinition.GripOffset;
            // A melee weapon always sits as the real hand holds it, in position and turn, the own first person too: the
            // swing moves the hand and the hand carries the weapon. A gun in the own first person points exactly along
            // the aim instead.
            bool followsHand = IsOwnFirstPerson == false || _item.ArmSwing != null;
            bool armShown = followsHand && _grip.IsValid && aim.sqrMagnitude > 1e-6f;
            _item.SetPose(armShown
                ? _pose.AtGrip(_arm, _grip.GripPoint, _grip.HeldWeaponRotation, gripOffset)
                : _pose.AtGrip(_arm, _grip.GripPoint, aim, gripOffset, _rollDegrees));
        }
    }
}
