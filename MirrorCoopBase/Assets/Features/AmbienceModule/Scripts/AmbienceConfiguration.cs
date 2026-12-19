using FMODUnity;
using UnityEngine;
using UnityEngine.Serialization;

namespace Features.AmbienceModule {
    // The session's music, from the lobby until leaving to the menu. Every event has its own (not global) FMOD parameter "Intensity": 0 is silent, 1 is fully heard. The search snapshot has it too: 0 leaves the
    // mix as it is, 1 is the whole snapshot.
    [CreateAssetMenu(fileName = "AmbienceConfiguration", menuName = "Audio/Ambience Configuration")]
    public sealed class AmbienceConfiguration : ScriptableObject {
        [Tooltip("The background hum heard all the session under the music, at its own volume. Empty: silence.")]
        [SerializeField] private EventReference _ambience;
        [Tooltip("Heard while the player is safe. Empty: silence.")]
        [SerializeField] private EventReference _idleMusic;
        [Tooltip("Heard more the more danger is near the player. Empty: silence.")]
        [FormerlySerializedAs("_sessionMusic")]
        [SerializeField] private EventReference _tensionMusic;
        [Tooltip("The only music heard during a constellation search; starts over with each one while the other music fades out. Empty: silence.")]
        [SerializeField] private EventReference _starFindingMusic;
        [Tooltip("The FMOD snapshot that mutes the other music (its group, not the star finding music's) during a search. Empty: nothing is muted.")]
        [SerializeField] private EventReference _searchMuteSnapshot;
        [Tooltip("How long the idle and the tension music's intensity takes to go all the way from 0 to 1 or back, seconds.")]
        [SerializeField, Min(0f)] private float _intensityFadeSeconds = 3f;
        [Tooltip("How long the cross-fade into a search takes, seconds: the other music fades out while the star finding music fades in.")]
        [SerializeField, Min(0f)] private float _searchFadeSeconds = 2f;
        [Tooltip("How long the cross-fade back after a search takes, seconds. The volume falls evenly in dB, so most of it is heard in the first part.")]
        [SerializeField, Min(0f)] private float _searchEndFadeSeconds = 8f;

        public EventReference Ambience => _ambience;
        public EventReference IdleMusic => _idleMusic;
        public EventReference TensionMusic => _tensionMusic;
        public EventReference StarFindingMusic => _starFindingMusic;
        public EventReference SearchMuteSnapshot => _searchMuteSnapshot;
        public float IntensityFadeSeconds => _intensityFadeSeconds;
        public float SearchFadeSeconds => _searchFadeSeconds;
        public float SearchEndFadeSeconds => _searchEndFadeSeconds;
    }
}
