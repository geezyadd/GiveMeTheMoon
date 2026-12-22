using System.Collections.Generic;
using UnityEngine;

namespace Features.DiveModule.FarRocks {
    // One kind of far rock (its prefab, its colours, where its veins are): the meshes of each of its LODs, and the rocks
    // of the kind to draw this frame. All rocks of a kind at one LOD are drawn in one go by the GPU.
    public sealed class DiveFarRockLook {
        // Unity takes 1023 matrices at most, and an instance may use two (its own and the inverse).
        private const int MOST_PER_DRAW = 500;

        private readonly float[] _leastHeights;
        private readonly DiveFarRockPart[][] _parts;
        private readonly List<Matrix4x4>[] _waiting;
        private readonly Matrix4x4[] _drawn = new Matrix4x4[MOST_PER_DRAW];

        public DiveFarRockLook(float[] leastHeights, DiveFarRockPart[][] parts) {
            _leastHeights = leastHeights;
            _parts = parts;
            _waiting = new List<Matrix4x4>[parts.Length];
            for (int i = 0; i < parts.Length; i++)
                _waiting[i] = new List<Matrix4x4>();
        }

        // height: the rock's on the screen, a share of the screen's.
        public void Add(in Matrix4x4 place, float height) {
            int lod = DiveFarRockLodRule.LodAt(height, _leastHeights);
            if (lod != DiveFarRockLodRule.NOT_SEEN && _parts[lod].Length > 0)
                _waiting[lod].Add(place);
        }

        public void Draw() {
            for (int lod = 0; lod < _parts.Length; lod++) {
                if (_waiting[lod].Count == 0)
                    continue;

                foreach (DiveFarRockPart part in _parts[lod])
                    Draw(part, _waiting[lod]);
                _waiting[lod].Clear();
            }
        }

        private void Draw(in DiveFarRockPart part, List<Matrix4x4> places) {
            for (int first = 0; first < places.Count; first += MOST_PER_DRAW) {
                int count = Mathf.Min(MOST_PER_DRAW, places.Count - first);
                places.CopyTo(first, _drawn, 0, count);
                if (part.IsPlaced)
                    for (int i = 0; i < count; i++)
                        _drawn[i] *= part.Place;
                Graphics.RenderMeshInstanced(part.Settings, part.Mesh, 0, _drawn, count);
            }
        }
    }
}
