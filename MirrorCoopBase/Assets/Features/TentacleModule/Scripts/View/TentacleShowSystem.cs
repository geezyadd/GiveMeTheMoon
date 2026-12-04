using System.Collections.Generic;
using Features.ExplosionModule.Contracts;
using Features.GameCoreModule.Contracts;
using Features.ShipModule.Scripts;
using Features.TentacleModule.Contracts;
using Features.TentacleModule.Scripts.Configuration;
using Features.TentacleModule.Scripts.Core;
using Features.TentacleModule.Scripts.Server;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.TentacleModule.Scripts.View {
    // Every peer: shows the tentacles the server sent on the run's ship: anchors holding it and grabbers snatching a
    // player off it. A slap is decided where it lands; the host's copy of it hurts the tentacle on the server (every
    // attacker's body is simulated on the host); so does the host's copy of an explosion's wave. A grabber's catch is
    // each peer's own (its tip reaches that peer's copy of the player); the host's copy letting go without the server's
    // word (it never reached them, the player is gone) ends it on the server.
    public sealed class TentacleShowSystem : ITickable, IWorldShiftFollower {
        private readonly TentacleConfiguration _configuration;
        private readonly IShipRunBindingModel _shipRunBindingModel;
        private readonly IShipClientBindingModel _shipClientBindingModel;
        private readonly TentacleServer _tentacleServer;
        private readonly DiContainer _container;
        private readonly List<TentacleBody> _bodies = new();
        private readonly List<TentacleGrabberHand> _grabbers = new();

        public TentacleShowSystem(TentacleConfiguration configuration, IShipRunBindingModel shipRunBindingModel,
                                  IShipClientBindingModel shipClientBindingModel, TentacleServer tentacleServer, DiContainer container) {
            _configuration = configuration;
            _shipRunBindingModel = shipRunBindingModel;
            _shipClientBindingModel = shipClientBindingModel;
            _tentacleServer = tentacleServer;
            _container = container;
        }

        public void Show(int id, Vector3 gripLocal, Vector3 rootWorld, Quaternion rootRotation) {
            ShipBase ship = Ship;
            if (ship == null || _configuration.AnchorPrefab == null || Find(id) != null)
                return;

            TentacleAnchorGrip anchor = _container.InstantiatePrefabForComponent<TentacleAnchorGrip>(_configuration.AnchorPrefab, rootWorld, rootRotation, null);
            TentacleBody body = anchor.Body;
            body.Slapped += OnSlapped;
            body.Exploded += OnExploded;
            anchor.Hold(id, TentacleTargetIds.Pack(id), ship.transform, gripLocal, rootWorld, rootRotation, _configuration.GrabSeconds);
            _bodies.Add(body);
        }

        // A grabber out of the void at rootWorld for the player with this network id: it snatches them and holds them
        // up there until the server says it lets go.
        public void ShowGrabber(int id, uint victimNetId, Vector3 rootWorld) {
            ShipBase ship = Ship;
            ITentacleCatchable victim = FindCatchable(victimNetId);
            if (ship == null || victim == null || _configuration.GrabberPrefab == null || Find(id) != null) {
                if (NetworkServer.active)
                    _tentacleServer.EndGrabber(id, false);
                return;
            }

            Quaternion rootRotation = TentacleGrabRule.Upright(victim.GripPoint - rootWorld, ship.transform.rotation);
            TentacleGrabberHand hand = _container.InstantiatePrefabForComponent<TentacleGrabberHand>(_configuration.GrabberPrefab, rootWorld, rootRotation, null);
            hand.Mode = TentacleGrabberMode.HoldUntilKnockedOff;
            TentacleBody body = hand.Body;
            body.Slapped += OnSlapped;
            body.Exploded += OnExploded;
            hand.LetGone += OnGrabberLetGone;
            hand.Catch(id, TentacleTargetIds.Pack(id), victim, rootWorld, rootRotation, _configuration.GrabSeconds, _configuration.GoneSeconds, rootWorld);
            body.IgnoreHolderColliders(ship.transform);
            _bodies.Add(body);
            _grabbers.Add(hand);
        }

        // The server binds the run's ship only on its own side; a remote client knows it from its client binding.
        private ShipBase Ship =>
            _shipRunBindingModel.Ship != null ? _shipRunBindingModel.Ship : _shipClientBindingModel.Ship;

        public void FollowWorldShift(Vector3 delta) {
            foreach (TentacleBody body in _bodies) {
                if (body != null)
                    body.ShiftWorld(delta);
            }
        }

        public void Jerk(int id) =>
            Find(id)?.Jerk();

        // A grabber drops the player it holds as they are; an anchor lets go of the ship.
        public void End(int id, bool isKilled) {
            TentacleGrabberHand hand = FindGrabber(id);
            if (hand != null)
                hand.LetGo();
            else
                Find(id)?.Release(_configuration.GoneSeconds);
        }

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
                body.Exploded -= OnExploded;
                TentacleGrabberHand hand = FindGrabber(body.Id);
                if (hand != null) {
                    hand.LetGone -= OnGrabberLetGone;
                    _grabbers.Remove(hand);
                }

                Object.Destroy(body.gameObject);
                _bodies.RemoveAt(i);
            }
        }

        private void OnSlapped(TentacleBody body) {
            if (NetworkServer.active)
                _tentacleServer.Damage(body.Id, _configuration.SlapDamage);
        }

        // The host's copy of the wave hurts it on the server, like a slap.
        private void OnExploded(TentacleBody body, ExplosionHit hit) {
            if (NetworkServer.active)
                _tentacleServer.Damage(body.Id, _configuration.ExplosionDamage(hit.Speed));
        }

        private void OnGrabberLetGone(TentacleGrabberHand hand) {
            if (NetworkServer.active)
                _tentacleServer.EndGrabber(hand.Body.Id, false);
        }

        private static ITentacleCatchable FindCatchable(uint netId) {
            NetworkIdentity identity = null;
            if (NetworkServer.active)
                NetworkServer.spawned.TryGetValue(netId, out identity);
            if (identity == null && NetworkClient.active)
                NetworkClient.spawned.TryGetValue(netId, out identity);

            return identity != null ? identity.GetComponentInChildren<ITentacleCatchable>() : null;
        }

        private TentacleGrabberHand FindGrabber(int id) {
            foreach (TentacleGrabberHand hand in _grabbers) {
                if (hand != null && hand.Body.Id == id)
                    return hand;
            }

            return null;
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
