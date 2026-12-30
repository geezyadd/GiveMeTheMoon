using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Features.DiveModule.Planet {
    // The far planet as it is seen: in the game's cameras it is drawn without the scene's fog (DivePlanetRenderPass).
    // While it is there the light behind the rocks (BackdropSunRays.shader) keeps off it.
    public sealed class DivePlanetView : MonoBehaviour {
        // Its middle and radius; radius 0: no planet.
        private static readonly int PLANET_SPHERE = Shader.PropertyToID("_DivePlanetSphere");

        [SerializeField] private MeshRenderer _meshRenderer;
        [Tooltip("The sphere of air round it.")]
        [SerializeField] private MeshRenderer _atmosphere;
        [Tooltip("The bit of the rendering layer only the planet's renderer has.")]
        [SerializeField] private uint _renderingLayer = 128;

        private DivePlanetRenderPass _pass;

        public Vector3 Center => transform.position;
        // The planet's mesh is 1 m across.
        public float Radius => transform.lossyScale.x * 0.5f;

        public bool IsShown {
            get => _meshRenderer.enabled;
            set {
                _meshRenderer.enabled = value;
                _atmosphere.enabled = value;
                TellSphere(value);
            }
        }

        private void Awake() =>
            _pass = new DivePlanetRenderPass(_renderingLayer);

        private void OnEnable() {
            RenderPipelineManager.beginCameraRendering += OnBeginCameraRendering;
            TellSphere(IsShown);
        }

        private void OnDisable() {
            RenderPipelineManager.beginCameraRendering -= OnBeginCameraRendering;
            TellSphere(false);
        }

        private void TellSphere(bool isThere) {
            Vector3 center = Center;
            Shader.SetGlobalVector(PLANET_SPHERE, new Vector4(center.x, center.y, center.z, isThere ? Radius : 0f));
        }

        private void OnBeginCameraRendering(ScriptableRenderContext context, Camera viewer) {
            if (_meshRenderer.enabled == false || RenderSettings.fog == false || viewer.cameraType != CameraType.Game)
                return;

            UniversalAdditionalCameraData cameraData = viewer.GetUniversalAdditionalCameraData();
            if (cameraData.renderType == CameraRenderType.Base)
                cameraData.scriptableRenderer.EnqueuePass(_pass);
        }
    }
}
