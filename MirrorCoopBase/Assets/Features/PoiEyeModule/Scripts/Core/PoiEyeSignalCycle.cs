using System;

namespace Features.PoiEyeModule.Core {
    // The eye's signals over the server time: asleep until a live player is on the path, then green (random length),
    // yellow, red (random length) and green again. With nobody on the path for the sleep time it falls asleep; a
    // player on the path keeps it awake. Once the point is passed it is finished for good.
    public sealed class PoiEyeSignalCycle {
        private readonly PoiEyeSignalTimes _times;
        private readonly Random _random;

        private double _lastSeenAt;

        public PoiEyeSignal Signal { get; private set; } = PoiEyeSignal.Asleep;
        public double StartedAt { get; private set; }
        public double EndsAt { get; private set; }

        public PoiEyeSignalCycle(PoiEyeSignalTimes times, Random random) {
            _times = times;
            _random = random;
        }

        // True when the signal changed on this step.
        public bool Tick(double now, bool isAnyoneOnPath) {
            if (Signal == PoiEyeSignal.Finished)
                return false;

            if (isAnyoneOnPath)
                _lastSeenAt = now;

            if (Signal == PoiEyeSignal.Asleep)
                return isAnyoneOnPath && Begin(PoiEyeSignal.Green, now);

            if (now - _lastSeenAt >= _times.SleepAfterSeconds)
                return Begin(PoiEyeSignal.Asleep, now);

            return now >= EndsAt && Begin(Next(Signal), EndsAt);
        }

        public void Finish() =>
            Begin(PoiEyeSignal.Finished, StartedAt);

        private bool Begin(PoiEyeSignal signal, double at) {
            Signal = signal;
            StartedAt = at;
            EndsAt = at + LengthOf(signal);
            return true;
        }

        private double LengthOf(PoiEyeSignal signal) {
            switch (signal) {
                case PoiEyeSignal.Green:
                    return Between(_times.GreenMinSeconds, _times.GreenMaxSeconds);
                case PoiEyeSignal.Yellow:
                    return _times.YellowSeconds;
                case PoiEyeSignal.Red:
                    return Between(_times.RedMinSeconds, _times.RedMaxSeconds);
                case PoiEyeSignal.Asleep:
                case PoiEyeSignal.Finished:
                    return double.PositiveInfinity;
                default:
                    throw new ArgumentOutOfRangeException(nameof(signal), signal, "The eye has no such signal.");
            }
        }

        private double Between(float min, float max) =>
            min + (max - min) * _random.NextDouble();

        private static PoiEyeSignal Next(PoiEyeSignal signal) {
            switch (signal) {
                case PoiEyeSignal.Green:
                    return PoiEyeSignal.Yellow;
                case PoiEyeSignal.Yellow:
                    return PoiEyeSignal.Red;
                case PoiEyeSignal.Red:
                    return PoiEyeSignal.Green;
                default:
                    throw new ArgumentOutOfRangeException(nameof(signal), signal, "Only green, yellow and red follow each other.");
            }
        }
    }
}
