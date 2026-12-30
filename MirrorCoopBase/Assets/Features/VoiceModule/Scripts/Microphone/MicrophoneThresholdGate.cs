using System;
using Dissonance;
using Dissonance.Audio.Capture;
using Features.SettingsModule.Data;
using NAudio.Wave;
using UnityEngine;
using Zenject;

namespace Features.VoiceModule.Microphone {
    // Beside DissonanceComms on VoiceChat. Says whether the microphone is loud enough to be sent: listens to the
    // recorded sound and holds it against the player's threshold setting (VoiceThreshold).
    public sealed class MicrophoneThresholdGate : MonoBehaviour, IMicrophoneSubscriber {
        [SerializeField] private DissonanceComms _comms;

        private SettingsModel _settingsModel;
        private MicrophoneLevelModel _levelModel;
        private VoiceThreshold _threshold;

        // Set on the main thread, read on Dissonance's.
        private volatile float _thresholdDecibels;
        // Set on Dissonance's thread, read on the main one.
        private volatile bool _isOpen;

        public bool IsOpen => _isOpen;

        [Inject]
        private void InjectDependencies(
            SettingsModel settingsModel,
            MicrophoneLevelModel levelModel,
            VoiceConfiguration voiceConfiguration) {
            _settingsModel = settingsModel;
            _levelModel = levelModel;
            _threshold = new VoiceThreshold(voiceConfiguration.ThresholdHoldSeconds);
        }

        private void OnEnable() {
            _settingsModel.OnValueChanged += OnSettingChanged;
            ReadThreshold();
            _comms.SubscribeToRecordedAudio(this);
        }

        private void OnDisable() {
            _settingsModel.OnValueChanged -= OnSettingChanged;
            _comms.UnsubscribeFromRecordedAudio(this);
            _isOpen = false;
            _levelModel.Decibels = MicrophoneLevel.SILENCE;
        }

        private void OnSettingChanged(string key) {
            if (key == SettingKeys.MICROPHONE_THRESHOLD)
                ReadThreshold();
        }

        private void ReadThreshold() =>
            _thresholdDecibels = _settingsModel.GetSlider(SettingKeys.MICROPHONE_THRESHOLD);

        void IMicrophoneSubscriber.ReceiveMicrophoneData(ArraySegment<float> buffer, WaveFormat format) {
            float decibels = MicrophoneLevel.Measure(buffer);
            _levelModel.Decibels = decibels;
            _isOpen = _threshold.Advance(decibels, _thresholdDecibels, (float)buffer.Count / format.SampleRate);
        }

        void IMicrophoneSubscriber.Reset() {
            _threshold.Close();
            _isOpen = false;
            _levelModel.Decibels = MicrophoneLevel.SILENCE;
        }
    }
}
