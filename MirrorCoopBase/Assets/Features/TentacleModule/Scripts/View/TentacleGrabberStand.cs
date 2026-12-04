using Features.ExplosionModule.Contracts;
using Features.TentacleModule.Contracts;
using Features.TentacleModule.Scripts.Configuration;
using Features.TentacleModule.Scripts.Core;
using UnityEngine;
using Zenject;

namespace Features.TentacleModule.Scripts.View {
    // The grabber's test stand in the lobby, on every peer alone (nothing over the network; each peer sees the same
    // players walk in, so they all show it): a player whose middle comes into the zone is caught by a grabber that
    // comes out of the void on `_root`, lifted and thrown onto `_throwTo` (the Throw mode; in the game it holds
    // instead). Knock it off first and it drops them: `_slapsToLetGo` slaps, or guns (each shot that strikes it on
    // this peer takes `_shotDamage` from the configuration's health), or explosions (by the wave's speed where it reaches
    // the tentacle). `_cooldownSeconds` after it is gone the zone
    // catches again.
    public sealed class TentacleGrabberStand : MonoBehaviour {
        private const int STAND_ID = -3;

        [Tooltip("The zone a player is caught in (a trigger on this stand).")]
        [SerializeField] private Collider _zone;
        [Tooltip("The void it comes out of: a point on the deck beside the zone.")]
        [SerializeField] private Transform _root;
        [Tooltip("Where it throws the player.")]
        [SerializeField] private Transform _throwTo;
        [Tooltip("Slaps that knock it off.")]
        [SerializeField, Min(1)] private int _slapsToLetGo = 1;
        [Tooltip("The damage of one shot that strikes it, out of the configuration's health.")]
        [SerializeField, Min(0f)] private float _shotDamage = 25f;
        [Tooltip("Seconds after it is gone before the zone catches again.")]
        [SerializeField, Min(0f)] private float _cooldownSeconds = 3f;

        private TentacleConfiguration _configuration;
        private TentacleCatchableRegistry _registry;
        private DiContainer _container;
        private TentacleGrabberHand _hand;
        private int _slaps;
        private float _health;
        private float _waitLeft;

        [Inject]
        private void Construct(TentacleConfiguration configuration, TentacleCatchableRegistry registry, DiContainer container) {
            _configuration = configuration;
            _registry = registry;
            _container = container;
        }

        private void Update() {
            if (_hand != null) {
                if (!_hand.Body.IsGone)
                    return;

                Destroy(_hand.gameObject);
                _hand = null;
                _waitLeft = _cooldownSeconds;
            }

            _waitLeft -= Time.deltaTime;
            if (_waitLeft > 0f || _registry == null)
                return;

            foreach (ITentacleCatchable catchable in _registry.Catchables) {
                if (catchable.CanBeCaught && IsInZone(catchable.GripPoint)) {
                    Spawn(catchable);
                    return;
                }
            }
        }

        private bool IsInZone(Vector3 point) =>
            _zone != null && _zone.bounds.Contains(point) && (_zone.ClosestPoint(point) - point).sqrMagnitude < 0.0001f;

        private void Spawn(ITentacleCatchable victim) {
            if (_configuration == null || _configuration.GrabberPrefab == null || _root == null || _throwTo == null)
                return;

            Vector3 rootWorld = _root.position;
            Quaternion rootRotation = TentacleGrabRule.Upright(victim.GripPoint - rootWorld, _root.rotation);
            _hand = _container.InstantiatePrefabForComponent<TentacleGrabberHand>(_configuration.GrabberPrefab, rootWorld, rootRotation, transform);
            _hand.Body.Slapped += OnSlapped;
            _hand.Body.Shot += OnShot;
            _hand.Body.Exploded += OnExploded;
            _hand.Catch(STAND_ID, 0, victim, rootWorld, rootRotation, _configuration.GrabSeconds, _configuration.GoneSeconds, _throwTo.position);
            _hand.Body.IgnoreHolderColliders(transform);
            _slaps = 0;
            _health = _configuration.Health;
        }

        private void OnSlapped(TentacleBody body) {
            if (_hand == null || body != _hand.Body || !body.IsHolding)
                return;

            _slaps++;
            if (_slaps >= _slapsToLetGo)
                _hand.LetGo();
        }

        private void OnShot(TentacleBody body) =>
            Hurt(body, _shotDamage);

        private void OnExploded(TentacleBody body, ExplosionHit hit) =>
            Hurt(body, _configuration.ExplosionDamage(hit.Speed));

        private void Hurt(TentacleBody body, float damage) {
            if (_hand == null || body != _hand.Body || !body.IsHolding)
                return;

            _health -= damage;
            if (_health <= 0f)
                _hand.LetGo();
        }
    }
}
