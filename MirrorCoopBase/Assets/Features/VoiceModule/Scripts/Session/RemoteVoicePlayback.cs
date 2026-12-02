using System;
using Dissonance.Audio.Playback;
using Features.AudioModule;
using Features.VoiceModule.Streams;
using UnityEngine;

namespace Features.VoiceModule.Session {
    // Dissonance's playback prefab: instead of playing a remote player's voice it writes it into their VoiceStream, at
    // the pace of FMOD's mixer. Dissonance keeps one active object per remote player and reuses it for another later.
    public sealed class RemoteVoicePlayback : BaseVoicePlayback {
        private VoiceSession _session;
        private VoiceStream _stream;
        private MixerPump _pump;
        private int _sampleRate;

        // Set on the main thread when empty, emptied on the mixer thread when the speech is over.
        private volatile ActiveSpeech _speech;
        private volatile float _amplitude;
        private float[] _samples = Array.Empty<float>();

        public override float Amplitude =>
            _amplitude;

        protected override void OnEnable() {
            base.OnEnable();
            _session = GetComponentInParent<VoiceSession>();
            _sampleRate = _session.AudioService.MixerSampleRate;
            _stream = _session.CreateStream(PlayerName, _sampleRate);
            _session.Streams.Add(_stream);
            _pump = _session.AudioService.CreateMixerPump(OnMix);
        }

        protected override void OnDisable() {
            _pump.Dispose();
            _session.Streams.Remove(_stream);
            _speech = null;
            _amplitude = 0f;
            base.OnDisable();
        }

        protected override void Update() {
            base.Update();
            if (_speech != null)
                return;

            SpeechSession? next = TryDequeueSession(_sampleRate);
            if (next.HasValue)
                _speech = new ActiveSpeech(next.Value);
        }

        protected override SpeechSession? TryGetActiveSession() =>
            _speech?.Session;

        // Mixer thread.
        private void OnMix(int count) {
            ActiveSpeech speech = _speech;
            if (speech == null) {
                _amplitude = 0f;
                _stream.Buffer.WriteSilence(count);
                return;
            }

            if (_samples.Length < count)
                _samples = new float[count];

            bool isComplete = speech.Session.Read(new ArraySegment<float>(_samples, 0, count));
            _stream.Buffer.Write(_samples, 0, count);
            _amplitude = MeasureAmplitude(count);
            if (isComplete)
                _speech = null;
        }

        private float MeasureAmplitude(int count) {
            float sum = 0f;
            for (int i = 0; i < count; i++)
                sum += Mathf.Abs(_samples[i]);

            return count > 0 ? sum / count : 0f;
        }

        // A class, so that the threads hand the session over in one step.
        private sealed class ActiveSpeech {
            public readonly SpeechSession Session;

            public ActiveSpeech(SpeechSession session) {
                Session = session;
            }
        }
    }
}
