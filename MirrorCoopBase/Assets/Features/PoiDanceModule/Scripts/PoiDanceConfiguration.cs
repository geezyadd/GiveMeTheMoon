using System.Collections.Generic;
using Features.ExplosionModule.Configuration;
using Features.PoiDanceModule.Core;
using FMODUnity;
using UnityEngine;

namespace Features.PoiDanceModule {
    [CreateAssetMenu(fileName = nameof(PoiDanceConfiguration) + "_Default", menuName = "Configurations/PoiDanceModule/" + nameof(PoiDanceConfiguration))]
    public sealed class PoiDanceConfiguration : ScriptableObject {
        [Tooltip("The dances of the game by the emote's Trigger Name in the EmoteCatalog (not by its place there): at least four, all looping, no repeats.")]
        [SerializeField] private List<string> _danceTriggers = new() { "EmoteDance1", "EmoteHipHop", "EmoteTwerk", "EmoteBreakdance", "EmoteFreezes", "EmoteFlair" };
        [Tooltip("Each round's time, s; their count is the number of rounds (the dome's bulbs).")]
        [SerializeField] private List<float> _roundSeconds = new() { 12f, 9f, 7f };
        [Tooltip("The pause after a passed round before the next one, s.")]
        [SerializeField, Min(0f)] private float _passPauseSeconds = 2f;
        [Tooltip("After a failure the round starts again by itself this much later, s, if everyone is back up on the floor.")]
        [SerializeField, Min(0f)] private float _failPauseSeconds = 4f;
        [Tooltip("How long the crew may dance to the chorus after the last round, s.")]
        [SerializeField, Min(0f)] private float _chorusSeconds = 5f;
        [Tooltip("How late after a round's end a client's dance may still arrive, s.")]
        [SerializeField, Min(0f)] private float _judgeGraceSeconds = 0.3f;
        [Tooltip("The server starts a round this far ahead, s, so every peer starts the dummy and the music together.")]
        [SerializeField, Min(0f)] private float _startLeadSeconds = 0.5f;
        [Tooltip("The blast that throws a dancer off the floor after a failure.")]
        [SerializeField] private ExplosionPreset _failExplosion;
        [Tooltip("Where the blast goes off from the dancer's body, m (a little below and in front, so it throws them up and away).")]
        [SerializeField] private Vector3 _failExplosionOffset = new(0f, -0.5f, 0f);
        [Tooltip("The dance music (2D). Empty: no music.")]
        [SerializeField] private EventReference _music;
        [Tooltip("Players farther than this from the dance floor do not hear its music, m.")]
        [SerializeField, Min(0f)] private float _musicRadius = 40f;
        [Tooltip("The dummy is pulled back to its spot on the podium by this much acceleration per metre it is off, 1/s^2 (a dance pushes its body around through the feet and hands).")]
        [SerializeField, Min(0f)] private float _dummySpotSpring = 20f;
        [Tooltip("The dummy's sideways speed is damped by this much acceleration per m/s, 1/s, so the pull back does not swing it.")]
        [SerializeField, Min(0f)] private float _dummySpotDamping = 8f;

        public IReadOnlyList<string> DanceTriggers =>
            _danceTriggers;

        public PoiDanceSettings Settings =>
            new(_roundSeconds, _passPauseSeconds, _failPauseSeconds, _chorusSeconds, _judgeGraceSeconds, _startLeadSeconds);

        public int RoundCount =>
            _roundSeconds.Count;

        public ExplosionPreset FailExplosion =>
            _failExplosion;

        public Vector3 FailExplosionOffset =>
            _failExplosionOffset;

        public EventReference Music =>
            _music;

        public float MusicRadius =>
            _musicRadius;

        public float DummySpotSpring =>
            _dummySpotSpring;

        public float DummySpotDamping =>
            _dummySpotDamping;
    }
}
