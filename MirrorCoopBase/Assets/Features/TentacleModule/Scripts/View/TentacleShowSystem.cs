using System.Collections.Generic;
using Features.ShipModule.Scripts;
using Features.TentacleModule.Scripts.Configuration;
using Features.TentacleModule.Scripts.Core;
using Features.TentacleModule.Scripts.Server;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.TentacleModule.Scripts.View {
    // Every peer: shows the tentacles the server sent on the run's ship. A slap is decided where it lands; the host's
    // copy of it hurts the tentacle on the server (every attacker's body is simulated on the host).
    public sealed class TentacleShowSystem : ITickable {
        private readonly TentacleConfiguration _configuration;
        private readonly IShipRunBindingModel _shipRunBindingModel;
        private readonly TentacleServer _tentacleServer;
        private readonly DiContainer _container;
        private readonly List<TentacleBody> _bodies = new();

        public TentacleShowSystem(TentacleConfiguration configuration, IShipRunBindingModel shipRunBindingModel, TentacleServer tentacleServer,
                                  DiContainer container) {
            _configuration = configuration;
            _shipRunBindingModel = shipRunBindingModel;
            _tentacleServer = tentacleServer;
            _container = container;
        }

        public void Show(int id, Vector3 gripLocal, Vector3 rootLocal, float side) {
            ShipBase ship = _shipRunBindingModel.Ship;
            if (ship == null || _configuration.Prefab == null || Find(id) != null)
                return;

            TentacleBody body = _container.InstantiatePrefabForComponent<TentacleBody>(_configuration.Prefab, ship.transform);
            body.Slapped += OnSlapped;
            body.Show(id, TentacleTargetIds.Pack(id), ship.transform, gripLocal, rootLocal, side, _configuration.GrabSeconds);
            _bodies.Add(body);
        }

        public void Jerk(int id) =>
            Find(id)?.Jerk();

        public void End(int id, bool isKilled) =>
            Find(id)?.Release(_configuration.GoneSeconds);

        public void Tick() {
            for (int i = _bodies.Count - 1; i >= 0; i--) {
                TentacleBody body = _bodies[i];
                if (body == null) {
                    _bodies.RemoveAt(i);
                    continue;
                }

                if (!NetworkClient.active && !NetworkServer.active)
                    body.Release(0f);

                if (!body.IsGone)
                    continue;

                body.Slapped -= OnSlapped;
                Object.Destroy(body.gameObject);
                _bodies.RemoveAt(i);
            }
        }

        private void OnSlapped(TentacleBody body) {
            if (NetworkServer.active)
                _tentacleServer.Damage(body.Id, _configuration.SlapDamage);
        }

        private TentacleBody Find(int id) {
            foreach (TentacleBody body in _bodies) {
                if (body != null && body.Id == id)
                    return body;
            }

            return null;
        }
    }
}
