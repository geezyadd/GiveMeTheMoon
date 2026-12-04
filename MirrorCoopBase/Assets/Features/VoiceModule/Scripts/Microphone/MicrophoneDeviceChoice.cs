using System;
using System.Collections.Generic;

namespace Features.VoiceModule.Microphone {
    // What the microphone setting's value means. The value is a device name as FMOD lists it (the list Dissonance's
    // FMODMicrophoneInput records from); empty is the system's default device.
    public static class MicrophoneDeviceChoice {
        public const string DEFAULT_ID = "";

        // The device to record from: the chosen one while it is connected, otherwise null (the system's default).
        public static string Resolve(string chosenId, IReadOnlyList<string> connectedDevices) {
            if (string.IsNullOrEmpty(chosenId))
                return null;

            foreach (string device in connectedDevices)
                if (string.Equals(device, chosenId, StringComparison.OrdinalIgnoreCase))
                    return device;

            return null;
        }
    }
}
