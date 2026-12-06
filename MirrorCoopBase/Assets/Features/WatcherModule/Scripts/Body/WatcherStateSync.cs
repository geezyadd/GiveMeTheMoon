using Features.WatcherModule.Core;
using Mirror;

namespace Features.WatcherModule.Body {
    // What every peer's animation needs from the server's brain: the activity and a count of its bites (each new bite
    // plays an attack clip). The position and facing come with the NetworkTransform.
    public sealed class WatcherStateSync : NetworkBehaviour {
        [SyncVar] private WatcherActivity _activity = WatcherActivity.Fly;
        [SyncVar] private int _biteCount;

        public WatcherActivity Activity => _activity;
        public int BiteCount => _biteCount;

        [Server]
        public void ServerSetActivity(WatcherActivity activity) =>
            _activity = activity;

        [Server]
        public void ServerBite() =>
            _biteCount++;
    }
}
