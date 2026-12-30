using System;
using Features.SettingsModule.Data;
using UnityEngine;

namespace Features.SettingsModule.Video {
    // A graphics preset: the value of every setting that trades looks for speed. Not a setting itself and not saved:
    // a preset is on while the settings have its values.
    [Serializable]
    public sealed class GraphicsPreset {
        [SerializeField] private string _label;
        [Header("Option ids")]
        [SerializeField] private string _shadowQuality;
        [SerializeField] private string _antiAliasing;
        [SerializeField] private string _modelDetail;
        [SerializeField] private string _textureQuality;
        [SerializeField] private string _ambientOcclusion;
        [Header("Values")]
        [Tooltip("Percent, on the render scale slider's steps.")]
        [SerializeField] private float _renderScale = 100f;

        public string Label => _label;

        public void WriteTo(SettingsModel model) {
            model.SetChoice(SettingKeys.SHADOW_QUALITY, _shadowQuality);
            model.SetChoice(SettingKeys.ANTI_ALIASING, _antiAliasing);
            model.SetChoice(SettingKeys.MODEL_DETAIL, _modelDetail);
            model.SetChoice(SettingKeys.TEXTURE_QUALITY, _textureQuality);
            model.SetChoice(SettingKeys.AMBIENT_OCCLUSION, _ambientOcclusion);
            model.SetSlider(SettingKeys.RENDER_SCALE, _renderScale);
        }

        public bool Matches(SettingsModel model) =>
            model.GetChoice(SettingKeys.SHADOW_QUALITY) == _shadowQuality
            && model.GetChoice(SettingKeys.ANTI_ALIASING) == _antiAliasing
            && model.GetChoice(SettingKeys.MODEL_DETAIL) == _modelDetail
            && model.GetChoice(SettingKeys.TEXTURE_QUALITY) == _textureQuality
            && model.GetChoice(SettingKeys.AMBIENT_OCCLUSION) == _ambientOcclusion
            && Mathf.Abs(model.GetSlider(SettingKeys.RENDER_SCALE) - _renderScale) < 0.01f;
    }
}
