using Unity.Collections;
using Unity.Mathematics;

namespace Features.DiveModule.FarRocks {
    // What the camera sees, for sorting the far rocks.
    public struct DiveFarRockView {
        // Facing inward: xyz the normal, w the distance.
        [ReadOnly] public NativeArray<float4> Planes;
        public float3 Eye;
        // DiveFarRockLodRule.ScreenShare.
        public float ScreenShare;
        // How much of their size the rocks have grown to, 0 to 1.
        public float Shown;
        // The planes are taken before the camera's last move of the frame: a rock this far outside them is seen too, a share
        // of its distance.
        public float Margin;

        public bool Has(float3 point, float radius) {
            for (int i = 0; i < Planes.Length; i++)
                if (math.dot(Planes[i].xyz, point) + Planes[i].w < -radius)
                    return false;

            return true;
        }
    }
}
