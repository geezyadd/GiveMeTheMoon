using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace Features.DiveModule.FarRocks {
    // Puts the places of the rocks of each group next to each other, the way the GPU takes them.
    [BurstCompile]
    public struct DiveFarRockGatherJob : IJob {
        public int Count;
        public float Shown;
        [ReadOnly] public NativeArray<int> Groups;
        [ReadOnly] public NativeArray<Matrix4x4> Places;
        // Of each group: where its places begin and how many there are.
        public NativeArray<int2> Ranges;
        [WriteOnly] public NativeArray<Matrix4x4> Gathered;

        public void Execute() {
            for (int group = 0; group < Ranges.Length; group++)
                Ranges[group] = int2.zero;
            for (int slot = 0; slot < Count; slot++)
                if (Groups[slot] != DiveFarRockSortJob.NO_GROUP)
                    Ranges[Groups[slot]] += new int2(0, 1);

            int first = 0;
            for (int group = 0; group < Ranges.Length; group++) {
                int count = Ranges[group].y;
                Ranges[group] = new int2(first, 0);
                first += count;
            }

            Matrix4x4 shrink = Matrix4x4.Scale(new Vector3(Shown, Shown, Shown));
            for (int slot = 0; slot < Count; slot++) {
                int group = Groups[slot];
                if (group == DiveFarRockSortJob.NO_GROUP)
                    continue;

                int2 range = Ranges[group];
                Gathered[range.x + range.y] = Shown < 1f ? Places[slot] * shrink : Places[slot];
                Ranges[group] = range + new int2(0, 1);
            }
        }
    }
}
