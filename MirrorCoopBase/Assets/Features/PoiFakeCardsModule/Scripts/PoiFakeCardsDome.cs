using Features.ExplosionModule;
using Features.PlayerLifeModule.Scripts;
using Features.PoiFakeCardsModule.Core;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.PoiFakeCardsModule {
    // The opaque dome over the telescope island while its player is locked in: it closes and opens over the same
    // server time on every peer (a late joiner sees it as it is). While it is closed the server pushes every other live
    // player inside it out (an explosion's wave, no damage, from the island's middle side), again while they stay in;
    // it is solid only once it is fully closed and nobody but the seated player is inside, so nobody is shut in.
    public sealed class PoiFakeCardsDome : NetworkBehaviour {
        [Tooltip("The dome's shell; it grows from nothing while the dome closes.")]
        [SerializeField] private Transform _shell;
        [SerializeField] private Collider[] _shellColliders;
        [Tooltip("The telescope island's middle at its floor: the dome's centre.")]
        [SerializeField] private Transform _center;

        [SyncVar] private bool _isClosed;
        [SyncVar] private double _changedAt = double.NegativeInfinity;
        [SyncVar] private bool _isSolid;

        private PoiFakeCardsConfiguration _poiFakeCardsConfiguration;
        private IExplosionService _explosionService;
        private Vector3 _shellScale;
        private NetworkIdentity _seated;
        private double _nextPushAt;

        private PoiFakeCardsDomeCover Cover =>
            new(_isClosed, _changedAt, _poiFakeCardsConfiguration.DomeSeconds);

        [Inject]
        private void InjectDependencies(PoiFakeCardsConfiguration poiFakeCardsConfiguration, IExplosionService explosionService) {
            _poiFakeCardsConfiguration = poiFakeCardsConfiguration;
            _explosionService = explosionService;
        }

        private void Awake() =>
            _shellScale = _shell.localScale;

        private void Update() {
            if (NetworkClient.active == false && NetworkServer.active == false)
                return;

            double now = NetworkTime.time;
            if (isServer && _isClosed)
                ServerKeepOut(now);
            ShowCover(now);
        }

        // Closes over the telescope island and pushes out everyone but the seated player.
        [Server]
        public void ServerClose(NetworkIdentity seated) {
            _seated = seated;
            _isClosed = true;
            _changedAt = NetworkTime.time;
            _nextPushAt = _changedAt;
        }

        [Server]
        public void ServerOpen() {
            _seated = null;
            _isClosed = false;
            _isSolid = false;
            _changedAt = NetworkTime.time;
        }

        private void ServerKeepOut(double now) {
            bool isPushTime = now >= _nextPushAt;
            bool hasIntruder = false;
            foreach (NetworkConnectionToClient connection in NetworkServer.connections.Values) {
                NetworkIdentity player = connection.identity;
                if (IsIntruder(player) == false)
                    continue;

                hasIntruder = true;
                if (isPushTime)
                    Push(player.transform.position);
            }

            if (isPushTime && hasIntruder)
                _nextPushAt = now + _poiFakeCardsConfiguration.DomePushRepeatSeconds;
            _isSolid = hasIntruder == false && Cover.IsFullyClosed(now);
        }

        private bool IsIntruder(NetworkIdentity player) =>
            player != null && player != _seated && IsAlive(player) && IsInside(player.transform.position);

        private bool IsInside(Vector3 position) {
            Vector3 offset = position - _center.position;
            float radius = _poiFakeCardsConfiguration.DomeKeepOutRadius;
            Vector2 across = new(offset.x, offset.z);
            return across.sqrMagnitude <= radius * radius && offset.y >= -radius && offset.y <= radius;
        }

        private void Push(Vector3 position) {
            Vector3 outward = Vector3.ProjectOnPlane(position - _center.position, Vector3.up);
            outward = outward.sqrMagnitude > Mathf.Epsilon ? outward.normalized : _center.forward;
            _explosionService.ServerExplode(position - outward * _poiFakeCardsConfiguration.DomePushOffset, _poiFakeCardsConfiguration.DomePushExplosion);
        }

        private void ShowCover(double now) {
            float fraction = Cover.Fraction(now);
            _shell.localScale = _shellScale * fraction;
            _shell.gameObject.SetActive(fraction > 0f);
            for (int i = 0; i < _shellColliders.Length; i++)
                _shellColliders[i].enabled = _isSolid;
        }

        private static bool IsAlive(NetworkIdentity player) =>
            player.TryGetComponent(out PlayerLifeBody body) && body.LifeState == PlayerLifeState.Alive;
    }
}
