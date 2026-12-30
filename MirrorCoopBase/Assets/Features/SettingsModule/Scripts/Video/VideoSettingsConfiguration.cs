using System.Collections.Generic;
using UnityEngine;

namespace Features.SettingsModule.Video {
    // What the video settings' option ids mean for the engine: window modes, MSAA samples, shadow levels, model
    // detail, texture sizes, ambient occlusion; the graphics presets and the dynamic resolution's numbers.
    [CreateAssetMenu(
        fileName = nameof(VideoSettingsConfiguration) + "_Default",
        menuName = "Configurations/SettingsModule/" + nameof(VideoSettingsConfiguration))]
    public sealed class VideoSettingsConfiguration : ScriptableObject {
        [Tooltip("Cheapest first. One of them has the settings' defaults.")]
        [SerializeField] private List<GraphicsPreset> _graphicsPresets = new();
        [SerializeField] private List<WindowModeOption> _windowModes = new();
        [SerializeField] private List<AntiAliasingOption> _antiAliasing = new();
        [SerializeField] private List<ShadowQualityLevel> _shadowLevels = new();
        [SerializeField] private List<ModelDetailOption> _modelDetails = new();
        [SerializeField] private List<TextureQualityOption> _textureQualities = new();
        [SerializeField] private List<AmbientOcclusionOption> _ambientOcclusions = new();
        [SerializeField] private DynamicResolutionOptions _dynamicResolution = new();
        [Tooltip("The FPS limit option that means no limit; the other options' ids are the frame rate itself.")]
        [SerializeField] private string _unlimitedFrameRateOptionId = "unlimited";

        public IReadOnlyList<GraphicsPreset> GraphicsPresets => _graphicsPresets;
        public DynamicResolutionOptions DynamicResolution => _dynamicResolution;
        public string UnlimitedFrameRateOptionId => _unlimitedFrameRateOptionId;

        public bool TryGetWindowMode(string optionId, out FullScreenMode mode) {
            foreach (WindowModeOption option in _windowModes)
                if (option.OptionId == optionId) {
                    mode = option.Mode;
                    return true;
                }

            mode = default;
            return false;
        }

        public bool TryGetAntiAliasingSamples(string optionId, out int samples) {
            foreach (AntiAliasingOption option in _antiAliasing)
                if (option.OptionId == optionId) {
                    samples = option.Samples;
                    return true;
                }

            samples = 1;
            return false;
        }

        public bool TryGetShadowLevel(string optionId, out ShadowQualityLevel level) {
            foreach (ShadowQualityLevel candidate in _shadowLevels)
                if (candidate.OptionId == optionId) {
                    level = candidate;
                    return true;
                }

            level = null;
            return false;
        }

        public bool TryGetLodBias(string optionId, out float lodBias) {
            foreach (ModelDetailOption option in _modelDetails)
                if (option.OptionId == optionId) {
                    lodBias = option.LodBias;
                    return true;
                }

            lodBias = 1f;
            return false;
        }

        public bool TryGetAmbientOcclusionRenderer(string optionId, out int renderer) {
            foreach (AmbientOcclusionOption option in _ambientOcclusions)
                if (option.OptionId == optionId) {
                    renderer = option.Renderer;
                    return true;
                }

            renderer = 0;
            return false;
        }

        public bool TryGetSkippedTextureSizes(string optionId, out int skippedSizes) {
            foreach (TextureQualityOption option in _textureQualities)
                if (option.OptionId == optionId) {
                    skippedSizes = option.SkippedSizes;
                    return true;
                }

            skippedSizes = 0;
            return false;
        }
    }
}
