using System.Collections.Generic;

namespace Features.DiveModule {
    // Server: the players on their way from the start of the run to the shop, by net id. They breathe from a bigger
    // supply (OxygenModule).
    public sealed class DiveFirstFlightModel {
        private readonly HashSet<uint> _players = new();

        // The run began with the flight and nobody has got to the shop yet: who joins now starts the flight too.
        public bool IsCrewOnWay { get; private set; }

        public bool IsOn(uint player) =>
            _players.Contains(player);

        public void BeginCrew() =>
            IsCrewOnWay = true;

        public void Begin(uint player) =>
            _players.Add(player);

        public void End(uint player) {
            _players.Remove(player);
            IsCrewOnWay = false;
        }

        public void Clear() {
            _players.Clear();
            IsCrewOnWay = false;
        }
    }
}
