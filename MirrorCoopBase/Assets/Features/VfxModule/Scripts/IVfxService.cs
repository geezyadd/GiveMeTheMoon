using UnityEngine;

namespace Features.VfxModule {
    // Plays visual effects on this peer, from pools: nothing here goes over the network.
    public interface IVfxService {
        // Makes the effect's pool now, so the first time it plays costs no more than the next ones.
        public void Prepare(VfxDefinition effect);

        // A free-standing effect at a point; scale 1 is the prefab's own size.
        public void Play(VfxDefinition effect, Vector3 position, Quaternion rotation, float scale = 1f);

        // An effect that follows a transform until its handle stops it or the transform is gone.
        public VfxHandle Attach(VfxDefinition effect, Transform target);

        // Every playing one of this effect is gone at once, with all its particles.
        public void StopAll(VfxDefinition effect);
    }
}
