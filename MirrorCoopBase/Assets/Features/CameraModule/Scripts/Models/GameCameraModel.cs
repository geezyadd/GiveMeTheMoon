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
        // The pilot's view of the whole ship: while set, the mouse turns the view around this anchor. It has a pivot of
        // its own, so the player's look stays as it was and the cameras blend from one to the other.
        public Transform ShipViewAnchor { get; internal set; }
        // Where the eye stands from the anchor, in the view's own frame.
        public Vector3 ShipViewEyeOffset { get; internal set; }
        // The view may turn all the way round over the top.
        public bool IsShipViewOverTheTop { get; internal set; }
        public float ShipViewRoll { get; internal set; }
        public float ShipViewStartPitch { get; internal set; }
        public Transform ShipViewPivot { get; internal set; }
        // Where the ship camera stands: behind the pivot and turned with it.
        public Transform ShipViewEye { get; internal set; }
        public string CameraIdBeforeShipView { get; internal set; }
        // The local player's body is out of the player's hands (a ragdoll, an emote, a flight): the view stays third
        // person and the camera switch does nothing. The first-person camera it left, if any, comes back after it.
        public bool IsThirdPersonLocked { get; internal set; }
        public bool ReturnsToFirstPersonAfterLock { get; internal set; }

        // A place played in first person only: the view stays there and the camera switch does nothing. Stronger than the
        // third-person lock. The camera it left comes back after it.
        public bool IsFirstPersonLocked { get; internal set; }
        public string CameraIdBeforeFirstPersonLock { get; internal set; }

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
            ShipViewPivot = null;
            ShipViewEye = null;
            CameraIdBeforeShipView = null;
            IsThirdPersonLocked = false;
            ReturnsToFirstPersonAfterLock = false;
            IsFirstPersonLocked = false;
            CameraIdBeforeFirstPersonLock = null;
        }
    }
}
