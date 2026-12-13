using Features.GameCoreModule.Contracts;
using Features.ShipDamageModule.Scripts.Damage;
using Features.WatcherModule.Configuration;
using UnityEngine;

namespace Features.WatcherModule.Server {
    // Server: one bite into the hull at a world point: the hull loses its HP (cause Gnaw, the watcher as the source)
    // and the ship's damage rule gets a weak impact there (a chance to break the module beside it or open a breach).
    public sealed class WatcherBiteService : IWatcherBiteService {
        private readonly IShipHull _shipHull;
        private readonly IShipImpactDamageService _shipImpactDamageService;
        private readonly WatcherConfiguration _watcherConfiguration;

        public WatcherBiteService(IShipHull shipHull, IShipImpactDamageService shipImpactDamageService, WatcherConfiguration watcherConfiguration) {
            _shipHull = shipHull;
            _shipImpactDamageService = shipImpactDamageService;
            _watcherConfiguration = watcherConfiguration;
        }

        public void ServerBite(Vector3 hullPoint, long sourceId) {
            _shipHull.ServerApplyDamage(new ShipDamage(_watcherConfiguration.BiteHullDamage, ShipDamageCause.Gnaw, hullPoint, sourceId));
            _shipImpactDamageService.ServerApplyImpact(hullPoint, _watcherConfiguration.BiteImpactStrength);
        }
    }
}
