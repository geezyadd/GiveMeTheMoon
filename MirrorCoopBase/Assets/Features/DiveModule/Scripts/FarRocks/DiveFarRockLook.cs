using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;

namespace Features.DiveModule.FarRocks {
    // One kind of far rock (its prefab, its colours, where its veins are): the meshes of each of its LODs. All rocks of a kind
    // at one LOD are drawn in one go by the GPU.
    public sealed class DiveFarRockLook {
        // Unity takes 1023 matrices at most, and an instance may use two (its own and the inverse).
        private const int MOST_PER_DRAW = 500;

        private readonly DiveFarRockPart[][] _parts;
        private readonly Matrix4x4[] _drawn = new Matrix4x4[MOST_PER_DRAW];

        public DiveFarRockLook(float[] leastHeights, DiveFarRockPart[][] parts) {
            LeastHeights = leastHeights;
            _parts = parts;
        }

        // Of each LOD: how high on the screen the rock is at least, a share of the screen's height.
        public IReadOnlyList<float> LeastHeights { get; }

        // The rocks of this look and LOD are the count places from the first.
        public void Draw(int lod, NativeArray<Matrix4x4> places, int first, int count) {
            foreach (DiveFarRockPart part in _parts[lod])
                for (int done = 0; done < count; done += MOST_PER_DRAW)
                    Draw(part, places, first + done, Mathf.Min(MOST_PER_DRAW, count - done));
        }

        private void Draw(in DiveFarRockPart part, NativeArray<Matrix4x4> places, int first, int count) {
            if (part.IsPlaced == false) {
                Graphics.RenderMeshInstanced(part.Settings, part.Mesh, 0, places, count, first);
                return;
            }

            for (int i = 0; i < count; i++)
                _drawn[i] = places[first + i] * part.Place;
            Graphics.RenderMeshInstanced(part.Settings, part.Mesh, 0, _drawn, count);
        }
    }
}
