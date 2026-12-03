using FMODUnity;
using Features.VoiceModule.Distance;
using UnityEngine;

namespace Features.VoiceModule {
    // The voice chat's FMOD events and buffers. Each event has a programmer instrument, which plays the voice.
    [CreateAssetMenu(fileName = "VoiceConfiguration", menuName = "Audio/Voice Configuration")]
    public sealed class VoiceConfiguration : ScriptableObject {
        [Tooltip("Living players' voices: the event with a spatializer. Empty: they are not heard.")]
        [SerializeField] private EventReference _spatialVoice;
        [Tooltip("Dead players' voices, heard only by the dead: the event without a spatializer. Empty: they are not heard.")]
        [SerializeField] private EventReference _flatVoice;
        [Tooltip("How much of each player's voice is kept, seconds. A radio or a mimic can play it up to half of this late. One second takes about 190 KB per player.")]
        [SerializeField, Min(1f)] private float _bufferSeconds = 10f;
        [Tooltip("How far behind the received voice the speakers play, seconds. Smaller is less delay; too small cuts the voice up.")]
        [SerializeField, Range(0.03f, 0.5f)] private float _speakerDelaySeconds = 0.06f;
        [Tooltip("The living players' 3D voices by the distance to the listener: three parameters of the 3D event.")]
        [SerializeField] private VoiceDistanceSettings _distance = new();

        public EventReference SpatialVoice => _spatialVoice;
        public EventReference FlatVoice => _flatVoice;
        public float BufferSeconds => _bufferSeconds;
        public float SpeakerDelaySeconds => _speakerDelaySeconds;
        public VoiceDistanceSettings Distance => _distance;
    }
}
