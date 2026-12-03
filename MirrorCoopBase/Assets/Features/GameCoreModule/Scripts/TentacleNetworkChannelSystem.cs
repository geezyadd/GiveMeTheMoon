using System;
using Features.TentacleModule.Scripts.Network;
using Game.Connection;
using Zenject;

namespace Features.GameCoreModule.Scripts {
    // Registers the tentacle channel's client handlers whenever a client starts: Mirror clears client handlers when a
    // client stops.
    public sealed class TentacleNetworkChannelSystem : IInitializable, IDisposable {
        private readonly ConnectionNetworkEvents _connectionNetworkEvents;
        private readonly ITentacleNetworkChannel _tentacleNetworkChannel;

        public TentacleNetworkChannelSystem(ConnectionNetworkEvents connectionNetworkEvents, ITentacleNetworkChannel tentacleNetworkChannel) {
            _connectionNetworkEvents = connectionNetworkEvents;
            _tentacleNetworkChannel = tentacleNetworkChannel;
        }

        public void Initialize() =>
            _connectionNetworkEvents.ClientStarted += OnClientStarted;

        public void Dispose() =>
            _connectionNetworkEvents.ClientStarted -= OnClientStarted;

        private void OnClientStarted() =>
            _tentacleNetworkChannel.RegisterForClient();
    }
}
