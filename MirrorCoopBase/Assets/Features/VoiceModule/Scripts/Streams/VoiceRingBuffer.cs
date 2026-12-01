using System;
using System.Threading;

namespace Features.VoiceModule.Streams {
    // The last seconds of a voice: one thread writes, any number of readers copy out, each from its own position.
    // Positions count every sample ever written. No locks: the audio threads never wait for each other.
    public sealed class VoiceRingBuffer {
        private readonly float[] _samples;

        private long _writtenCount;

        public VoiceRingBuffer(int capacity) {
            if (capacity <= 0)
                throw new ArgumentOutOfRangeException(nameof(capacity), capacity, "The capacity must be positive.");

            _samples = new float[capacity];
        }

        public int Capacity =>
            _samples.Length;

        // The position the next sample is written at.
        public long WrittenCount =>
            Volatile.Read(ref _writtenCount);

        // At most Capacity samples at once.
        public void Write(float[] source, int offset, int count) {
            long position = _writtenCount;
            int start = (int)(position % Capacity);
            int untilEnd = Math.Min(count, Capacity - start);
            Array.Copy(source, offset, _samples, start, untilEnd);
            Array.Copy(source, offset + untilEnd, _samples, 0, count - untilEnd);
            Volatile.Write(ref _writtenCount, position + count);
        }

        // At most Capacity samples at once.
        public void WriteSilence(int count) {
            long position = _writtenCount;
            int start = (int)(position % Capacity);
            int untilEnd = Math.Min(count, Capacity - start);
            Array.Clear(_samples, start, untilEnd);
            Array.Clear(_samples, 0, count - untilEnd);
            Volatile.Write(ref _writtenCount, position + count);
        }

        // The samples must be written and not overwritten yet; the caller stays clear of the oldest ones, which the
        // writer may be overwriting right now.
        public void CopyTo(long position, float[] destination, int count) {
            int start = (int)(position % Capacity);
            int untilEnd = Math.Min(count, Capacity - start);
            Array.Copy(_samples, start, destination, 0, untilEnd);
            Array.Copy(_samples, 0, destination, untilEnd, count - untilEnd);
        }
    }
}
