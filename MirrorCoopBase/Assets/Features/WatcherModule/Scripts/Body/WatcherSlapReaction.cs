using Features.TargetModule;
using Features.WatcherModule.Configuration;
using Features.WatcherModule.Core;
using Features.WatcherModule.Server;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.WatcherModule.Body {
    // A player's ordinary slap on a watcher (its Target is Hittable; the hit lands on every peer that simulates the
    // slapping body, the host's copy acts): it is hurt by the slap damage, drops what it carries and is thrown away
    // from the hull, stunned for a while; then its brain flies it back. Only the server reacts.
    public sealed class WatcherSlapReaction : MonoBehaviour {
        [SerializeField] private Target _target;
        [SerializeField] private WatcherHealth _health;
        [SerializeField] private WatcherMotor _motor;
        [SerializeField] private WatcherParcelCarrier _parcelCarrier;

        private IWatcherShipSenses _watcherShipSenses;
        private IWatcherHullRule _watcherHullRule;
        private WatcherConfiguration _watcherConfiguration;
        private float _stunnedUntil = float.MinValue;

        public bool IsStunned => Time.time < _stunnedUntil;

        [Inject]
        private void InjectDependencies(IWatcherShipSenses watcherShipSenses, IWatcherHullRule watcherHullRule, WatcherConfiguration watcherConfiguration) {
            _watcherShipSenses = watcherShipSenses;
            _watcherHullRule = watcherHullRule;
            _watcherConfiguration = watcherConfiguration;
        }

        private void OnEnable() =>
            _target.Hit += OnHit;

        private void OnDisable() =>
            _target.Hit -= OnHit;

        private void OnHit(TargetHit hit) {
            if (NetworkServer.active == false || _health.IsAlive == false)
                return;

            _health.ServerDamage(_watcherConfiguration.SlapDamage);
            _parcelCarrier.ServerDrop();
            if (_health.IsAlive == false || _watcherShipSenses.TryGetObstacle(out WatcherHullObstacle hull) == false)
                return;

            Vector3 limbVelocity = transform.parent != null ? transform.parent.InverseTransformDirection(hit.LimbVelocity) : hit.LimbVelocity;
            _motor.Throw(_watcherHullRule.ThrowVelocity(limbVelocity, _motor.LocalPosition, hull, _watcherConfiguration.KnockbackSpeed),
                _watcherConfiguration.StunDrag);
            _stunnedUntil = Time.time + _watcherConfiguration.StunSeconds;
        }
    }
}
