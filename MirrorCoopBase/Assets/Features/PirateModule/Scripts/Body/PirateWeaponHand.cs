using Features.CameraModule.Scripts.Services;
using Features.GrabModule.Scripts;
using Features.HandWeaponModule.Scripts;
using Features.WeaponModule.Scripts.Network;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.PirateModule.Body {
    // The pirate's right hand with a hand weapon item in it, on every peer. The server gives the item (spawned for this
    // pirate) and the synced id tells every peer, a late joiner too, which item it is: each peer pins the item to the
    // hand (Grabbable's hold, so no player can take it), equips it on the pirate's WeaponHolderSync and places the
    // model in the real hand (HandWeaponGrip, HandWeaponPoseDriver), the way a player's hand does. The server is the
    // pirate's holder: the brain aims and presses the trigger here, and the shot goes through the weapon's one network
    // path. On death the server lets go and the item falls loose, so a player can pick it up.
    public sealed class PirateWeaponHand : NetworkBehaviour {
        [Tooltip("The point a held item follows (the body's ArmPoint, as on the player).")]
        [SerializeField] private Transform _armPoint;
        [SerializeField] private WeaponHolderSync _weaponSync;
        [SerializeField] private HandWeaponGrip _grip;

        [SyncVar]
        private uint _itemNetId;

        private HandWeaponPoseDriver _poseDriver;
        private HandWeaponItem _item;
        private uint _heldNetId;
        private Grabbable _grabbable;
        private HandWeaponHolder _holder;
        private HandWeaponAimSync _aimSync;
        private bool _isShotRequested;

        public bool HasWeapon => _item != null;
        // On the server: the held weapon's cooldown is over and a press now fires.
        public bool IsWeaponReady => _item != null && _isShotRequested == false && _weaponSync.OwnerReadiness >= 1f;
        public Vector3 MuzzlePosition => _item != null ? _holder.Origin : _armPoint.position;

        [Inject]
        private void InjectDependencies(IGameCameraService gameCameraService) =>
            _poseDriver = new HandWeaponPoseDriver(gameCameraService, _grip);

        [Server]
        public void ServerGive(NetworkIdentity item) =>
            _itemNetId = item != null ? item.netId : 0;

        [Server]
        public void ServerDrop() =>
            _itemNetId = 0;

        // The weapon in the hand goes with its pirate; one dropped by a dead pirate stays.
        [Server]
        public void ServerDestroyWeapon() {
            if (_itemNetId != 0 && NetworkServer.spawned.TryGetValue(_itemNetId, out NetworkIdentity item) && item != null)
                NetworkServer.Destroy(item.gameObject);

            _itemNetId = 0;
        }

        // The brain's aim, a world direction; it reaches the other peers through the weapon's synced aim.
        [Server]
        public void ServerAimAlong(Vector3 worldDirection) {
            if (_holder == null || worldDirection.sqrMagnitude < 1e-6f)
                return;

            _holder.AimAlong(worldDirection.normalized);
            Vector3 aim = _holder.BodyAimDirection;
            _weaponSync.OwnerSetAim(aim);
            double now = Time.unscaledTimeAsDouble;
            if (_aimSync.IsSendDue(aim, now) == false)
                return;

            _weaponSync.OwnerSendAim(aim, _weaponSync.OwnerIsTriggerHeld);
            _aimSync.MarkSent(aim, now);
        }

        // One press of the trigger on the next frame; released on the frame after.
        [Server]
        public void ServerPressTrigger() =>
            _isShotRequested = true;

        public override void OnStopServer() =>
            EndHolding();

        public override void OnStopClient() =>
            EndHolding();

        private void Update() {
            HandWeaponItem item = FindItem();
            if (ReferenceEquals(item, _item) == false) {
                EndHolding();
                if (item != null)
                    BeginHolding(item);
            }

            if (_item == null)
                return;

            if (isServer) {
                bool press = _isShotRequested;
                _isShotRequested = false;
                _weaponSync.OwnerAdvance(press, Time.deltaTime);
            } else {
                _holder.SetBodyAimDirection(_aimSync.Smooth(_holder.BodyAimDirection, _weaponSync.AimDirection, Time.deltaTime));
            }

            _item.Feel.Advance(Time.deltaTime);
        }

        // After the body moved this frame: the item follows the arm point and the model sits in the hand.
        private void LateUpdate() {
            if (_item == null)
                return;

            _grabbable.FollowHolder();
            _poseDriver.Advance();
        }

        private void BeginHolding(HandWeaponItem item) {
            if (item.TryGetComponent(out _grabbable) == false)
                return;

            _item = item;
            _heldNetId = _itemNetId;
            _grabbable.ApplyHold(_armPoint);
            _holder = new HandWeaponHolder(item.Feel.Muzzle, transform);
            HandWeaponDefinition definition = item.HandDefinition;
            _aimSync = new HandWeaponAimSync(definition.AimSendIntervalSeconds, definition.AimSendMinDegrees, definition.RemoteAimSmoothingSeconds);
            _holder.SetBodyAimDirection(isServer ? Vector3.forward : _weaponSync.AimDirection);
            _weaponSync.Equip(item, _holder);
            _poseDriver.Begin(item, _armPoint, _holder, false);
        }

        // The item may already be gone (destroyed with its scene) when the hand lets go.
        private void EndHolding() {
            if (_holder == null)
                return;

            _poseDriver?.End();
            if (_weaponSync != null && _item != null)
                _weaponSync.Unequip(_item);
            if (_grabbable != null)
                _grabbable.ApplyRelease();

            _item = null;
            _heldNetId = 0;
            _grabbable = null;
            _holder = null;
            _aimSync = null;
            _isShotRequested = false;
        }

        // The item may spawn on a client after the pirate (a late joiner): it is found once it is there.
        private HandWeaponItem FindItem() {
            if (_itemNetId == 0)
                return null;

            if (_item != null && _heldNetId == _itemNetId)
                return _item;

            NetworkIdentity identity = null;
            if (isServer)
                NetworkServer.spawned.TryGetValue(_itemNetId, out identity);
            else
                NetworkClient.spawned.TryGetValue(_itemNetId, out identity);
            return identity != null && identity.TryGetComponent(out HandWeaponItem item) ? item : null;
        }
    }
}
