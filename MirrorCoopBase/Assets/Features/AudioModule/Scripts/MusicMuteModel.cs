using System.Collections.Generic;

namespace Features.AudioModule {
    // Local: who plays its own music now and wants the session music muted (the dance floor's music, for one). The
    // music is muted while anyone holds the mute, and only quiet while someone asks for quiet (a cutscene).
    public sealed class MusicMuteModel {
        private readonly HashSet<object> _holders = new();
        private readonly HashSet<object> _quietHolders = new();

        public bool IsMuted => _holders.Count > 0;
        public bool IsQuiet => _quietHolders.Count > 0;

        public void Hold(object holder) =>
            _holders.Add(holder);

        public void HoldQuiet(object holder) =>
            _quietHolders.Add(holder);

        // Both the mute and the quiet.
        public void Release(object holder) {
            _holders.Remove(holder);
            _quietHolders.Remove(holder);
        }
    }
}
