using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Features.DiveModule {
    // Draws every crystal in the space, flying and hanging, by GPU instancing with the meshes and the material of the crystal
    // prefabs: hundreds of them are a few dozen draws. A draw has one glow, so a crystal gets the nearest of some steps of it.
    public sealed class DiveCrystalDrawer {
        // Unity takes 1023 matrices at most, and an instance may use two (its own and the inverse).
        private const int MOST_PER_DRAW = 500;
        // So many steps of the glow that the jump from one to the next is not seen.
        private const int GLOW_STEPS = 16;
        private static readonly int EMISSION_COLOR = Shader.PropertyToID("_EmissionColor");
        // What is out of view is left out before drawing.
        private static readonly Bounds EVERYWHERE = new(Vector3.zero, Vector3.one * 100000f);

        private sealed class Look {
            public Mesh Mesh;
            // Of the mesh in its prefab.
            public Matrix4x4 Place;
            public RenderParams[] Settings;
            public List<Matrix4x4>[] Crystals;
        }

        private readonly List<Look> _looks = new();
        private readonly Dictionary<DiveCrystalFlight, int> _indices = new();
        private readonly DiveAsteroidFieldConfiguration _configuration;
        private readonly Matrix4x4[] _drawn = new Matrix4x4[MOST_PER_DRAW];

        public DiveCrystalDrawer(DiveAsteroidFieldConfiguration configuration) =>
            _configuration = configuration;

        // Crystals drawn in the last frame.
        public int DrawnCount { get; private set; }

        // Asked once for a prefab; Add takes it.
        public int LookOf(DiveCrystalFlight prefab) {
            if (_indices.TryGetValue(prefab, out int index))
                return index;

            _looks.Add(MakeLook(prefab));
            _indices.Add(prefab, _looks.Count - 1);
            return _looks.Count - 1;
        }

        // For this frame. Glow: 0 is the crystal's own, 1 the brightest.
        public void Add(int look, Vector3 position, Quaternion rotation, Vector3 scale, float glow) {
            Look drawn = _looks[look];
            drawn.Crystals[StepOf(glow)].Add(Matrix4x4.TRS(position, rotation, scale) * drawn.Place);
        }

        // All that were added since the last time.
        public void Draw() {
            DrawnCount = 0;
            foreach (Look look in _looks)
                for (int step = 0; step <= GLOW_STEPS; step++)
                    Draw(look, look.Crystals[step], look.Settings[step]);
        }

        public static int StepOf(float glow) =>
            Mathf.RoundToInt(Mathf.Clamp01(glow) * GLOW_STEPS);

        private void Draw(Look look, List<Matrix4x4> places, in RenderParams settings) {
            for (int first = 0; first < places.Count; first += MOST_PER_DRAW) {
                int count = Mathf.Min(MOST_PER_DRAW, places.Count - first);
                places.CopyTo(first, _drawn, 0, count);
                Graphics.RenderMeshInstanced(settings, look.Mesh, 0, _drawn, count);
            }

            DrawnCount += places.Count;
            places.Clear();
        }

        private Look MakeLook(DiveCrystalFlight prefab) {
            Renderer renderer = prefab.Renderer;
            var look = new Look {
                Mesh = renderer.GetComponent<MeshFilter>().sharedMesh,
                Place = prefab.transform.worldToLocalMatrix * renderer.transform.localToWorldMatrix,
                Settings = new RenderParams[GLOW_STEPS + 1],
                Crystals = new List<Matrix4x4>[GLOW_STEPS + 1]
            };
            for (int step = 0; step <= GLOW_STEPS; step++) {
                look.Crystals[step] = new List<Matrix4x4>();
                look.Settings[step] = SettingsOf(renderer, (float)step / GLOW_STEPS);
            }

            return look;
        }

        private RenderParams SettingsOf(Renderer renderer, float glow) {
            Material material = renderer.sharedMaterial;
            var block = new MaterialPropertyBlock();
            // Set as a vector: SetColor would convert the HDR colour from gamma once more.
            block.SetVector(EMISSION_COLOR,
                material.GetColor(EMISSION_COLOR) * Mathf.Lerp(1f, _configuration.CrystalGlowPeak, glow));
            return new RenderParams(material) {
                matProps = block,
                layer = renderer.gameObject.layer,
                renderingLayerMask = renderer.renderingLayerMask,
                shadowCastingMode = ShadowCastingMode.Off,
                receiveShadows = renderer.receiveShadows,
                worldBounds = EVERYWHERE
            };
        }
    }
}
