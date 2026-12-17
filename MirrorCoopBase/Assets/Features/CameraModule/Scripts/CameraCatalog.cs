using UnityEngine;

namespace Features.CameraModule.Scripts {
    [CreateAssetMenu(menuName = "Game/Camera Catalog", fileName = "CameraCatalog")]
    public sealed class CameraCatalog : ScriptableObject {
        [SerializeField] private string _startupCameraId = CameraIds.TPCamera;
        [SerializeField] private float _defaultBlendSeconds = 0.45f;
        [Tooltip("How far the look turns down (negative) and up, degrees: 89 is almost straight down / up (90 would lose " +
            "the yaw). Was -70 / 70 until 2026-12-17.")]
        [SerializeField, Range(-89f, 0f)] private float _minPitch = -89f;
        [SerializeField, Range(0f, 89f)] private float _maxPitch = 89f;
        [Tooltip("The third-person camera's field of view is the first-person one (a player setting) plus this, in degrees.")]
        [SerializeField] private float _thirdPersonFieldOfViewOffset = 20f;
        [Header("Speed widening (the view widens as the player flies fast)")]
        [Tooltip("The body's speed the view starts to widen at, metres a second (the walk stays below it).")]
        [SerializeField, Min(0f)] private float _speedWideningStartSpeed = 8f;
        [Tooltip("The body's speed the view is widest at, metres a second.")]
        [SerializeField, Min(0.01f)] private float _speedWideningFullSpeed = 30f;
        [Tooltip("How much wider the view is at the full speed, degrees; 0 is off.")]
        [SerializeField, Min(0f)] private float _speedWideningDegrees = 10f;
        [Tooltip("How fast the view widens as the speed grows, seconds.")]
        [SerializeField, Min(0.01f)] private float _speedWideningRiseSeconds = 0.2f;
        [Tooltip("How slowly the view narrows back as the speed drops, seconds.")]
        [SerializeField, Min(0.01f)] private float _speedWideningFallSeconds = 0.5f;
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
        [Header("Free camera (filming)")]
        [Tooltip("The free camera's flying speed it starts at, meters per second.")]
        [SerializeField, Min(0.01f)] private float _freeCameraSpeed = 6f;
        [SerializeField, Min(0.01f)] private float _freeCameraMinSpeed = 0.5f;
        [SerializeField, Min(0.01f)] private float _freeCameraMaxSpeed = 60f;
        [Tooltip("One wheel notch multiplies (up) or divides (down) the speed by this.")]
        [SerializeField, Min(1.01f)] private float _freeCameraScrollStep = 1.25f;
        [Tooltip("Shift multiplies the speed by this.")]
        [SerializeField, Min(1f)] private float _freeCameraBoost = 3f;
        [Tooltip("How fast the flying speed follows the keys: higher is snappier, lower is smoother.")]
        [SerializeField, Min(0.1f)] private float _freeCameraMoveSharpness = 4f;
        [Tooltip("How fast the view follows the mouse: higher is snappier, lower is smoother.")]
        [SerializeField, Min(0.1f)] private float _freeCameraTurnSharpness = 8f;
        [SerializeField, Range(1f, 89.9f)] private float _freeCameraPitchLimit = 89f;

        public string StartupCameraId =>
            string.IsNullOrEmpty(_startupCameraId) ? CameraIds.TPCamera : _startupCameraId;

        public float DefaultBlendSeconds => _defaultBlendSeconds;
        public float MinPitch => _minPitch;
        public float MaxPitch => _maxPitch;
        public float ThirdPersonFieldOfViewOffset => _thirdPersonFieldOfViewOffset;
        public float SpeedWideningStartSpeed => _speedWideningStartSpeed;
        public float SpeedWideningFullSpeed => _speedWideningFullSpeed;
        public float SpeedWideningDegrees => _speedWideningDegrees;
        public float SpeedWideningRiseSeconds => _speedWideningRiseSeconds;
        public float SpeedWideningFallSeconds => _speedWideningFallSeconds;
        public GameCamera FpCameraPrefab => _fpCameraPrefab;
        public GameCamera TpCameraPrefab => _tpCameraPrefab;
        public GameCamera ShipCameraPrefab => _shipCameraPrefab;
        public float ShipViewDistance => _shipViewDistance;
        public float ShipViewStartPitch => _shipViewStartPitch;
        public GameObject CameraRootPrefab => _cameraRootPrefab;
        public CameraLookRig LookPivotPrefab => _lookPivotPrefab;
        public float FreeCameraSpeed => _freeCameraSpeed;
        public float FreeCameraMinSpeed => _freeCameraMinSpeed;
        public float FreeCameraMaxSpeed => _freeCameraMaxSpeed;
        public float FreeCameraScrollStep => _freeCameraScrollStep;
        public float FreeCameraBoost => _freeCameraBoost;
        public float FreeCameraMoveSharpness => _freeCameraMoveSharpness;
        public float FreeCameraTurnSharpness => _freeCameraTurnSharpness;
        public float FreeCameraPitchLimit => _freeCameraPitchLimit;
    }
}
