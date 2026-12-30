using System.Collections.Generic;

namespace Features.PlayerAnimationModule {
    // Which somersault a landing shows, a random one each time, never the one shown last. The flight's seed picks it, so
    // every peer shows the same with nothing sent for it; more somersaults after the same flight pick on from it.
    public sealed class LandingFlipPick {
        // So the somersault has nothing to do with the pose the same flight shows.
        private const int Salt = 0x2F0B4C47;
        private const int RepeatStep = 7919;

        private int _seed;
        private int _repeats;
        private int _last = FlightPosePick.NONE;

        // One of these only.
        public int Next(int flightSeed, IReadOnlyList<int> choices) {
            _last = choices[FlightPosePick.Next(SeedOf(flightSeed), choices.Count, IndexOf(choices, _last))];
            return _last;
        }

        public int Next(int flightSeed, int count) {
            _last = FlightPosePick.Next(SeedOf(flightSeed), count, _last);
            return _last;
        }

        private int SeedOf(int flightSeed) {
            _repeats = flightSeed == _seed ? _repeats + 1 : 0;
            _seed = flightSeed;
            return unchecked((flightSeed ^ Salt) + _repeats * RepeatStep);
        }

        private static int IndexOf(IReadOnlyList<int> choices, int choice) {
            for (int i = 0; i < choices.Count; i++) {
                if (choices[i] == choice)
                    return i;
            }

            return FlightPosePick.NONE;
        }
    }
}
