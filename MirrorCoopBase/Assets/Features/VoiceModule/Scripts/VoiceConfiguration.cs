using Features.UpgradeModule;
using FMODUnity;
using Features.VoiceModule.Distance;
using Features.VoiceModule.Passages;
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
        [Tooltip("The upgrade whose value is how far a friend is heard as if right by the ear, metres: the radio. The better of the two counts.")]
        [SerializeField] private UpgradeDefinition _radioUpgrade;
        [Tooltip("The living players' 3D voices by the distance to the listener: three parameters of the 3D event.")]
        [SerializeField] private VoiceDistanceSettings _distance = new();
        [Tooltip("The light fade over the first metres, by the real distance: the radio does not take it off.")]
        [SerializeField] private VoiceNearFade _nearFade = new();
        [Tooltip("How the voices sound across a television with a level inside.")]
        [SerializeField] private VoicePassagePitch _passagePitch = new();
        [Tooltip("The reverb of those outside the television for the one inside, 0 to 1 of the 3D event's reverb parameter: a voice from the sky.")]
        [SerializeField, Range(0f, 1f)] private float _giantReverb = 0.9f;
        [Tooltip("How long the microphone stays open after the voice has fallen below the player's threshold, seconds. Shorter cuts the ends of words, longer lets the breath after them through.")]
        [SerializeField, Range(0f, 1f)] private float _thresholdHoldSeconds = 0.35f;
        [Tooltip("The FMOD parameter of both voice events that sets a player's volume (the pause menu's sliders): local, 0 to 1. Empty: not set.")]
        [SerializeField] private string _volumeParameter = "VoiceIntensity";
        [Tooltip("A player's volume until it is moved in the pause menu, 0 to 1.")]
        [SerializeField, Range(0f, 1f)] private float _defaultVolume = 0.7f;

        public EventReference SpatialVoice => _spatialVoice;
        public EventReference FlatVoice => _flatVoice;
        public float BufferSeconds => _bufferSeconds;
        public float SpeakerDelaySeconds => _speakerDelaySeconds;
        public UpgradeDefinition RadioUpgrade => _radioUpgrade;

        public VoiceDistanceSettings Distance => _distance;
        public VoiceNearFade NearFade => _nearFade;
        public VoicePassagePitch PassagePitch => _passagePitch;
        public float GiantReverb => _giantReverb;
        public float ThresholdHoldSeconds => _thresholdHoldSeconds;
        public string VolumeParameter => _volumeParameter;
        public float DefaultVolume => _defaultVolume;
    }
}
