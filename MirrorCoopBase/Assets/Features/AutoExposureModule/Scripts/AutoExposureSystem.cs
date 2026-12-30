using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Zenject;

namespace Features.AutoExposureModule {
    // Exposes the player's own view while the model has it on. A camera that draws into a texture (a preview) is left alone.
    public sealed class AutoExposureSystem : IInitializable, IDisposable {
        private readonly AutoExposureModel _model;
        private readonly IAutoExposureRenderer _renderer;

        private Camera _knownCamera;
        private UniversalAdditionalCameraData _knownCameraData;

        public AutoExposureSystem(AutoExposureModel model, IAutoExposureRenderer renderer) {
            _model = model;
            _renderer = renderer;
        }

        public void Initialize() =>
            RenderPipelineManager.beginCameraRendering += OnBeginCameraRendering;

        public void Dispose() =>
            RenderPipelineManager.beginCameraRendering -= OnBeginCameraRendering;

        private void OnBeginCameraRendering(ScriptableRenderContext context, Camera camera) {
            if (_model.IsOn == false) {
                _knownCamera = null;
                return;
            }

            if (camera.cameraType != CameraType.Game || camera.targetTexture != null || camera.CompareTag("MainCamera") == false)
                return;

            // The camera's URP data is looked up once per camera; a new view (turned on, another scene) starts exposed.
            if (camera != _knownCamera) {
                _knownCamera = camera;
                _knownCameraData = camera.GetUniversalAdditionalCameraData();
                _renderer.Restart();
            }

            if (_knownCameraData.renderType == CameraRenderType.Base)
                _renderer.Enqueue(_knownCameraData.scriptableRenderer);
        }
    }
}
