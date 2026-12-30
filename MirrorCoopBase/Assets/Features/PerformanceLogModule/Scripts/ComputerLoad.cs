using System;
using System.Diagnostics;
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
using System.Runtime.InteropServices;
#endif

namespace Features.PerformanceLogModule {
    // How the computer itself is doing, apart from the game: the time of one small sum that never changes (longer: the
    // processor runs slower, a hot laptop for one), and how busy the processor is with the game and with everything else
    // (Windows only).
    public sealed class ComputerLoad {
        private const int STEPS = 20000;
        private const int TRIES = 3;

        private uint _sum = 1u;
        private long _idle;
        private long _total;
        private long _own;
        private bool _isKnown;

        // The best of a few tries: an interruption does not count.
        public float SumMilliseconds { get; private set; }
        // Percent of the whole processor since the last Measure; below zero: unknown.
        public float GamePercent { get; private set; } = -1f;
        public float OthersPercent { get; private set; } = -1f;

        public void Measure() {
            long best = long.MaxValue;
            for (int i = 0; i < TRIES; i++) {
                long start = Stopwatch.GetTimestamp();
                for (int step = 0; step < STEPS; step++)
                    _sum = _sum * 1664525u + 1013904223u;
                best = Math.Min(best, Stopwatch.GetTimestamp() - start);
            }

            SumMilliseconds = (float)(best * 1000d / Stopwatch.Frequency);
            MeasureLoad();
        }

#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
        private void MeasureLoad() {
            if (GetSystemTimes(out long idle, out long kernel, out long user) == false
                || GetProcessTimes(GetCurrentProcess(), out _, out _, out long ownKernel, out long ownUser) == false)
                return;

            // Windows counts idle time inside the kernel time.
            long total = kernel + user;
            long own = ownKernel + ownUser;
            long passed = total - _total;
            if (_isKnown && passed > 0) {
                GamePercent = 100f * (own - _own) / passed;
                OthersPercent = Math.Max(0f, 100f * (passed - (idle - _idle)) / passed - GamePercent);
            }

            (_idle, _total, _own, _isKnown) = (idle, total, own, true);
        }

        [DllImport("kernel32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetSystemTimes(out long idle, out long kernel, out long user);

        [DllImport("kernel32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetProcessTimes(IntPtr process, out long created, out long exited, out long kernel,
            out long user);

        [DllImport("kernel32.dll")]
        private static extern IntPtr GetCurrentProcess();
#else
        private void MeasureLoad() { }
#endif
    }
}
