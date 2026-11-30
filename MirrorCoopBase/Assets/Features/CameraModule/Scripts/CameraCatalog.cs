using UnityEngine;

namespace Features.CameraModule.Scripts {
    [CreateAssetMenu(menuName = "Game/Camera Catalog", fileName = "CameraCatalog")]
    public sealed class CameraCatalog : ScriptableObject {
        [SerializeField] private string _startupCameraId = CameraIds.TPCamera;
        [SerializeField] private float _defaultBlendSeconds = 0.45f;
        [SerializeField] private float _minPitch = -70f;
        [SerializeField] private float _maxPitch = 70f;
        [Tooltip("The third-person camera's field of view is the first-person one (a player setting) plus this, in degrees.")]
        [SerializeField] private float _thirdPersonFieldOfViewOffset = 20f;
        [SerializeField] private GameCamera _fpCameraPrefab;
        [SerializeField] private GameCamera _tpCameraPrefab;
        [Tooltip("The pilot's far view of the whole ship: it stands right on the view's eye (no follow offset).")]
        [SerializeField] private GameCamera _shipCameraPrefab;
        [Tooltip("How far from the ship's middle the ship view stands, meters.")]
        [SerializeField, Min(1f)] private float _shipViewDistance = 35f;
        [Tooltip("How far down the ship view looks when it begins, degrees.")]
        [SerializeField] private float _shipViewStartPitch = 20f;
        [Tooltip("The cameras' root: the output camera (main camera, audio listener, Cinemachine brain in manual " +
                 "update).")]
        [SerializeField] private GameObject _cameraRootPrefab;
        [Tooltip("The look pivot the cameras follow; it rides on the player's eye.")]
        [SerializeField] private CameraLookRig _lookPivotPrefab;

        public string StartupCameraId =>
            string.IsNullOrEmpty(_startupCameraId) ? CameraIds.TPCamera : _startupCameraId;

        public float DefaultBlendSeconds => _defaultBlendSeconds;
        public float MinPitch => _minPitch;
        public float MaxPitch => _maxPitch;
        public float ThirdPersonFieldOfViewOffset => _thirdPersonFieldOfViewOffset;
        public GameCamera FpCameraPrefab => _fpCameraPrefab;
        public GameCamera TpCameraPrefab => _tpCameraPrefab;
        public GameCamera ShipCameraPrefab => _shipCameraPrefab;
        public float ShipViewDistance => _shipViewDistance;
        public float ShipViewStartPitch => _shipViewStartPitch;
        public GameObject CameraRootPrefab => _cameraRootPrefab;
        public CameraLookRig LookPivotPrefab => _lookPivotPrefab;
    }
}
