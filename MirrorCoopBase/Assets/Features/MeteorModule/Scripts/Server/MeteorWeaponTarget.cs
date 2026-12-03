using Features.MeteorModule.Scripts.Core;
using Features.WeaponModule.Contracts;
using Mirror;

namespace Features.MeteorModule.Scripts.Server {
    // Server: the meteor a reported weapon hit names. One instance serves every meteor: the hit path aims it and uses
    // it within the same call. A meteor that runs out of health is shot down and breaks on every peer.
    public sealed class MeteorWeaponTarget : IWeaponTarget {
        private readonly MeteorShowerServer _meteorShowerServer;
        private int _showerId;
        private int _index;

        public bool IsAlive => _meteorShowerServer.TryGetFlying(_showerId, _index, NetworkTime.time, out _);

        public MeteorWeaponTarget(MeteorShowerServer meteorShowerServer) =>
            _meteorShowerServer = meteorShowerServer;

        public void AimAt(int showerId, int index) {
            _showerId = showerId;
            _index = index;
        }

        public void ServerReceiveHit(in WeaponHit hit) {
            double now = NetworkTime.time;
            if (!_meteorShowerServer.TryGetFlying(_showerId, _index, now, out MeteorShower shower) || !shower.TakeDamage(_index, hit.Damage))
                return;

            _meteorShowerServer.End(shower, _index, shower.Meteors[_index].PositionAt(now));
        }
    }
}
