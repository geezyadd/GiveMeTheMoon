using UnityEngine;

namespace Features.ConstellationModule.Scripts.Core {
    // A built chart: two textures of the same size laid one over the other (the lines, and the stars, so
    // the stars can pulse on their own) and the tangent of half their side's view angle (a camera whose vertical half
    // view angle has this tangent sees the chart's side fill the screen's height).
    public readonly struct ConstellationChart {
        public Texture2D Lines { get; }
        public Texture2D Stars { get; }
        public float HalfSideTangent { get; }

        public ConstellationChart(Texture2D lines, Texture2D stars, float halfSideTangent) {
            Lines = lines;
            Stars = stars;
            HalfSideTangent = halfSideTangent;
        }
    }
}
