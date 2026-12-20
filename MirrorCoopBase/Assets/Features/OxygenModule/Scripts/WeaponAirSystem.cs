using System.Collections.Generic;
using Features.PlayerLifeModule.Scripts;
using Features.RunLogModule.Contracts;
using Features.ShipModule.Scripts.Overboard;
using Features.WeaponModule.Scripts.Core;
using Features.WeaponModule.Scripts.Network;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.OxygenModule.Scripts {
    // Server: a weapon that runs on air (the crusher drill) burns its holder's tank while its trigger is held off the
    // platforms.
    public sealed class WeaponAirSystem : ITickable {
        private readonly IPlayerBodyRegistry _bodies;
        private readonly IShipOverboardQuery _overboard;
        private readonly OxygenConfiguration _configuration;
        private readonly IRunLog _runLog;

        public WeaponAirSystem(IPlayerBodyRegistry bodies, IShipOverboardQuery overboard,
            OxygenConfiguration configuration, IRunLog runLog) {
            _bodies = bodies;
            _overboard = overboard;
            _configuration = configuration;
            _runLog = runLog;
        }

        public void Tick() {
            if (NetworkServer.active == false || _configuration.SpendsAir == false)
                return;

            IReadOnlyList<PlayerLifeBody> bodies = _bodies.ServerBodies;
            for (int i = 0; i < bodies.Count; i++) {
                if (bodies[i] != null)
                    Burn(bodies[i]);
            }
        }

        private void Burn(PlayerLifeBody body) {
            if (body.TryGetComponent(out WeaponHolderSync holder) == false || holder.IsTriggerHeld == false)
                return;

            IWeapon weapon = holder.Weapon;
            if (weapon == null || weapon.Definition.AirPerSecond <= 0f || _overboard.IsOverboard(body.netIdentity) == false
                || body.TryGetComponent(out PlayerOxygen oxygen) == false || oxygen.Tank == null)
                return;

            float air = weapon.Definition.AirPerSecond * Time.deltaTime;
            oxygen.ServerSpend(air);
            _runLog.Count("tool_air_s", body.Key, air);
        }
    }
}
