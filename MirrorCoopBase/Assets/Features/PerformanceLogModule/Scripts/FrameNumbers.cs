using System;
using System.Globalization;

namespace Features.PerformanceLogModule {
    // One value for each FrameNumber.
    public sealed class FrameNumbers {
        private static readonly int COUNT = Enum.GetValues(typeof(FrameNumber)).Length;

        private readonly float[] _values = new float[COUNT];

        public float this[FrameNumber number] {
            get => _values[(int)number];
            set => _values[(int)number] = value;
        }

        public void Clear() =>
            Array.Clear(_values, 0, COUNT);

        public void Add(FrameNumbers other) {
            for (int i = 0; i < COUNT; i++)
                _values[i] += other._values[i];
        }

        public void KeepMost(FrameNumbers other) {
            for (int i = 0; i < COUNT; i++)
                _values[i] = Math.Max(_values[i], other._values[i]);
        }

        // Moves this share of the way to the other's values.
        public void Follow(FrameNumbers other, float share) {
            for (int i = 0; i < COUNT; i++)
                _values[i] += (other._values[i] - _values[i]) * share;
        }

        public string Text(FrameNumber number, string format, float divisor = 1f) =>
            (_values[(int)number] / divisor).ToString(format, CultureInfo.InvariantCulture);
    }
}
