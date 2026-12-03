using Features.WeaponModule.Contracts;

namespace Features.TentacleModule.Scripts.Server {
    // Server: the tentacle a reported weapon hit names. One instance serves every tentacle: the hit path aims it and
    // uses it within the same call.
    public sealed class TentacleWeaponTarget : IWeaponTarget {
        private readonly TentacleServer _tentacleServer;
        private int _id;

        public bool IsAlive => _tentacleServer.TryGet(_id, out _);

        public TentacleWeaponTarget(TentacleServer tentacleServer) =>
            _tentacleServer = tentacleServer;

        public void AimAt(int id) =>
            _id = id;

        public void ServerReceiveHit(in WeaponHit hit) =>
            _tentacleServer.Damage(_id, hit.Damage);
    }
}
