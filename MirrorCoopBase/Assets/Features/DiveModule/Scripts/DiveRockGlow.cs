using System.Collections.Generic;
using Features.DiveModule.Pooling;
using UnityEngine;

namespace Features.DiveModule {
    // How a rock glows as it nears breaking; DiveAsteroidHealth tells it the damage (0 whole, 1 broken) on every peer.
    public abstract class DiveRockGlow : MonoBehaviour, IDiveRockPart {
        public abstract void ResetToNew();

        public abstract void Show(float damage, DiveAsteroidFieldConfiguration configuration);

        // Where the rock was hit, for a glow that shows it by itself.
        public virtual void ShowHits(IReadOnlyList<DiveAsteroidCrack> cracks, float maxHealth) {
        }

        // The cracks jumped: the light in them flares up and fades.
        public virtual void Flash() {
        }

        // What the renderer wears on a rock nothing hit yet; asked of the prefab too.
        public virtual Material UntouchedMaterialOf(Renderer renderer, DiveRockMaterials materials,
            DiveAsteroidFieldConfiguration configuration) =>
            renderer.sharedMaterial;
    }
}
