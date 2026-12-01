using Features.PlayerLifeModule.Scripts;

namespace Features.VoiceModule.Speakers {
    // Who hears whom: everyone hears the living, in 3D; only the dead hear the dead, in 2D.
    public static class VoiceLifeRule {
        public const string LIVING_ROOM = "Living";
        public const string DEAD_ROOM = "Dead";

        public static string GetSpeakingRoom(PlayerLifeState speaker) =>
            speaker == PlayerLifeState.Dead ? DEAD_ROOM : LIVING_ROOM;

        public static bool HearsTheDead(PlayerLifeState listener) =>
            listener == PlayerLifeState.Dead;

        public static VoiceSpeakerKind GetSpeakerKind(PlayerLifeState listener, PlayerLifeState speaker) {
            if (speaker == PlayerLifeState.Alive)
                return VoiceSpeakerKind.Spatial;

            return HearsTheDead(listener) ? VoiceSpeakerKind.Flat : VoiceSpeakerKind.None;
        }
    }
}
