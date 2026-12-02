using System;

namespace Features.VoiceModule.Streams {
    // One player's decoded voice on this peer. Whoever needs it (the player's speaker, a radio, a mimic) takes a
    // reader of its own and does not affect the others. While the player is silent the stream holds silence.
    public sealed class VoiceStream {
        public VoiceStream(string voiceId, int sampleRate, float bufferSeconds) {
            VoiceId = voiceId;
            SampleRate = sampleRate;
            Buffer = new VoiceRingBuffer((int)(sampleRate * bufferSeconds));
        }

        // The player's id in the voice session; see PlayerVoice for the player it belongs to.
        public string VoiceId { get; }

        public int SampleRate { get; }

        public VoiceRingBuffer Buffer { get; }

        // A reader that plays the voice this many seconds late, at most half of what the stream keeps.
        public VoiceStreamReader CreateReader(float delaySeconds) =>
            new(Buffer, SampleRate, (int)Math.Round(delaySeconds * SampleRate));
    }
}
