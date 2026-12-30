using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Features.DiveModule.FarRocks {
    // Which group (a look's LOD) each far rock is drawn with this frame, or none: it is out of view or too small.
    [BurstCompile]
    public struct DiveFarRockSortJob : IJobParallelFor {
        public const int NO_GROUP = -1;

        // xyz the place, w the size; 0: the slot is empty.
        [ReadOnly] public NativeArray<float4> Rocks;
        [ReadOnly] public NativeArray<int> Looks;
        // Of each look: its first group and how many it has.
        [ReadOnly] public NativeArray<int2> LookGroups;
        [ReadOnly] public NativeArray<float> LeastHeights;
        public DiveFarRockView View;
        [WriteOnly] public NativeArray<int> Groups;

        public void Execute(int slot) =>
            Groups[slot] = GroupOf(Rocks[slot], Looks[slot]);

        private int GroupOf(float4 rock, int look) {
            if (rock.w <= 0f)
                return NO_GROUP;

            float distance = math.max(math.distance(rock.xyz, View.Eye), 0.01f);
            if (View.Has(rock.xyz, rock.w + distance * View.Margin) == false)
                return NO_GROUP;

            int2 groups = LookGroups[look];
            int lod = DiveFarRockLodRule.LodAt(rock.w * View.Shown * View.ScreenShare / distance, LeastHeights, groups.x, groups.y);
            return lod == DiveFarRockLodRule.NOT_SEEN ? NO_GROUP : groups.x + lod;
        }
    }
}
