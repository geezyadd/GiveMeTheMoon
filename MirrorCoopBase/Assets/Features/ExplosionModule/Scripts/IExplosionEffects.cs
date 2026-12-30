using Features.ExplosionModule.Configuration;
using UnityEngine;

namespace Features.ExplosionModule {
    // What an explosion looks and feels like on this peer: its effect, its sound and its screen shake. Local, never over the
    // network: each peer plays it where it sees the explosion go off.
    public interface IExplosionEffects {
        public void Play(Vector3 center, ExplosionPreset preset);

        // On a surface that faces up: the preset's effect stands along it (a blast on a planet).
        public void PlayOnSurface(Vector3 center, Vector3 up, ExplosionPreset preset);
    }
}
