using Features.CameraModule.Scripts;
using Features.CameraModule.Scripts.Models;
using Features.CameraModule.Scripts.Services;
using Features.CharacterMovableModule.Scripts;
using Features.CharacterMovableModule.Scripts.Models;
using UnityEngine;
using UnityEngine.Rendering;
using Zenject;

namespace Features.PlayerBodyModule {
    // Hides the player's own model (the body mesh and the face parts) while the player looks through the first-person
    // camera: those renderers then only cast shadows. In the third-person view, the free camera, a scripted shot, and for everyone else,
    // the whole body is drawn. The hands stay in first person, for what they hold, but not while the player can only move
    // (PlayerActionLockModel).
    public sealed class OwnBodyHider : MonoBehaviour {
        [SerializeField] private CharacterMovableBase _movable;
        [SerializeField] private Renderer[] _renderers = new Renderer[0];
        [Tooltip("Hidden in first person only while the player can only move.")]
        [SerializeField] private Renderer[] _hands = new Renderer[0];

        private IGameCameraService _cameras;
        private PlayerActionLockModel _actionLock;
        private FreeCameraModel _freeCamera;
        private CinematicCameraModel _cinematicCamera;
        private bool _isHidden;
        private bool _areHandsHidden;

        [Inject]
        private void Construct(IGameCameraService cameras, FreeCameraModel freeCamera,
                               CinematicCameraModel cinematicCamera, PlayerActionLockModel actionLock) {
            _actionLock = actionLock;
            _cinematicCamera = cinematicCamera;
            _cameras = cameras;
            _freeCamera = freeCamera;
        }

        private void LateUpdate() {
            bool hide = _movable != null && _movable.isLocalPlayer && _cameras != null
                        && _cameras.ActiveId == CameraIds.FPCamera && _freeCamera.IsActive == false
                        && _cinematicCamera.IsActive == false;
            SetHidden(_renderers, hide, ref _isHidden);
            SetHidden(_hands, hide && _actionLock.IsLocked, ref _areHandsHidden);
        }

        private static void SetHidden(Renderer[] renderers, bool hide, ref bool isHidden) {
            if (hide == isHidden)
                return;

            ShadowCastingMode mode = hide ? ShadowCastingMode.ShadowsOnly : ShadowCastingMode.On;
            foreach (Renderer modelRenderer in renderers)
                if (modelRenderer != null)
                    modelRenderer.shadowCastingMode = mode;
            isHidden = hide;
        }
    }
}
