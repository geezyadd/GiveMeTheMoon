using System.Collections.Generic;
using Mirror;

namespace Features.WatcherModule.Server {
    // Server: the swarm that is out (one at a time): its watchers and whether it was called off (the card cancelled).
    // Not synced: clients see the watchers themselves.
    public sealed class WatcherSwarmModel {
        private readonly List<NetworkIdentity> _members = new();

        public IReadOnlyList<NetworkIdentity> Members => _members;
        public int Count => _members.Count;
        public bool IsRecalled { get; private set; }

        public void Begin() =>
            IsRecalled = false;

        public void Recall() =>
            IsRecalled = true;

        public void Add(NetworkIdentity watcher) {
            if (_members.Contains(watcher) == false)
                _members.Add(watcher);
        }

        public void Remove(NetworkIdentity watcher) =>
            _members.Remove(watcher);
    }
}
