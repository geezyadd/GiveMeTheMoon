using System;
using System.Collections.Generic;
using Features.SettingsModule.Data;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Zenject;

namespace Features.SettingsModule.Video {
    // Ambient occlusion off, fast or full, for every game camera whichever scene it comes with: each option is a renderer of
    // the URP asset. They are renderers of their own, not a changed feature, so that a build keeps the shaders of all.
    public sealed class AmbientOcclusionSettingApplier : IInitializable, IDisposable {
        private readonly SettingsModel _settingsModel;
        private readonly VideoSettingsConfiguration _configuration;

        public AmbientOcclusionSettingApplier(SettingsModel settingsModel, VideoSettingsConfiguration configuration) {
            _settingsModel = settingsModel;
            _configuration = configuration;
        }

        public void Initialize() =>
            RenderPipelineManager.beginContextRendering += OnBeginRendering;

        public void Dispose() =>
            RenderPipelineManager.beginContextRendering -= OnBeginRendering;

        // Before URP reads the camera's renderer for this frame.
        private void OnBeginRendering(ScriptableRenderContext context, List<Camera> cameras) {
            if (_configuration.TryGetAmbientOcclusionRenderer(_settingsModel.GetChoice(SettingKeys.AMBIENT_OCCLUSION),
                    out int renderer) == false)
                return;

            foreach (Camera camera in cameras)
                if (camera.cameraType == CameraType.Game)
                    camera.GetUniversalAdditionalCameraData().SetRenderer(renderer);
        }
    }
}
