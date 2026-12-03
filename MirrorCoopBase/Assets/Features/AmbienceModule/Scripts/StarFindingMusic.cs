using System;

namespace Features.AmbienceModule {
    // The music change of a constellation search, a cross-fade: the mute (a snapshot) fades the other music out while the
    // star finding music starts and fades in. After the search both go back together, and each stops once it is at 0. A
    // change on the way goes on from where the intensities are.
    public sealed class StarFindingMusic : IDisposable {
        private readonly IntensityTrack _mute;
        private readonly IntensityTrack _music;

        // The other music is muted, partly or fully.
        public bool IsMuting => _mute.IsStarted;

        public StarFindingMusic(IntensityTrack mute, IntensityTrack music) {
            _mute = mute;
            _music = music;
        }

        // Moves both intensities by at most this much.
        public void Advance(bool isSearchOn, float maxDelta) =>
            Advance(isSearchOn, isSearchOn, maxDelta);

        // The same, with the mute also held by something else (other music of its own plays, the search's does not).
        public void Advance(bool isSearchOn, bool isMuteOn, float maxDelta) {
            Fade(_mute, isSearchOn || isMuteOn, maxDelta);
            Fade(_music, isSearchOn, maxDelta);
        }

        // Ends both without the cross-fade (leaving the session); the music with its event's own fade.
        public void End() {
            _music.Stop();
            _mute.Stop();
        }

        public void Dispose() {
            _music.Dispose();
            _mute.Dispose();
        }

        private static void Fade(IntensityTrack track, bool isOn, float maxDelta) {
            if (isOn)
                track.Start();

            track.MoveIntensity(isOn ? 1f : 0f, maxDelta);
            if (isOn == false && track.Intensity <= 0f)
                track.Stop();
        }
    }
}
