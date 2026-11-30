using System.Collections.Generic;
using Features.GameCoreModule.Contracts;
using Features.PirateModule.Core;
using Features.PirateModule.Island;
using Features.PlayerLifeModule.Scripts;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.PirateModule.Systems {
    // Server, a few times a second: wakes the islands the ship or a player comes near and lets the others sleep
    // (PirateWakeRule). A world shift moves the points but not their pirates: they go, and new ones come at the next check.
    public sealed class PirateIslandWakeSystem : ITickable, IWorldShiftFollower {
        private const float CHECK_INTERVAL_SECONDS = 0.5f;

        private readonly PirateIslandRegistry _pirateIslandRegistry;
        private readonly IPlayerBodyRegistry _playerBodyRegistry;
        private readonly IShipPositionSource _shipPositionSource;

        private float _nextCheckTime;

        public PirateIslandWakeSystem(PirateIslandRegistry pirateIslandRegistry, IPlayerBodyRegistry playerBodyRegistry, IShipPositionSource shipPositionSource) {
            _pirateIslandRegistry = pirateIslandRegistry;
            _playerBodyRegistry = playerBodyRegistry;
            _shipPositionSource = shipPositionSource;
        }

        public void Tick() {
            if (NetworkServer.active == false || Time.time < _nextCheckTime)
                return;

            _nextCheckTime = Time.time + CHECK_INTERVAL_SECONDS;
            IReadOnlyList<PirateIsland> islands = _pirateIslandRegistry.Islands;
            for (int i = 0; i < islands.Count; i++)
                Check(islands[i]);
        }

        public void FollowWorldShift(Vector3 delta) {
            if (NetworkServer.active == false)
                return;

            _nextCheckTime = Time.time + CHECK_INTERVAL_SECONDS;
            IReadOnlyList<PirateIsland> islands = _pirateIslandRegistry.Islands;
            for (int i = 0; i < islands.Count; i++)
                islands[i].ServerSleep();
        }

        private void Check(PirateIsland island) {
            bool shouldBeAwake = PirateWakeRule.ShouldBeAwake(island.IsAwake, NearestSqrDistance(island.transform.position), island.WakeDistance, island.SleepDistance);
            if (shouldBeAwake == island.IsAwake)
                return;

            if (shouldBeAwake)
                island.ServerWake();
            else
                island.ServerSleep();
        }

        private float NearestSqrDistance(Vector3 point) {
            float nearest = float.PositiveInfinity;
            if (_shipPositionSource.TryGetShipPosition(out Vector3 ship))
                nearest = (ship - point).sqrMagnitude;

            IReadOnlyList<PlayerLifeBody> bodies = _playerBodyRegistry.ServerBodies;
            for (int i = 0; i < bodies.Count; i++) {
                if (bodies[i] != null)
                    nearest = Mathf.Min(nearest, (bodies[i].transform.position - point).sqrMagnitude);
            }

            return nearest;
        }
    }
}
