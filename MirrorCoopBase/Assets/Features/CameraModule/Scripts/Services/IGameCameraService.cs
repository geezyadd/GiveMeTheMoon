using System;
using UnityEngine;

namespace Features.CameraModule.Scripts.Services {
    public interface IGameCameraService {
        event Action LookApplied;
        // Every frame right after the camera has moved: it and everything else stand as they are drawn this frame.
        event Action CameraMoved;

        string ActiveId { get; }
        Camera OutputCamera { get; }
        // The pilot's view of the whole ship is on.
        bool IsShipView { get; }

        void Register(GameCamera camera);
        void Unregister(GameCamera camera);
        void BindToLocalPlayer(Transform follow, Transform lookAt, Transform eye);
        void RetargetOrbit(Transform follow);
        void HoldOrbit();
        void ClearLocalPlayer();
        void BlendTo(string id, float duration = -1f);
        void ToggleFpAndTp();
        // While locked the view is third person and ToggleFpAndTp does nothing; unlocked, a first-person view it left
        // comes back. A station's or the pilot's view is left alone.
        void SetThirdPersonLock(bool isLocked);
        void BeginFixedView(Transform eye);
        void EndFixedView();
        // The far view around the anchor (the pilot's, of the whole ship), and back to the camera before it. Both are cuts.
        void BeginShipView(Transform anchor);
        void EndShipView();
        // An orbit view around the anchor at a distance, looking along viewForward at first; the mouse turns it around
        // the anchor (in the anchor's frame: give a non-turning anchor so nothing but the mouse turns the view). The
        // cameras blend both ways over blendSeconds. It shares the ship view's camera: one of the two at a time.
        void BeginOrbitView(Transform anchor, float distance, Vector3 viewForward, float blendSeconds);
        void EndOrbitView(float blendSeconds);
        bool TryGet(string id, out GameCamera camera);
    }
}
