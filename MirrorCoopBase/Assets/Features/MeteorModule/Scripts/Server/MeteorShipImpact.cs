using Features.GameCoreModule.Contracts;
using Features.MeteorModule.Scripts.Configuration;
using Features.MeteorModule.Scripts.Core;
using Features.ShipDamageModule.Scripts.Damage;
using Features.ShipImpactModule.Scripts;
using Features.ShipModule.Scripts;
using Features.ShipModule.Scripts.Contracts;
using UnityEngine;

namespace Features.MeteorModule.Scripts.Server {
    // Server: a meteor struck the hull: hull damage, maybe a breakdown or a breach, a push (a large one knocks the
    // ship back like a large rock) and the impact's shake and dust on every peer.
    public sealed class MeteorShipImpact {
        private readonly IShipHull _shipHull;
        private readonly IShipImpactDamageService _shipImpactDamageService;
        private readonly IShipRockKnockbackRule _shipRockKnockbackRule;
        private readonly IShipServerImpactEventPublisher _shipServerImpactEventPublisher;
        private readonly IReadOnlyComponentRegistry<ShipImpactSync> _shipImpactSyncRegistry;
        private readonly MeteorShowerConfiguration _configuration;

        public MeteorShipImpact(IShipHull shipHull, IShipImpactDamageService shipImpactDamageService, IShipRockKnockbackRule shipRockKnockbackRule,
                                IShipServerImpactEventPublisher shipServerImpactEventPublisher,
                                IReadOnlyComponentRegistry<ShipImpactSync> shipImpactSyncRegistry, MeteorShowerConfiguration configuration) {
            _shipHull = shipHull;
            _shipImpactDamageService = shipImpactDamageService;
            _shipRockKnockbackRule = shipRockKnockbackRule;
            _shipServerImpactEventPublisher = shipServerImpactEventPublisher;
            _shipImpactSyncRegistry = shipImpactSyncRegistry;
            _configuration = configuration;
        }

        public void Apply(ShipBase ship, MeteorSize size, Vector3 hullPoint, Vector3 meteorPosition, Vector3 shipVelocity, long sourceId) {
            MeteorSizeSettings settings = _configuration.GetSize(size);
            _shipHull.ServerApplyDamage(new ShipDamage(settings.Damage, ShipDamageCause.Meteor, hullPoint, sourceId));
            _shipImpactDamageService.ServerApplyImpact(hullPoint, settings.ImpactStrength);
            Push(ship, size, meteorPosition, shipVelocity);
            Broadcast(new ShipRockImpact(size == MeteorSize.Large ? ShipRockImpactKind.Large : ShipRockImpactKind.Small, hullPoint, settings.ImpactStrength));
        }

        private void Push(ShipBase ship, MeteorSize size, Vector3 meteorPosition, Vector3 shipVelocity) {
            Vector3 heading = ship.transform.forward;
            heading.y = 0f;
            heading.Normalize();
            Vector3 away = _shipRockKnockbackRule.CalculateAwayDirection(ship.transform.position, meteorPosition, heading);
            ShipKnockbackImpulse impulse = size == MeteorSize.Large
                ? _shipRockKnockbackRule.CalculateLargeKnockback(away, heading, shipVelocity)
                : _shipRockKnockbackRule.CalculateSmallPush(away, heading, shipVelocity);
            ship.Knockback.ApplyKnockback(impulse.Velocity, impulse.FadeSeconds, impulse.MaxAcceleration);
        }

        private void Broadcast(ShipRockImpact impact) {
            _shipServerImpactEventPublisher.PublishServerImpact(impact);
            foreach (ShipImpactSync sync in _shipImpactSyncRegistry.Items)
                sync.ServerBroadcast(impact);
        }
    }
}
