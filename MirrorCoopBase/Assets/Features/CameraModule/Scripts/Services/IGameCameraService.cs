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
        // While locked the player's own view is first person and ToggleFpAndTp does nothing, a third-person lock neither;
        // unlocked, the view before it comes back.
        void SetFirstPersonLock(bool isLocked);
        void BeginFixedView(Transform eye);
        void EndFixedView();
        // The far view around the anchor (the pilot's, of the whole ship), and back to the camera before it.
        void BeginShipView(Transform anchor);
        // The same with the eye elsewhere (metres from the anchor, in the view's frame), beginning at this pitch (degrees, plus
        // down); over the top, the mouse can turn it all the way round. With no blend time it is a cut.
        void BeginShipView(Transform anchor, Vector3 eyeOffset, float startPitch, bool goesOverTheTop,
            float blendSeconds = 0f);
        // Leans the ship view around its own forward, degrees, plus to the left; each ship view begins level.
        void RollShipView(float degrees);
        void EndShipView(float blendSeconds = 0f);
        bool TryGet(string id, out GameCamera camera);
    }
}
