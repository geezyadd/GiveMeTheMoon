using Features.CameraModule.Scripts.Services;
using UnityEngine;
using Zenject;

namespace Features.DioramaModule.Level {
    // Paints the level on the television's glass, live, while somebody on this peer is near enough to see it.
    public sealed class DioramaScreen : MonoBehaviour {
        private const int DEPTH_BITS = 24;
        private const int SAMPLES = 4;

        private static readonly int PICTURE = Shader.PropertyToID("_BaseMap");

        [SerializeField] private DioramaSeam _seam;
        [Tooltip("Stands in the level, off by default.")]
        [SerializeField] private Camera _camera;
        [SerializeField] private Renderer _glass;
        [SerializeField, Min(1f)] private float _seenDistance = 25f;
        [SerializeField, Min(64)] private int _pictureHeight = 900;

        private IGameCameraService _cameras;
        private RenderTexture _picture;

        [Inject]
        private void InjectDependencies(IGameCameraService cameras) =>
            _cameras = cameras;

        private void Awake() {
            Vector2 size = _seam.GlassSize;
            int width = Mathf.RoundToInt(_pictureHeight * size.x / size.y);
            _picture = new RenderTexture(width, _pictureHeight, DEPTH_BITS, RenderTextureFormat.DefaultHDR) {
                antiAliasing = SAMPLES
            };
            _camera.targetTexture = _picture;
            var block = new MaterialPropertyBlock();
            block.SetTexture(PICTURE, _picture);
            _glass.SetPropertyBlock(block);
        }

        private void LateUpdate() {
            Camera view = _cameras.OutputCamera;
            bool isOn = view != null && IsSeenFrom(view.transform.position);
            _camera.enabled = isOn;
            if (isOn == false)
                return;

            Pose pose = _seam.LevelPose;
            _camera.transform.SetPositionAndRotation(pose.position, pose.rotation);
            _camera.fieldOfView = _seam.GetPaintFieldOfView(view.aspect);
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
