using Features.WeaponModule.Scripts.Parts.Holding;
using UnityEngine;

namespace Features.HandWeaponModule.Scripts {
    // The player with a weapon in the hand as its aim: shots start at the item's muzzle and go along the aim, which
    // is kept in the player's own frame so the same synced value points the same way on every peer. The owner of a
    // weapon that shoots along the view moves the start onto the view's line (`ShootFrom`); the shot message carries it.
    public sealed class HandWeaponHolder : IWeaponAim {
        private readonly Transform _muzzle;
        private readonly Transform _body;

        public Vector3 BodyAimDirection { get; private set; } = Vector3.forward;
        private bool _hasShotOrigin;
        private Vector3 _shotOrigin;

        public Vector3 Origin => _hasShotOrigin ? _shotOrigin : _muzzle.position;
        public Vector3 Direction => _body.rotation * BodyAimDirection;

        public HandWeaponHolder(Transform muzzle, Transform body) {
            _muzzle = muzzle;
            _body = body;
        }

        public void SetBodyAimDirection(Vector3 bodyAimDirection) =>
            BodyAimDirection = bodyAimDirection;

        public void ShootFrom(Vector3 origin) {
            _shotOrigin = origin;
            _hasShotOrigin = true;
        }

        public void AimAlong(Vector3 worldDirection) =>
            BodyAimDirection = Quaternion.Inverse(_body.rotation) * worldDirection;
    }
}
