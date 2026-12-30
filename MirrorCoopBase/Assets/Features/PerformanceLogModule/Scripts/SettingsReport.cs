using System;
using System.Globalization;
using System.Linq;
using Features.SettingsModule.Data;
using Features.SettingsModule.Video;

namespace Features.PerformanceLogModule {
    // The player's video settings and the graphics preset they make, at the start and at each change. The others do not
    // change the speed, and a microphone's name may be personal.
    public sealed class SettingsReport {
        private const string NO_PRESET = "Custom";
        private const string VIDEO_KEYS = "video.";

        private readonly PerformanceLog _log;
        private readonly SettingsModel _settings;
        private readonly VideoSettingsConfiguration _configuration;

        public SettingsReport(PerformanceLog log, SettingsModel settings, VideoSettingsConfiguration configuration) {
            _log = log;
            _settings = settings;
            _configuration = configuration;
        }

        private string Preset =>
            _configuration.GraphicsPresets.FirstOrDefault(preset => preset.Matches(_settings))?.Label ?? NO_PRESET;

        public void Begin() {
            string values = string.Join(" ", _settings.Definitions.Where(definition => IsVideo(definition.Key))
                .Select(definition => $"{definition.Key}={ValueOf(definition.Key)}"));
            _log.Write("settings", $"preset={Preset} {values}");
            _settings.OnValueChanged += OnValueChanged;
        }

        public void End() =>
            _settings.OnValueChanged -= OnValueChanged;

        private void OnValueChanged(string key) {
            if (IsVideo(key))
                _log.Write("setting_changed", $"{key}={ValueOf(key)} preset={Preset}");
        }

        private static bool IsVideo(string key) =>
            key.StartsWith(VIDEO_KEYS, StringComparison.Ordinal);

        private string ValueOf(string key) =>
            _settings.ToggleValues.TryGetValue(key, out bool isOn) ? (isOn ? "on" : "off")
            : _settings.SliderValues.TryGetValue(key, out float number) ? number.ToString("0.##", CultureInfo.InvariantCulture)
            : _settings.ChoiceValues.TryGetValue(key, out string option) ? option : "?";
    }
}
