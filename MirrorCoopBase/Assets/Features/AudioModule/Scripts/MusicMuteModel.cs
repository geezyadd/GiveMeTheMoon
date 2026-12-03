using System.Collections.Generic;

namespace Features.AudioModule {
    // Local: who plays its own music now and wants the session music muted (the dance floor's music, for one). The
    // music is muted while anyone holds the mute.
    public sealed class MusicMuteModel {
        private readonly HashSet<object> _holders = new();

        public bool IsMuted => _holders.Count > 0;

        public void Hold(object holder) =>
            _holders.Add(holder);

        public void Release(object holder) =>
            _holders.Remove(holder);
    }
}
