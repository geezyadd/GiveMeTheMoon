using Features.TentacleModule.Scripts.View;
using Mirror;

namespace Features.TentacleModule.Scripts.Network {
    public sealed class TentacleNetworkChannel : ITentacleNetworkChannel {
        private readonly TentacleShowSystem _tentacleShowSystem;

        public TentacleNetworkChannel(TentacleShowSystem tentacleShowSystem) =>
            _tentacleShowSystem = tentacleShowSystem;

        public void RegisterForClient() {
            NetworkClient.ReplaceHandler<TentacleSpawnMessage>(OnSpawn);
            NetworkClient.ReplaceHandler<TentacleGrabberSpawnMessage>(OnGrabberSpawn);
            NetworkClient.ReplaceHandler<TentacleJerkMessage>(OnJerk);
            NetworkClient.ReplaceHandler<TentacleEndMessage>(OnEnd);
        }

        private void OnSpawn(TentacleSpawnMessage message) =>
            _tentacleShowSystem.Show(message.Id, message.GripLocal, message.RootWorld, message.RootRotation);

        private void OnGrabberSpawn(TentacleGrabberSpawnMessage message) =>
            _tentacleShowSystem.ShowGrabber(message.Id, message.VictimNetId, message.RootWorld);

        private void OnJerk(TentacleJerkMessage message) =>
            _tentacleShowSystem.Jerk(message.Id);

        private void OnEnd(TentacleEndMessage message) =>
            _tentacleShowSystem.End(message.Id, message.IsKilled);
    }
}
