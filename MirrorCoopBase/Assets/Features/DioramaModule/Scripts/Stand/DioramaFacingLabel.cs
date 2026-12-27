using Features.CameraModule.Scripts.Services;
using UnityEngine;
using Zenject;

namespace Features.DioramaModule.Stand {
    // A label in the world that always faces the player's view.
    public sealed class DioramaFacingLabel : MonoBehaviour {
        private IGameCameraService _cameras;

        [Inject]
        private void InjectDependencies(IGameCameraService cameras) =>
            _cameras = cameras;

        private void OnEnable() {
            _cameras.CameraMoved += FaceCamera;
            FaceCamera();
        }

        private void OnDisable() =>
            _cameras.CameraMoved -= FaceCamera;

        private void FaceCamera() {
            if (_cameras.OutputCamera != null)
                transform.rotation = _cameras.OutputCamera.transform.rotation;
        }
    }
}
