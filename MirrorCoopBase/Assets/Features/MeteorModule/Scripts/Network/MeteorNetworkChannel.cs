using Features.MeteorModule.Scripts.View;
using Mirror;

namespace Features.MeteorModule.Scripts.Network {
    public sealed class MeteorNetworkChannel : IMeteorNetworkChannel {
        private readonly MeteorShowerView _meteorShowerView;

        public MeteorNetworkChannel(MeteorShowerView meteorShowerView) =>
            _meteorShowerView = meteorShowerView;

        public void RegisterForClient() {
            NetworkClient.ReplaceHandler<MeteorShowerMessage>(OnShower);
            NetworkClient.ReplaceHandler<MeteorEndMessage>(OnEnd);
        }

        private void OnShower(MeteorShowerMessage message) =>
            _meteorShowerView.Show(message.ShowerId, message.Direction, message.WarningTime, message.Meteors);

        private void OnEnd(MeteorEndMessage message) =>
            _meteorShowerView.End(message.ShowerId, message.Index, message.Point);
    }
}
