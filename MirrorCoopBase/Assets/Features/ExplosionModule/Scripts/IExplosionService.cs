using Features.ExplosionModule.Configuration;
using UnityEngine;

namespace Features.ExplosionModule {
    // Sets off explosions. Server only: the explosion goes to every peer, and each runs its wave from the centre.
    public interface IExplosionService {
        // showsEffect off: the peers run only the wave; whatever set it off shows the effect by itself (a projectile).
        // ownerNetId: the net id of whoever fired what went off; 0 when nobody did (a mine).
        public void ServerExplode(Vector3 center, ExplosionPreset preset, bool showsEffect = true, uint ownerNetId = 0);

        // On the server, once an explosion went off: for whoever does more there than the wave (the binding bomb's grip).
        // The last value is the owner's net id.
        public event System.Action<Vector3, ExplosionPreset, uint> ServerExploded;
    }
}
