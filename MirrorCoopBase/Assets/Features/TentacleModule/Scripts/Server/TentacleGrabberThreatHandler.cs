using System;
using System.Collections.Generic;
using Features.DirectorModule.Contracts;
using Features.ShipImpactModule.Scripts;
using Features.ShipModule.Scripts;
using Features.ShipModule.Scripts.Generated;
using Features.ShipModule.Scripts.Hull;
using Features.TentacleModule.Contracts;
using Features.TentacleModule.Scripts.Configuration;
using Features.TentacleModule.Scripts.Core;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.TentacleModule.Scripts.Server {
    // Server, the director's card "ship_tentacle_grabber": with no warning a grabber comes out beside the cruising ship,
    // snatches a player off the deck (everything they carry drops) and holds them up out there, its root fixed in the
    // world, while the ship flies on: the crew has to turn back and knock it off (slaps, guns, explosions). The card
    // runs until it lets go.
    public sealed class TentacleGrabberThreatHandler : IThreatHandler, IInitializable, IDisposable {
        public const string THREAT_ID = "ship_tentacle_grabber";

        private readonly IThreatRegistry _threatRegistry;
        private readonly IShipHullStepSource _shipHullStepSource;
        private readonly IReadOnlyShipRunModel _shipRunModel;
        private readonly TentacleServer _tentacleServer;
        private readonly TentacleConfiguration _configuration;
        private readonly List<ShipRider> _candidates = new();
        private int _aboard;
        private IDisposable _registration;

        public TentacleGrabberThreatHandler(IThreatRegistry threatRegistry, IShipHullStepSource shipHullStepSource, IReadOnlyShipRunModel shipRunModel,
                                            TentacleServer tentacleServer, TentacleConfiguration configuration) {
            _threatRegistry = threatRegistry;
            _shipHullStepSource = shipHullStepSource;
            _shipRunModel = shipRunModel;
            _tentacleServer = tentacleServer;
            _configuration = configuration;
        }

        public void Initialize() =>
            _registration = _threatRegistry.Register(THREAT_ID, this);

        public void Dispose() =>
            _registration?.Dispose();

        // Only in cruise, on the server, one grabber at a time, with a player on the deck it can take, and (picked by the
        // director, not forced from the debug window) enough players aboard that someone is left to knock it off.
        public bool CanStart(in ThreatContext context) =>
            NetworkServer.active && _configuration.GrabberPrefab != null && _shipRunModel.IsAvailable && _shipRunModel.Phase == ShipRunPhase.Cruise
            && _tentacleServer.Grabbers.Count == 0 && _shipHullStepSource.TryGetStep(out ShipHullStep step) && FindCandidates(step.Ship) > 0
            && (context.IsForced || _aboard >= _configuration.GrabberMinPlayersAboard);

        public IThreatRun Start(in ThreatContext context) {
            if (!CanStart(context) || !_shipHullStepSource.TryGetStep(out ShipHullStep step) || step.Boxes.Count == 0)
                return FinishedThreatRun.Failed;

            ShipBase ship = step.Ship;
            FindCandidates(ship);
            ShipRider victim = _candidates[UnityEngine.Random.Range(0, _candidates.Count)];
            TentacleGrabber grabber = _tentacleServer.StartGrabber(ship, victim.netId, PickRoot(ship, step, victim));
            return new TentacleThreatRun(_tentacleServer, grabber.Id);
        }

        // The players standing on the ship a grabber can catch now (aboard: the deck carries them; not seated, not held
        // already). Riders.All lists only the seated ones, so every spawned player is asked. Counts every player aboard,
        // seated too, in _aboard.
        private int FindCandidates(ShipBase ship) {
            _candidates.Clear();
            _aboard = 0;
            if (ship == null)
                return 0;

            foreach (NetworkIdentity identity in NetworkServer.spawned.Values) {
                if (identity == null || !identity.TryGetComponent(out ShipRider rider))
                    continue;

                bool isAboard = ship.Riders.IsAboard(rider);
                if (isAboard)
                    _aboard++;

                if (!isAboard || rider.IsRiding || rider.IsSeated)
                    continue;

                ITentacleCatchable catchable = rider.GetComponentInChildren<ITentacleCatchable>();
                if (catchable != null && catchable.CanBeCaught)
                    _candidates.Add(rider);
            }

            return _candidates.Count;
        }

        // World: beside the player, led by the ship's cruise so they ride into its reach.
        private Vector3 PickRoot(ShipBase ship, ShipHullStep step, ShipRider victim) {
            ShipHullBox hull = ShipHullBox.Enclose(step.Boxes);
            ITentacleCatchable catchable = victim.GetComponentInChildren<ITentacleCatchable>();
            Vector3 victimLocal = ship.transform.InverseTransformPoint(catchable.GripPoint);
            float deckTop = ship.DeckGeometry != null && ship.DeckGeometry.TryGetDeckSurfaceY(victimLocal, out float surfaceY)
                ? surfaceY
                : hull.Center.y + hull.HalfExtents.y;
            Vector3 rootLocal = TentacleGrabRule.SideRoot(victimLocal, hull.Center, hull.HalfExtents, deckTop, _configuration.GrabberRootOutMeters,
                                                          _configuration.GrabberRootDownMeters);
            return ship.transform.TransformPoint(rootLocal) + ship.CruiseVelocity * _configuration.GrabberLeadSeconds;
        }
    }
}
