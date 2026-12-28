using System.Collections.Generic;
using Features.DiveModule;
using UnityEngine;
using UnityEngine.Rendering;

namespace Features.AbilityModule {
    // Lights up whole rocks in the ability's colour by drawing them once more over themselves.
    public sealed class AbilityAimGlow {
        private readonly struct Part {
            public Part(MeshRenderer renderer, Mesh mesh) {
                Renderer = renderer;
                Mesh = mesh;
            }

            public MeshRenderer Renderer { get; }
            public Mesh Mesh { get; }
        }

        private readonly List<Part> _parts = new();
        private readonly List<MeshRenderer> _renderers = new();

        public void SetRocks(IReadOnlyList<DiveAsteroidHealth> rocks) {
            _parts.Clear();
            for (int i = 0; i < rocks.Count; i++) {
                rocks[i].GetComponentsInChildren(_renderers);
                for (int k = 0; k < _renderers.Count; k++) {
                    MeshRenderer renderer = _renderers[k];
                    if (IsSolid(renderer) && renderer.TryGetComponent(out MeshFilter filter) && filter.sharedMesh != null)
                        _parts.Add(new Part(renderer, filter.sharedMesh));
                }
            }
        }

        public void Draw(Material material, MaterialPropertyBlock properties) {
            RenderParams parameters = new(material) { matProps = properties, shadowCastingMode = ShadowCastingMode.Off };
            for (int i = 0; i < _parts.Count; i++) {
                Part part = _parts[i];
                // Only the level of detail that is on the screen now; a rock may break while it is aimed at.
                if (part.Renderer == null || part.Renderer.enabled == false || part.Renderer.isVisible == false)
                    continue;

                for (int k = 0; k < part.Mesh.subMeshCount; k++)
                    Graphics.RenderMesh(parameters, part.Mesh, k, part.Renderer.localToWorldMatrix);
            }
        }

        // The light shafts out of a rock are not lit.
        private static bool IsSolid(MeshRenderer renderer) =>
            renderer.sharedMaterial != null && renderer.sharedMaterial.renderQueue < (int)RenderQueue.Transparent;
    }
}
