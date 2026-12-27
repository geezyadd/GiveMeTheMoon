using UnityEngine;
using UnityEngine.Rendering;

namespace Features.MenuSkitModule {
    // For a camera that films the television its own picture is shown on. The screen is brighter than the picture it shows,
    // so each pass through the camera made it brighter again, up to a white glare. While this camera draws, the screen's
    // shader is told it is being filmed and gives back a little less than it got.
    [RequireComponent(typeof(Camera))]
    public sealed class MenuSkitSelfFilmingCamera : MonoBehaviour {
        private static readonly int FilmedId = Shader.PropertyToID("_MenuSkitScreenFilmed");

        private Camera _camera;

        private void Awake() =>
            _camera = GetComponent<Camera>();

        private void OnEnable() {
            RenderPipelineManager.beginCameraRendering += BeginFilming;
            RenderPipelineManager.endCameraRendering += EndFilming;
        }

        private void OnDisable() {
            RenderPipelineManager.beginCameraRendering -= BeginFilming;
            RenderPipelineManager.endCameraRendering -= EndFilming;
            Shader.SetGlobalFloat(FilmedId, 0f);
        }

        private void BeginFilming(ScriptableRenderContext context, Camera drawn) {
            if (drawn == _camera)
                Shader.SetGlobalFloat(FilmedId, 1f);
        }

        private void EndFilming(ScriptableRenderContext context, Camera drawn) {
            if (drawn == _camera)
                Shader.SetGlobalFloat(FilmedId, 0f);
        }
    }
}
