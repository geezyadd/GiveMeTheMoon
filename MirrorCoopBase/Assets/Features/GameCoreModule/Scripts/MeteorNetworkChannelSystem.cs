using System;
using Features.MeteorModule.Scripts.Network;
using Game.Connection;
using Zenject;

namespace Features.GameCoreModule.Scripts {
    // Registers the meteor channel's client handlers whenever a client starts: Mirror clears client handlers when a
    // client stops.
    public sealed class MeteorNetworkChannelSystem : IInitializable, IDisposable {
        private readonly ConnectionNetworkEvents _connectionNetworkEvents;
        private readonly IMeteorNetworkChannel _meteorNetworkChannel;

        public MeteorNetworkChannelSystem(ConnectionNetworkEvents connectionNetworkEvents, IMeteorNetworkChannel meteorNetworkChannel) {
            _connectionNetworkEvents = connectionNetworkEvents;
            _meteorNetworkChannel = meteorNetworkChannel;
        }

        public void Initialize() =>
            _connectionNetworkEvents.ClientStarted += OnClientStarted;

        public void Dispose() =>
            _connectionNetworkEvents.ClientStarted -= OnClientStarted;

        private void OnClientStarted() =>
            _meteorNetworkChannel.RegisterForClient();
    }
}
