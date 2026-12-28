using Features.AudioModule;
using FMODUnity;
using UnityEngine;

namespace Features.PlaneModule {
    // The engine's loop of a player's plane, on every peer: it sounds from the plane all the way from its call until it blows
    // up, and its pitch climbs in a boost and comes back after it.
    public sealed class PlaneEngineSound : MonoBehaviour {
        [SerializeField] private PlaneFlightLook _look;
        [SerializeField] private EventReference _engine;
        [Tooltip("How loud it is; 1 as the event is mixed.")]
        [SerializeField, Range(0f, 1f)] private float _volume = 0.5f;
        [Tooltip("How high it sounds at the usual speed, semitones from the event as made.")]
        [SerializeField, Range(-24f, 24f)] private float _cruiseSemitones = -5f;
        [Tooltip("How high it sounds in the full boost, semitones from the event as made.")]
        [SerializeField, Range(-24f, 24f)] private float _boostSemitones;
        [Tooltip("It climbs all the way up, and comes all the way back, over at least this time, seconds.")]
        [SerializeField, Min(0.01f)] private float _pitchSeconds = 1f;

        private SoundInstance _sound;
        private float _semitones;

        public float Pitch => PitchOf(_semitones);

        // The plane is made without injection, so whoever makes it hands the service over.
        public void Begin(IAudioService audio) {
            End();
            _semitones = _cruiseSemitones;
            _sound = audio.CreateInstance(_engine);
            _sound.SetVolume(_volume);
            _sound.SetPitch(Pitch);
            _sound.SetPosition(transform.position);
            _sound.Start();
        }

        public void End() {
            _sound?.Dispose();
            _sound = null;
        }

        private void LateUpdate() {
            if (_sound == null)
                return;

            _semitones = StepSemitones(_semitones, _look.BoostShare, _cruiseSemitones, _boostSemitones, _pitchSeconds, Time.deltaTime);
            _sound.SetPitch(Pitch);
            _sound.SetPosition(transform.position);
        }

        private void OnDestroy() =>
            End();

        public static float StepSemitones(float current, float boostShare, float cruiseSemitones, float boostSemitones, float seconds,
            float deltaTime) =>
            Mathf.MoveTowards(current, Mathf.Lerp(cruiseSemitones, boostSemitones, boostShare),
                Mathf.Abs(boostSemitones - cruiseSemitones) / seconds * deltaTime);

        // An octave, 12 semitones, is twice as high.
        public static float PitchOf(float semitones) =>
            Mathf.Pow(2f, semitones / 12f);
    }
}
