using Features.MeteorModule.Scripts.View;
using Mirror;

namespace Features.MeteorModule.Scripts.Network {
    public sealed class MeteorNetworkChannel : IMeteorNetworkChannel {
        private readonly MeteorShowerView _meteorShowerView;

        public MeteorNetworkChannel(MeteorShowerView meteorShowerView) =>
            _meteorShowerView = meteorShowerView;

        public void RegisterForClient() {
            NetworkClient.ReplaceHandler<MeteorShowerMessage>(OnShower);
            NetworkClient.ReplaceHandler<MeteorLaunchMessage>(OnLaunch);
            NetworkClient.ReplaceHandler<MeteorEndMessage>(OnEnd);
        }

        private void OnShower(MeteorShowerMessage message) =>
            _meteorShowerView.Show(message.ShowerId, message.Count, message.TrailIndex);

        private void OnLaunch(MeteorLaunchMessage message) =>
            _meteorShowerView.Launch(message.ShowerId, message.Index, message.Meteor);

        private void OnEnd(MeteorEndMessage message) =>
            _meteorShowerView.End(message.ShowerId, message.Index, message.Point);
    }
}
