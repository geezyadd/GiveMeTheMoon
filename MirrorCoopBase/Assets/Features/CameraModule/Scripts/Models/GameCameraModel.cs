using System;
using System.Collections.Generic;
using UnityEngine;

namespace Features.CameraModule.Scripts.Models {
    public sealed class GameCameraModel {
        private readonly Dictionary<string, GameCamera> _cameras = new();

        public string ActiveId { get; internal set; }
        public Transform Follow { get; internal set; }
        public Transform LookAt { get; internal set; }
        public Transform Eye { get; internal set; }
        public Transform LookPivot { get; internal set; }
        public Transform OrbitHoldAnchor { get; internal set; }
        // A station's own eye (a turret's camera point): while set, the view rides it and the mouse does not turn the
        // camera, the station turns itself.
        public Transform FixedViewEye { get; internal set; }
        public string CameraIdBeforeFixedView { get; internal set; }
        // The pilot's view of the whole ship, or any orbit view (a player standing on a rock): while set, the mouse turns
        // the view around this anchor. It has a pivot of its own, so the player's look stays as it was and the cameras
        // blend from one to the other.
        public Transform ShipViewAnchor { get; internal set; }
        // How far behind the pivot the orbit view stands, and the look it begins with (degrees, in the anchor's frame).
        public float ShipViewDistance { get; internal set; }
        public float ShipViewStartYaw { get; internal set; }
        public float ShipViewStartPitch { get; internal set; }
        public Transform ShipViewPivot { get; internal set; }
        // Where the ship camera stands: behind the pivot and turned with it.
        public Transform ShipViewEye { get; internal set; }
        public string CameraIdBeforeShipView { get; internal set; }
        // The local player's body is out of the player's hands (a ragdoll, an emote, a flight): the view stays third
        // person and the camera switch does nothing. The first-person camera it left, if any, comes back after it.
        public bool IsThirdPersonLocked { get; internal set; }
        public bool ReturnsToFirstPersonAfterLock { get; internal set; }

        public bool IsShipView => ShipViewAnchor != null;

        // What a shake moves now (put back every frame before it).
        public Transform ViewPivot => IsShipView ? ShipViewEye : LookPivot;

        public IReadOnlyDictionary<string, GameCamera> Cameras => _cameras;

        public event Action<GameCamera> OnCameraRegistered;

        public bool TryGet(string id, out GameCamera camera) {
            if (string.IsNullOrEmpty(id)) {
                camera = null;
                return false;
            }

            return _cameras.TryGetValue(id, out camera);
        }

        internal void Register(GameCamera camera) {
            if (camera == null || string.IsNullOrEmpty(camera.Id))
                return;

            _cameras[camera.Id] = camera;
            OnCameraRegistered?.Invoke(camera);
        }

        internal void Unregister(GameCamera camera) {
            if (camera == null || string.IsNullOrEmpty(camera.Id))
                return;

            if (_cameras.TryGetValue(camera.Id, out GameCamera current) == false || current != camera)
                return;

            _cameras.Remove(camera.Id);
            if (ActiveId == camera.Id)
                ActiveId = null;
        }

        internal void Clear() {
            _cameras.Clear();
            ActiveId = null;
            Follow = null;
            LookAt = null;
            Eye = null;
            LookPivot = null;
            OrbitHoldAnchor = null;
            FixedViewEye = null;
            CameraIdBeforeFixedView = null;
            ShipViewAnchor = null;
            ShipViewDistance = 0f;
            ShipViewStartYaw = 0f;
            ShipViewStartPitch = 0f;
            ShipViewPivot = null;
            ShipViewEye = null;
            CameraIdBeforeShipView = null;
            IsThirdPersonLocked = false;
            ReturnsToFirstPersonAfterLock = false;
        }
    }
}
