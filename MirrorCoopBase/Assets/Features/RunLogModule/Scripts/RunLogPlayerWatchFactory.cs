using Features.OxygenModule.Scripts;
using Features.PlayerLifeModule.Scripts;
using Features.ShipModule.Scripts.Overboard;

namespace Features.RunLogModule {
    // Makes the watch of one player's body on the server, with its checks.
    public sealed class RunLogPlayerWatchFactory {
        private readonly RunLog _log;
        private readonly RunLogCounters _counters;
        private readonly OverboardAreas _areas;
        private readonly IShipOverboardQuery _overboard;
        private readonly AirZones _airZones;

        public RunLogPlayerWatchFactory(RunLog log, RunLogCounters counters, OverboardAreas areas,
            IShipOverboardQuery overboard, AirZones airZones) {
            _log = log;
            _counters = counters;
            _areas = areas;
            _overboard = overboard;
            _airZones = airZones;
        }

        public RunLogPlayerWatch Create(PlayerLifeBody body) =>
            new(_log, _counters, body, _areas,
                new RunLogBodyChecks(_log, body, _areas, _overboard),
                new RunLogAirCheck(_log, body, _airZones, _areas),
                new RunLogBodyEvents(_log, body, _areas));
    }
}
