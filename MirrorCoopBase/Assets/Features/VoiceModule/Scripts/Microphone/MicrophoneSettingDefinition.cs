using System.Collections.Generic;
using Dissonance.Integrations.FMOD_Recording;
using Features.SettingsModule.Data;
using UnityEngine;

namespace Features.VoiceModule.Microphone {
    // The microphone the voice chat records from. Its options are not data: "System default" (the empty id) first,
    // then the connected recording devices FMOD lists, the way Dissonance's FMODMicrophoneInput sees them, built when
    // the settings window asks. A chosen device that is not connected shows, and records, as the default; its value
    // is kept, so the device is used again once it is back.
    [CreateAssetMenu(
        fileName = nameof(MicrophoneSettingDefinition),
        menuName = "Configurations/VoiceModule/" + nameof(MicrophoneSettingDefinition))]
    public sealed class MicrophoneSettingDefinition : ChoiceSettingDefinitionBase {
        [Tooltip("The label of the option that records from the system's default microphone.")]
        [SerializeField] private string _defaultLabel = "System default";

        private readonly List<string> _devices = new();

        public override bool AcceptsOption(string optionId) =>
            optionId != null;

        public override IReadOnlyList<SettingChoiceOption> GetOptions() {
            FMODMicrophoneInput.GetDevices(_devices);
            List<SettingChoiceOption> options = new() { new SettingChoiceOption(MicrophoneDeviceChoice.DEFAULT_ID, _defaultLabel) };
            HashSet<string> seen = new();
            foreach (string device in _devices)
                if (string.IsNullOrEmpty(device) == false && seen.Add(device))
                    options.Add(new SettingChoiceOption(device, device));

            return options;
        }

        public override string ResolveShownOptionId(string optionId) {
            FMODMicrophoneInput.GetDevices(_devices);
            return MicrophoneDeviceChoice.Resolve(optionId, _devices) ?? MicrophoneDeviceChoice.DEFAULT_ID;
        }
    }
}
