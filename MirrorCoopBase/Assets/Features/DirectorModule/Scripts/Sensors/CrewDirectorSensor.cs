using System;
using System.Collections.Generic;
using Features.DirectorModule.Contracts;
using Features.PlayerLifeModule.Scripts;
using Features.ShipModule.Scripts.Overboard;
using Zenject;

namespace Features.DirectorModule.Scripts.Sensors {
    // Server: how many players live and how many of the living drift overboard, for the director.
    public sealed class CrewDirectorSensor : IDirectorSensor, IInitializable, IDisposable {
        private readonly IPlayerBodyRegistry _playerBodyRegistry;
        private readonly IShipOverboardQuery _shipOverboardQuery;
        private readonly IDirectorSensorRegistry _directorSensorRegistry;
        private IDisposable _registration;

        public CrewDirectorSensor(IPlayerBodyRegistry playerBodyRegistry, IShipOverboardQuery shipOverboardQuery,
                                  IDirectorSensorRegistry directorSensorRegistry) {
            _playerBodyRegistry = playerBodyRegistry;
            _shipOverboardQuery = shipOverboardQuery;
            _directorSensorRegistry = directorSensorRegistry;
        }

        public void Initialize() =>
            _registration = _directorSensorRegistry.Register(this);

        public void Dispose() =>
            _registration?.Dispose();

        public void Sample(IDirectorSignalWriter writer) {
            IReadOnlyList<PlayerLifeBody> bodies = _playerBodyRegistry.ServerBodies;
            int living = 0;
            int overboard = 0;
            for (int i = 0; i < bodies.Count; i++) {
                PlayerLifeBody body = bodies[i];
                if (body == null || body.Damageable.IsDead)
                    continue;

                living++;
                if (_shipOverboardQuery.IsOverboard(body.netIdentity))
                    overboard++;
            }

            writer.Add(DirectorSignalIds.LIVING_PLAYERS, living);
            writer.Add(DirectorSignalIds.OVERBOARD_PLAYERS, overboard);
        }
    }
}
