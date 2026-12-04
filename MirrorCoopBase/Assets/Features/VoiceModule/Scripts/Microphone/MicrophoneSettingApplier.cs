using System.Collections.Generic;
using Dissonance;
using Dissonance.Integrations.FMOD_Recording;
using Features.SettingsModule.Data;
using UnityEngine;
using Zenject;

namespace Features.VoiceModule.Microphone {
    // Beside DissonanceComms on VoiceChat. Applies the microphone setting at startup and on every change: Dissonance
    // restarts the capture on the chosen device. A device that is not connected, or the empty default, records from
    // the system's default device.
    public sealed class MicrophoneSettingApplier : MonoBehaviour {
        [SerializeField] private DissonanceComms _comms;

        private readonly List<string> _devices = new();

        private SettingsModel _settingsModel;

        [Inject]
        private void InjectDependencies(SettingsModel settingsModel) =>
            _settingsModel = settingsModel;

        private void OnEnable() {
            _settingsModel.OnValueChanged += OnSettingChanged;
            Apply();
        }

        private void OnDisable() =>
            _settingsModel.OnValueChanged -= OnSettingChanged;

        private void OnSettingChanged(string key) {
            if (key == SettingKeys.MICROPHONE)
                Apply();
        }

        private void Apply() {
            FMODMicrophoneInput.GetDevices(_devices);
            _comms.MicrophoneName = MicrophoneDeviceChoice.Resolve(_settingsModel.GetChoice(SettingKeys.MICROPHONE), _devices);
        }
    }
}
