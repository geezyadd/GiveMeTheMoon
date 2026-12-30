using System;
using System.Collections.Generic;
using Features.NetworkModelModule.Scripts;
using Features.PlayerLifeModule.Scripts;
using Features.RunLogModule.Contracts;
using Features.ShipModule.Scripts.Overboard;
using Features.WeaponModule.Contracts;
using Zenject;

namespace Features.OxygenModule.Scripts {
    // Server: a hit that crushes a rock by its share (the drill's crusher) burns the shooter's air off the platforms.
    // A hit whose plain damage is enough burns none.
    public sealed class WeaponCrushAirSystem : IInitializable, IDisposable {
        private readonly WeaponCrushModel _crush;
        private readonly IPlayerBodyRegistry _bodies;
        private readonly IShipOverboardQuery _overboard;
        private readonly OxygenConfiguration _configuration;
        private readonly IRunLog _runLog;

        public WeaponCrushAirSystem(WeaponCrushModel crush, IPlayerBodyRegistry bodies, IShipOverboardQuery overboard,
            OxygenConfiguration configuration, IRunLog runLog) {
            _crush = crush;
            _bodies = bodies;
            _overboard = overboard;
            _configuration = configuration;
            _runLog = runLog;
        }

        public void Initialize() =>
            _crush.Crushed += Burn;

        public void Dispose() =>
            _crush.Crushed -= Burn;

        private void Burn(PlayerKey shooter, float airSeconds) {
            if (airSeconds <= 0f || _configuration.SpendsAir == false)
                return;

            IReadOnlyList<PlayerLifeBody> bodies = _bodies.ServerBodies;
            for (int i = 0; i < bodies.Count; i++) {
                PlayerLifeBody body = bodies[i];
                if (body == null || body.Key.Equals(shooter) == false)
                    continue;

                if (_overboard.IsOverboard(body.netIdentity) == false || body.TryGetComponent(out PlayerOxygen oxygen) == false
                    || oxygen.Tank == null)
                    return;

                oxygen.ServerSpend(airSeconds);
                _runLog.Count("tool_air_s", shooter, airSeconds);
                return;
            }
        }
    }
}
