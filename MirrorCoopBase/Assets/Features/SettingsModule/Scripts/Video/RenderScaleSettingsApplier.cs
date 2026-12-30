using System;
using Features.SettingsModule.Data;
using UnityEngine;
using Zenject;

namespace Features.SettingsModule.Video {
    // The render scale: the player's own, and with dynamic resolution on a lower one while the video card cannot keep up.
    public sealed class RenderScaleSettingsApplier : IInitializable, ITickable, IDisposable {
        private const float PERCENT = 100f;
        private const float MILLISECONDS = 1000f;

        private readonly SettingsModel _settingsModel;
        private readonly VideoSettingsConfiguration _configuration;
        private readonly IRuntimeRenderPipelineAsset _pipeline;
        private readonly DynamicResolution _dynamicResolution;
        private readonly FrameTiming[] _timings = new FrameTiming[1];

        public RenderScaleSettingsApplier(SettingsModel settingsModel, VideoSettingsConfiguration configuration,
            IRuntimeRenderPipelineAsset pipeline) {
            _settingsModel = settingsModel;
            _configuration = configuration;
            _pipeline = pipeline;
            _dynamicResolution = new DynamicResolution(configuration.DynamicResolution);
        }

        private float ChosenScale => _settingsModel.GetSlider(SettingKeys.RENDER_SCALE) / PERCENT;

        public void Initialize() {
            ApplyChosen();
            _settingsModel.OnValueChanged += OnValueChanged;
        }

        public void Dispose() =>
            _settingsModel.OnValueChanged -= OnValueChanged;

        public void Tick() {
            if (_pipeline.Asset == null || _settingsModel.GetToggle(SettingKeys.DYNAMIC_RESOLUTION) == false)
                return;

            FrameTimingManager.CaptureFrameTimings();
            if (FrameTimingManager.GetLatestTimings(1, _timings) == 0)
                return;

            if (_dynamicResolution.Step((float)_timings[0].gpuFrameTime, MILLISECONDS / HeldFrameRate(), ChosenScale,
                    Time.unscaledDeltaTime))
                _pipeline.Asset.renderScale = _dynamicResolution.Scale;
        }

        private float HeldFrameRate() {
            float target = _configuration.DynamicResolution.TargetFrameRate;
            return Application.targetFrameRate > 0 ? Mathf.Min(target, Application.targetFrameRate) : target;
        }

        private void OnValueChanged(string key) {
            if (key == SettingKeys.RENDER_SCALE || key == SettingKeys.DYNAMIC_RESOLUTION)
                ApplyChosen();
        }

        private void ApplyChosen() {
            if (_pipeline.Asset == null)
                return;

            _dynamicResolution.Reset(ChosenScale);
            _pipeline.Asset.renderScale = ChosenScale;
        }
    }
}
