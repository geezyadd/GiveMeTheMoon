using UnityEngine;

namespace Features.VoiceModule.Passages {
    // Where a voice comes from for the local listener, whether a passage carried it, so the way does not fade it, and how
    // big its speaker seems.
    public readonly struct VoiceSource {
        public VoiceSource(Vector3 position, bool isCarried, VoiceSize size) {
            Size = size;
            Position = position;
            IsCarried = isCarried;
        }

        public Vector3 Position { get; }

        public bool IsCarried { get; }

        public VoiceSize Size { get; }
    }
}
