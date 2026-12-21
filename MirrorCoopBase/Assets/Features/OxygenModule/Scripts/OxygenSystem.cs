using System;
using System.Collections.Generic;
using Features.PlayerLifeModule.Scripts;
using Features.ShipModule.Scripts.Overboard;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.OxygenModule.Scripts {
    // Server: every living player's air runs down while there is none around them and fills up where there is: inside a
    // bubble of air, or on a platform that has no bubble (AirZones);
    // a player with an empty tank takes suffocation damage every tick until they die or get back; with a crewmate to help
    // they faint first (FaintService). Air is spent only
    // where the dead come back by themselves (the dive), not in the lobby.
    public sealed class OxygenSystem : IInitializable, IDisposable, ITickable {
        private sealed class Breather {
            public PlayerOxygen Oxygen;
            public float SuffocationTimer;
            public float FaintedSeconds;
        }

        private readonly IPlayerBodyRegistry _playerBodyRegistry;
        private readonly IShipOverboardQuery _shipOverboardQuery;
        private readonly OxygenConfiguration _configuration;
        private readonly PlayerRespawnModel _respawnModel;
        private readonly AirZones _airZones;
        private readonly FaintService _faint;
        private readonly Dictionary<PlayerLifeBody, Breather> _breathers = new Dictionary<PlayerLifeBody, Breather>();

        public OxygenSystem(IPlayerBodyRegistry playerBodyRegistry, IShipOverboardQuery shipOverboardQuery,
            OxygenConfiguration configuration, PlayerRespawnModel respawnModel, AirZones airZones, FaintService faint) {
            _faint = faint;
            _airZones = airZones;
            _respawnModel = respawnModel;
            _playerBodyRegistry = playerBodyRegistry;
            _shipOverboardQuery = shipOverboardQuery;
            _configuration = configuration;
        }

        public void Initialize() =>
            _playerBodyRegistry.OnServerBodyRemoved += OnServerBodyRemoved;

        public void Dispose() =>
            _playerBodyRegistry.OnServerBodyRemoved -= OnServerBodyRemoved;

        public void Tick() {
            if (NetworkServer.active == false)
                return;

            IReadOnlyList<PlayerLifeBody> bodies = _playerBodyRegistry.ServerBodies;
            for (int i = 0; i < bodies.Count; i++) {
                if (bodies[i] != null)
                    Breathe(bodies[i], Time.deltaTime);
            }
        }

        private void Breathe(PlayerLifeBody body, float deltaTime) {
            Breather breather = GetBreather(body);
            if (breather == null || breather.Oxygen.Tank == null)
                return;

            // Who comes back breathes from a full tank.
            if (body.Damageable.IsDead) {
                breather.SuffocationTimer = 0f;
                breather.Oxygen.ServerSetOxygen(breather.Oxygen.ServerSizeTank());
                return;
            }

            bool isOnPlatform = _shipOverboardQuery.IsOverboard(body.netIdentity) == false;
            bool isWithoutAir = _configuration.SpendsAir && _respawnModel.IsOn &&
                _airZones.HasAir(body.transform.position, isOnPlatform) == false;
            float tankSeconds = breather.Oxygen.ServerSizeTank();
            float oxygen = OxygenRule.Step(breather.Oxygen.Tank.Oxygen, tankSeconds, isWithoutAir,
                _configuration.RefillSeconds, deltaTime);
            if (oxygen != breather.Oxygen.Tank.Oxygen)
                breather.Oxygen.ServerSetOxygen(oxygen);

            if (body.IsFainted)
                breather.FaintedSeconds = _faint.ServerStep(body, oxygen, breather.FaintedSeconds, deltaTime);
            else
                Suffocate(body, breather, oxygen, deltaTime);
        }

        private void Suffocate(PlayerLifeBody body, Breather breather, float oxygen, float deltaTime) {
            if (OxygenRule.IsEmpty(oxygen) == false) {
                breather.SuffocationTimer = 0f;
                return;
            }

            breather.SuffocationTimer += deltaTime;
            if (breather.SuffocationTimer < _configuration.SuffocationTickSeconds)
                return;

            breather.SuffocationTimer -= _configuration.SuffocationTickSeconds;
            if (body.Damageable.Health <= _configuration.SuffocationDamage && _faint.ServerTryFaint(body)) {
                breather.FaintedSeconds = 0f;
                breather.SuffocationTimer = 0f;
                return;
            }

            body.Damageable.ServerApplyDamage(new DamageInfo(_configuration.SuffocationDamage, DamageType.Suffocation));
        }

        private Breather GetBreather(PlayerLifeBody body) {
            if (_breathers.TryGetValue(body, out Breather breather))
                return breather;

            PlayerOxygen oxygen = body.GetComponent<PlayerOxygen>();
            breather = oxygen != null ? new Breather { Oxygen = oxygen } : null;
            _breathers.Add(body, breather);
            return breather;
        }

        private void OnServerBodyRemoved(PlayerLifeBody body) =>
            _breathers.Remove(body);
    }
}
