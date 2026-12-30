using Features.StarTelevisionModule.Search;
using Mirror;
using UnityEngine;

namespace Features.StarTelevisionModule.Television {
    // The television on the cartridge's island. Once every constellation is found the cartridge is on its screen, and as
    // soon as who found the last one has left the telescope and looks here, it comes through the glass by itself and falls
    // on the floor, where it can be taken.
    public sealed class StarTelevision : NetworkBehaviour {
        private const double NOT_OUT = -1d;

        [SerializeField] private StarSearch _search;
        [SerializeField] private StarCartridgeMotion _motion = new();
        [Tooltip("The last finder's view turns here and the static clears, before the cartridge starts, seconds.")]
        [SerializeField, Min(0f)] private float _waitSeconds = 1.2f;

        [SyncVar] private double _outSince = NOT_OUT;

        private float _waitedSeconds;

        public StarCartridgeMotion Motion => _motion;
        public bool IsCartridgeOnScreen => _search.IsDone;
        public bool IsComingOut => _outSince >= 0d;
        public float OutSeconds => IsComingOut ? (float)(NetworkTime.time - _outSince) : 0f;

        // From the find looked at until the cartridge lies on the floor.
        public bool IsShowFor(NetworkIdentity player) =>
            IsCartridgeOnScreen && player != null && player.netId == _search.LastFinder;

        private void Update() {
            if (isServer == false)
                return;

            if (IsComingOut)
                ServerEndOnceOut();
            else
                ServerWaitToStart();
        }

        private void ServerWaitToStart() {
            bool isWatched = IsCartridgeOnScreen && _search.IsAtTelescope(_search.LastFinder) == false;
            _waitedSeconds = isWatched ? _waitedSeconds + Time.deltaTime : 0f;
            if (isWatched && _waitedSeconds >= _waitSeconds)
                _outSince = NetworkTime.time;
        }

        private void ServerEndOnceOut() {
            if (OutSeconds < _motion.DurationSeconds)
                return;

            _outSince = NOT_OUT;
            _waitedSeconds = 0f;
            _search.ServerUnlockCartridge();
        }
    }
}
