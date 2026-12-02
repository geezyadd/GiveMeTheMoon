using System;
using Dissonance;
using Dissonance.Audio.Capture;
using Features.VoiceModule.Streams;
using NAudio.Wave;
using UnityEngine;

namespace Features.VoiceModule.Session {
    // Writes the local player's own voice into their VoiceStream: Dissonance plays only the others. Only what the
    // others may hear gets in; the rest of the time, muted included, the stream holds silence.
    public sealed class LocalVoiceRecorder : MonoBehaviour, IMicrophoneSubscriber {
        [SerializeField] private DissonanceComms _comms;
        [SerializeField] private VoiceBroadcastTrigger _broadcastTrigger;
        [SerializeField] private VoiceSession _session;

        private VoiceStream _addedStream;

        // Made on Dissonance's thread once the sample rate is known, added to the model on the main thread.
        private volatile VoiceStream _stream;
        private volatile bool _isHeardByOthers;

        private void OnEnable() =>
            _comms.SubscribeToRecordedAudio(this);

        private void OnDisable() {
            _comms.UnsubscribeFromRecordedAudio(this);
            if (_addedStream != null)
                _session.Streams.Remove(_addedStream);

            _addedStream = null;
            _stream = null;
        }

        private void Update() {
            _isHeardByOthers = _broadcastTrigger.IsTransmitting && _comms.IsMuted == false;
            VoiceStream stream = _stream;
            if (stream == _addedStream)
                return;

            _addedStream = stream;
            _session.Streams.Add(stream);
        }

        void IMicrophoneSubscriber.ReceiveMicrophoneData(ArraySegment<float> buffer, WaveFormat format) {
            VoiceStream stream = _stream;
            if (stream == null || stream.SampleRate != format.SampleRate) {
                stream = _session.CreateStream(_session.Streams.LocalVoiceId, format.SampleRate);
                _stream = stream;
            }

            if (_isHeardByOthers)
                stream.Buffer.Write(buffer.Array, buffer.Offset, buffer.Count);
            else
                stream.Buffer.WriteSilence(buffer.Count);
        }

        void IMicrophoneSubscriber.Reset() {
        }
    }
}
