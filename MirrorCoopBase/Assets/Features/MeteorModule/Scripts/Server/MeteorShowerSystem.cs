using System.Collections.Generic;
using Features.GameCoreModule.Contracts;
using Features.MeteorModule.Scripts.Configuration;
using Features.MeteorModule.Scripts.Core;
using Features.ShipImpactModule.Scripts;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.MeteorModule.Scripts.Server {
    // Server, every physics step: keeps the ship's velocity, launches the meteors whose time came (aimed at where the
    // ship will be by its pose and velocity now) and moves every flying meteor along its line; a meteor whose path this
    // step touched the hull hits the ship and is over. Meteors still to launch are dropped while the ship does not fly.
    // A meteor past its life is over without a message (every peer drops it at the same time).
    public sealed class MeteorShowerSystem : IFixedTickable, IWorldShiftFollower {
        private readonly MeteorShowerServer _meteorShowerServer;
        private readonly MeteorShipVelocity _meteorShipVelocity;
        private readonly MeteorShipImpact _meteorShipImpact;
        private readonly IShipHullStepSource _shipHullStepSource;
        private readonly MeteorShowerConfiguration _configuration;

        public MeteorShowerSystem(MeteorShowerServer meteorShowerServer, MeteorShipVelocity meteorShipVelocity, MeteorShipImpact meteorShipImpact,
                                  IShipHullStepSource shipHullStepSource, MeteorShowerConfiguration configuration) {
            _meteorShowerServer = meteorShowerServer;
            _meteorShipVelocity = meteorShipVelocity;
            _meteorShipImpact = meteorShipImpact;
            _shipHullStepSource = shipHullStepSource;
            _configuration = configuration;
        }

        public void FixedTick() {
            if (!NetworkServer.active) {
                _meteorShowerServer.Clear();
                return;
            }

            bool hasStep = _shipHullStepSource.TryGetStep(out ShipHullStep step);
            _meteorShipVelocity.Set(hasStep && Time.fixedDeltaTime > 0f ? (step.To.position - step.From.position) / Time.fixedDeltaTime : Vector3.zero);
            double now = NetworkTime.time;
            if (hasStep)
                _meteorShowerServer.LaunchDue(now, step.To.position, _meteorShipVelocity.Velocity, step.Ship.TurnRateMultiplier);
            else
                _meteorShowerServer.DropPending();

            IReadOnlyList<MeteorShower> showers = _meteorShowerServer.Showers;
            for (int i = 0; i < showers.Count; i++)
                MoveMeteors(showers[i], now, hasStep, step);

            _meteorShowerServer.RemoveDone(now);
        }

        public void FollowWorldShift(Vector3 delta) =>
            _meteorShowerServer.Shift(delta);

        private void MoveMeteors(MeteorShower shower, double now, bool hasStep, ShipHullStep step) {
            for (int i = 0; i < shower.Count; i++) {
                if (!shower.IsFlying(i, now, _configuration.FlightAfterAimSeconds))
                    continue;

                MeteorLaunch meteor = shower.Meteors[i];
                Vector3 position = meteor.PositionAt(now);
                float radius = _configuration.GetSize(meteor.Size).Radius;
                if (hasStep && MeteorHullHitRule.TryHit(step.Boxes, step.From, step.To, shower.GetLastPosition(i), position, radius, out Vector3 hullPoint)) {
                    _meteorShipImpact.Apply(step.Ship, meteor.Size, hullPoint, position, _meteorShipVelocity.Velocity, MeteorTargetIds.Pack(shower.Id, i).GetHashCode());
                    _meteorShowerServer.End(shower, i, hullPoint);
                    continue;
                }

                shower.SetLastPosition(i, position);
            }
        }
    }
}
