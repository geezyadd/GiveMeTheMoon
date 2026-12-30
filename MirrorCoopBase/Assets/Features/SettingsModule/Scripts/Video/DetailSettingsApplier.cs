using System;
using Features.SettingsModule.Data;
using UnityEngine;
using Zenject;

namespace Features.SettingsModule.Video {
    // Model detail and texture quality from the player's settings into the engine's quality level. The values the project
    // started with are restored on dispose, so a run in the editor does not change the project's quality settings.
    public sealed class DetailSettingsApplier : IInitializable, IDisposable {
        private readonly SettingsModel _settingsModel;
        private readonly VideoSettingsConfiguration _configuration;

        private float _startupLodBias;
        private int _startupSkippedSizes;

        public DetailSettingsApplier(SettingsModel settingsModel, VideoSettingsConfiguration configuration) {
            _settingsModel = settingsModel;
            _configuration = configuration;
        }

        public void Initialize() {
            _startupLodBias = QualitySettings.lodBias;
            _startupSkippedSizes = QualitySettings.globalTextureMipmapLimit;
            Apply();
            _settingsModel.OnValueChanged += OnValueChanged;
        }

        public void Dispose() {
            _settingsModel.OnValueChanged -= OnValueChanged;
            QualitySettings.lodBias = _startupLodBias;
            QualitySettings.globalTextureMipmapLimit = _startupSkippedSizes;
        }

        private void OnValueChanged(string key) {
            if (key == SettingKeys.MODEL_DETAIL || key == SettingKeys.TEXTURE_QUALITY)
                Apply();
        }

        private void Apply() {
            if (_configuration.TryGetLodBias(_settingsModel.GetChoice(SettingKeys.MODEL_DETAIL), out float lodBias))
                QualitySettings.lodBias = lodBias;

            if (_configuration.TryGetSkippedTextureSizes(_settingsModel.GetChoice(SettingKeys.TEXTURE_QUALITY), out int skippedSizes))
                QualitySettings.globalTextureMipmapLimit = skippedSizes;
        }
    }
}
