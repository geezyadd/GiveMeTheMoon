using System.Collections.Generic;
using Features.DiveModule.Veins;
using UnityEngine;
using UnityEngine.Rendering;

namespace Features.DiveModule.FarRocks {
    // Reads how an untouched rock looks off its prefab: the meshes of its LODGroup in the materials the rock's own
    // scripts would put on it, its veins included.
    public sealed class DiveFarRockLookBuilder {
        // The rocks are drawn for the camera's view already sorted out, so the bounds only have to hold them all.
        private static readonly Bounds EVERYWHERE = new(Vector3.zero, Vector3.one * 100000f);

        private readonly DiveRockMaterials _materials;
        private readonly DiveAsteroidFieldConfiguration _configuration;
        private readonly DiveRockVeinConfiguration _veinConfiguration;

        public DiveFarRockLookBuilder(DiveRockMaterials materials, DiveAsteroidFieldConfiguration configuration,
            DiveRockVeinConfiguration veinConfiguration) {
            _materials = materials;
            _configuration = configuration;
            _veinConfiguration = veinConfiguration;
        }

        public DiveFarRockLook Build(DiveAsteroid prefab, in DiveAsteroidSizeClass sizeClass, int veinVariant) {
            LOD[] lods = prefab.GetComponent<LODGroup>().GetLODs();
            var leastHeights = new float[lods.Length];
            var parts = new DiveFarRockPart[lods.Length][];
            for (int i = 0; i < lods.Length; i++) {
                leastHeights[i] = lods[i].screenRelativeTransitionHeight;
                parts[i] = PartsOf(prefab, lods[i], sizeClass, veinVariant);
            }

            return new DiveFarRockLook(leastHeights, parts);
        }

        private DiveFarRockPart[] PartsOf(DiveAsteroid prefab, in LOD lod, in DiveAsteroidSizeClass sizeClass,
            int veinVariant) {
            var health = prefab.GetComponent<DiveAsteroidHealth>();
            var veins = prefab.GetComponent<DiveRockVeins>();
            var parts = new List<DiveFarRockPart>();
            var spots = new List<Vector3>();
            if (veins != null)
                veins.PickSpots(sizeClass, veinVariant, spots);
            foreach (Renderer renderer in lod.renderers) {
                // The cracks have no mesh until the rock is hit.
                if (renderer == null || renderer.TryGetComponent(out MeshFilter filter) == false || filter.sharedMesh == null)
                    continue;

                if (renderer.enabled == false)
                    continue;

                Material material = veins != null && veins.IsLight(renderer)
                    ? DiveRockVeinLight.UntouchedMaterialOf(renderer, spots, _materials, _veinConfiguration)
                    : health.UntouchedMaterialOf(renderer, sizeClass, _materials, _configuration);
                var settings = new RenderParams(material) {
                    layer = renderer.gameObject.layer,
                    renderingLayerMask = renderer.renderingLayerMask,
                    receiveShadows = renderer.receiveShadows,
                    // The shadows end long before a rock is far.
                    shadowCastingMode = ShadowCastingMode.Off,
                    worldBounds = EVERYWHERE
                };
                Matrix4x4 place = prefab.transform.worldToLocalMatrix * renderer.transform.localToWorldMatrix;
                parts.Add(new DiveFarRockPart(filter.sharedMesh, place, settings));
            }

            return parts.ToArray();
        }
    }
}
