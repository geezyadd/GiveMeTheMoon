using UnityEngine;

namespace Features.DiveModule {
    // How a rock glows as it nears breaking; DiveAsteroidHealth tells it the damage (0 whole, 1 broken) on every peer.
    public abstract class DiveRockGlow : MonoBehaviour {
        public abstract void Show(float damage, DiveAsteroidFieldConfiguration configuration);

        // What the renderer wears on a rock nothing hit yet; asked of the prefab too.
        public virtual Material UntouchedMaterialOf(Renderer renderer, DiveRockMaterials materials,
            DiveAsteroidFieldConfiguration configuration) =>
            renderer.sharedMaterial;
    }
}
