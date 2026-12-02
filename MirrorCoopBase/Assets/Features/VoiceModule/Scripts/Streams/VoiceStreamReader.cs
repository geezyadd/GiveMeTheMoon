using System;
using Features.AudioModule;

namespace Features.VoiceModule.Streams {
    // Plays a voice stream a steady delay behind what is being written, independently of the stream's other readers.
    // It plays silence when it runs out and goes on once the delay has built up again; when it falls too far behind it
    // skips ahead to the delay. One thread at a time may read it.
    public sealed class VoiceStreamReader : IPcmSource {
        private const int MAX_LAG_IN_DELAYS = 3;
        private const long NOT_STARTED = -1;

        private readonly VoiceRingBuffer _buffer;
        private readonly int _delay;
        private readonly int _maxLag;

        private long _position = NOT_STARTED;
        private bool _isRefilling = true;

        // The delay in samples; at most half of the buffer, so it never reads what is being overwritten.
        public VoiceStreamReader(VoiceRingBuffer buffer, int sampleRate, int delay) {
            int maxDelay = buffer.Capacity / 2;
            if (delay <= 0 || delay > maxDelay)
                throw new ArgumentOutOfRangeException(nameof(delay), delay, $"The delay must be from 1 to {maxDelay} samples.");

            _buffer = buffer;
            _delay = delay;
            _maxLag = (int)Math.Min((long)delay * MAX_LAG_IN_DELAYS, maxDelay);
            SampleRate = sampleRate;
        }

        public int SampleRate { get; }

        public void Read(float[] buffer, int count) {
            long written = _buffer.WrittenCount;
            if (_position == NOT_STARTED)
                _position = Math.Max(0, written - _delay);

            long available = written - _position;
            if (available > Math.Max(_maxLag, count)) {
                _position = written - Math.Max(_delay, count);
                available = written - _position;
            }

            if (_isRefilling && available >= Math.Max(_delay, count))
                _isRefilling = false;

            if (_isRefilling || available < count) {
                _isRefilling = true;
                Array.Clear(buffer, 0, count);
                return;
            }

            _buffer.CopyTo(_position, buffer, count);
            _position += count;
        }
    }
}
