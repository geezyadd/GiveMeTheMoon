using Features.ExplosionModule.Contracts;
using Features.TentacleModule.Scripts.Configuration;
using Features.TentacleModule.Scripts.Core;
using UnityEngine;
using Zenject;

namespace Features.TentacleModule.Scripts.View {
    // The anchor's test stand in the lobby, on every peer alone (nothing over the network): a tentacle grows from below and
    // beyond the stand's right side and holds the grip point. Slaps knock it off: after
    // `_slapsToLetGo` of them it lets go and sinks away, and `_regrabSeconds` later a new one grabs again, round and
    // round. Bump into it, push it, slap it in flight. Guns knock it off too: each shot that strikes it on this peer
    // takes `_shotDamage` from the configuration's health (the server knows no such tentacle, so it counts here), and
    // so do explosions (the configuration's explosion damage by the wave's speed where it reaches the tentacle).
    public sealed class TentacleLobbyStand : MonoBehaviour {
        private const int STAND_ID = -2;

        [Tooltip("The point the tentacle holds, a child of this stand.")]
        [SerializeField] private Transform _grip;
        [Tooltip("Slaps that knock it off.")]
        [SerializeField, Min(1)] private int _slapsToLetGo = 1;
        [Tooltip("The damage of one shot that strikes it, out of the configuration's health.")]
        [SerializeField, Min(0f)] private float _shotDamage = 25f;
        [Tooltip("Seconds after it is gone before the next one grabs.")]
        [SerializeField, Min(0f)] private float _regrabSeconds = 2f;

        private TentacleConfiguration _configuration;
        private DiContainer _container;
        private TentacleBody _body;
        private int _slaps;
        private float _health;
        private float _waitLeft;

        [Inject]
        private void Construct(TentacleConfiguration configuration, DiContainer container) {
            _configuration = configuration;
            _container = container;
        }

        private void Start() =>
            Spawn();

        private void Update() {
            if (_body != null) {
                if (!_body.IsGone)
                    return;

                Destroy(_body.gameObject);
                _body = null;
                _waitLeft = _regrabSeconds;
            }

            _waitLeft -= Time.deltaTime;
            if (_waitLeft <= 0f)
                Spawn();
        }

        private void Spawn() {
            if (_configuration == null || _configuration.AnchorPrefab == null || _grip == null)
                return;

            Vector3 gripLocal = transform.InverseTransformPoint(_grip.position);
            Vector3 rootWorld = transform.TransformPoint(gripLocal + new Vector3(_configuration.RootOutMeters, -_configuration.RootDownMeters, 0f));
            Quaternion rootRotation = TentacleGrabRule.Upright(_grip.position - rootWorld, transform.rotation);
            TentacleAnchorGrip anchor = _container.InstantiatePrefabForComponent<TentacleAnchorGrip>(_configuration.AnchorPrefab, rootWorld, rootRotation, transform);
            _body = anchor.Body;
            _body.Slapped += OnSlapped;
            _body.Shot += OnShot;
            _body.Exploded += OnExploded;
            anchor.Hold(STAND_ID, 0, transform, gripLocal, rootWorld, rootRotation, _configuration.GrabSeconds);
            _slaps = 0;
            _health = _configuration.Health;
        }

        private void OnSlapped(TentacleBody body) {
            if (body != _body || !body.IsHolding)
                return;

            _slaps++;
            if (_slaps >= _slapsToLetGo)
                body.Release(_configuration.GoneSeconds);
        }

        private void OnShot(TentacleBody body) =>
            Hurt(body, _shotDamage);

        private void OnExploded(TentacleBody body, ExplosionHit hit) =>
            Hurt(body, _configuration.ExplosionDamage(hit.Speed));

        private void Hurt(TentacleBody body, float damage) {
            if (body != _body || !body.IsHolding)
                return;

            _health -= damage;
            if (_health <= 0f)
                body.Release(_configuration.GoneSeconds);
        }
    }
}
