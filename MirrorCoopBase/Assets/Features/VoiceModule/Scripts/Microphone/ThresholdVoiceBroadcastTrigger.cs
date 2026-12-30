using Dissonance;
using UnityEngine;

namespace Features.VoiceModule.Microphone {
    // Dissonance's trigger that also asks for loudness: the voice is sent when the detector hears speech and the
    // microphone is over the player's threshold.
    public sealed class ThresholdVoiceBroadcastTrigger : VoiceBroadcastTrigger {
        [SerializeField] private MicrophoneThresholdGate _thresholdGate;

        protected override bool IsUserActivated() =>
            _thresholdGate.IsOpen && base.IsUserActivated();
    }
}
