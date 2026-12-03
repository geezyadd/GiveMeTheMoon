using Features.PlayerLifeModule.Scripts;
using Features.PoiFakeCardsModule.Core;
using Features.TelescopeModule.Network;
using Mirror;
using UnityEngine;

namespace Features.PoiFakeCardsModule {
    // On the server: whoever sits at the riddle's telescope while a set runs is locked in (PoiFakeCardsLock) and the
    // dome closes over the island; the lock and the dome go when the riddle is solved, the seated player is gone (left,
    // died, thrown off) or gives up (a held button; then the set changes, with no fake). A dead locked player cannot get
    // up by themselves, so the server frees the seat for them.
    public sealed class PoiFakeCardsSeatLock : NetworkBehaviour {
        [SerializeField] private PoiFakeCards _riddle;
        [SerializeField] private PoiFakeCardsDome _dome;

        private readonly PoiFakeCardsLock _lock = new();

        private Telescope Telescope =>
            _riddle.Telescope;

        public override void OnStartServer() =>
            Telescope.OnServerGiveUpRequested += OnGiveUpRequested;

        public override void OnStopServer() =>
            Telescope.OnServerGiveUpRequested -= OnGiveUpRequested;

        private void Update() {
            if (isServer)
                ServerStep();
        }

        private void ServerStep() {
            if (Telescope.Observer != null && IsAlive(Telescope.Observer) == false)
                Telescope.ServerFree();

            NetworkIdentity observer = Telescope.Observer;
            PoiFakeCardsLockChange change = _lock.Step(observer != null ? observer.netId : PoiFakeCardsLock.NOBODY, _riddle.ServerRunningSet);
            if (change == PoiFakeCardsLockChange.Closed)
                Close(observer);
            else if (change == PoiFakeCardsLockChange.Opened)
                Open();
        }

        private void Close(NetworkIdentity observer) {
            Telescope.ServerSetLocked(true);
            _dome.ServerClose(observer);
        }

        private void Open() {
            Telescope.ServerSetLocked(false);
            _dome.ServerOpen();
        }

        private void OnGiveUpRequested() {
            NetworkIdentity observer = Telescope.Observer;
            if (observer == null || _lock.TryGiveUp(observer.netId) == false)
                return;

            Open();
            Telescope.ServerFree();
            _riddle.ServerGiveUp();
        }

        private static bool IsAlive(NetworkIdentity player) =>
            player.TryGetComponent(out PlayerLifeBody body) && body.LifeState == PlayerLifeState.Alive;
    }
}
