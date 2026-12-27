using Features.CameraModule.Scripts.Models;
using UnityEngine;
using Zenject;

namespace Features.MenuModule.Scripts.Background {
    // Holds the camera of the main menu on this object's pose with its own field of view, so every player sees the same
    // picture whatever their settings are.
    public sealed class MenuBackdropCamera : MonoBehaviour {
        [Tooltip("Vertical, degrees.")]
        [SerializeField, Range(10f, 130f)] private float _fieldOfView = 99.2f;

        private CinematicCameraModel _camera;

        [Inject]
        private void InjectDependencies(CinematicCameraModel cinematicCamera) =>
            _camera = cinematicCamera;

        private void Update() {
            if (_camera == null)
                return;

            _camera.Position = transform.position;
            _camera.Rotation = transform.rotation;
            _camera.FieldOfView = _fieldOfView;
            _camera.Weight = 1f;
            _camera.IsActive = true;
        }

        private void OnDisable() {
            if (_camera != null)
                _camera.IsActive = false;
        }
    }
}
