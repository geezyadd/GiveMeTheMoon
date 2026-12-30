using Features.CameraModule.Scripts.Services;
using Features.DioramaModule.Stand;
using UnityEngine;
using Zenject;

namespace Features.DioramaModule.Level {
    // Paints the level on the television's glass, live, while somebody on this peer is near enough to see it.
    public sealed class DioramaScreen : MonoBehaviour {
        private const int DEPTH_BITS = 24;
        private const int SAMPLES = 4;

        private static readonly int PICTURE = Shader.PropertyToID("_BaseMap");
        private static readonly int POWER = Shader.PropertyToID("_Power");

        [SerializeField] private DioramaSeam _seam;
        [Tooltip("Stands in the level, off by default.")]
        [SerializeField] private Camera _camera;
        [SerializeField] private Renderer _glass;
        [SerializeField, Min(1f)] private float _seenDistance = 25f;
        [SerializeField, Min(64)] private int _pictureHeight = 900;
        [Tooltip("The tube is off while this stand's level is off. Empty = never.")]
        [SerializeField] private DioramaStand _stand;
        [Tooltip("How long the tube takes to open once the level is on.")]
        [SerializeField, Min(0.01f)] private float _switchSeconds = 0.7f;

        private IGameCameraService _cameras;
        private RenderTexture _picture;
        private MaterialPropertyBlock _block;
        private float _power;

        private bool IsLevelOn => _stand == null || _stand.IsLevelOn;

        [Inject]
        private void InjectDependencies(IGameCameraService cameras) =>
            _cameras = cameras;

        private void Awake() {
            Vector2 size = _seam.GlassSize;
            int width = Mathf.RoundToInt(_pictureHeight * size.x / size.y);
            _picture = new RenderTexture(width, _pictureHeight, DEPTH_BITS, RenderTextureFormat.DefaultHDR) {
                antiAliasing = SAMPLES,
                // The tube's glow is read from the blurred levels.
                useMipMap = true
            };
            _camera.targetTexture = _picture;
            _block = new MaterialPropertyBlock();
            _block.SetTexture(PICTURE, _picture);
            _power = IsLevelOn ? 1f : 0f;
            ShowPower();
        }

        private void LateUpdate() {
            Switch();
            Camera view = _cameras.OutputCamera;
            bool isOn = view != null && IsLevelOn && IsSeenFrom(view.transform.position);
            _camera.enabled = isOn;
            if (isOn == false)
                return;

            Pose pose = _seam.LevelPose;
            _camera.transform.SetPositionAndRotation(pose.position, pose.rotation);
            _camera.fieldOfView = _seam.GetPaintFieldOfView(view.aspect);
        }

        private void Switch() {
            float wanted = IsLevelOn ? 1f : 0f;
            if (_power == wanted)
                return;

            _power = Mathf.MoveTowards(_power, wanted, Time.deltaTime / _switchSeconds);
            ShowPower();
        }

        private void ShowPower() {
            _block.SetFloat(POWER, _power);
            _glass.SetPropertyBlock(_block);
        }

        // The glass is the next game's.
        private void OnDisable() {
            if (_power == 0f || _glass == null)
                return;

            _power = 0f;
            ShowPower();
        }

        private void OnDestroy() {
            _camera.targetTexture = null;
            _picture.Release();
            Destroy(_picture);
        }

        private bool IsSeenFrom(Vector3 eye) =>
            (eye - _seam.GlassPosition).sqrMagnitude <= _seenDistance * _seenDistance;
    }
}
