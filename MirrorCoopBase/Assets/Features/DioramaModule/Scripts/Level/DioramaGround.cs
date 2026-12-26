using System;
using UnityEngine;

namespace Features.DioramaModule.Level {
    // The level's shape across the moat, in the level's axes, metres: the near bank, the moat, the far bank.
    [Serializable]
    public struct DioramaGround {
        public float MoatStart;
        public float MoatEnd;
        public float FarEnd;
        public float HalfDepth;
        public float MoatFloor;
        public float FarBank;

        // The nearest spot where the crate may be dropped: whole in the moat or whole on the far bank, never across the
        // edge, never on the near bank, where players come in.
        public Vector2 Fit(Vector2 spot, Vector2 halfSize) {
            bool isInMoat = spot.x < MoatEnd;
            float min = (isInMoat ? MoatStart : MoatEnd) + halfSize.x;
            float max = (isInMoat ? MoatEnd : FarEnd) - halfSize.x;
            float depth = HalfDepth - halfSize.y;
            return new Vector2(Mathf.Clamp(spot.x, min, max), Mathf.Clamp(spot.y, -depth, depth));
        }

        // Where a crate at this height may go now on its way to the spot: lower than the far bank, it stays in the moat, so
        // it rises first and never goes through the bank's side.
        public Vector2 Pass(Vector2 spot, Vector2 halfSize, float height) =>
            height >= FarBank ? spot : new Vector2(Mathf.Min(spot.x, MoatEnd - halfSize.x), spot.y);

        // What the crate stands on at a fitted spot.
        public float RestHeight(Vector2 spot) =>
            spot.x < MoatEnd ? MoatFloor : FarBank;

        public bool IsInMoat(Vector2 spot) =>
            spot.x < MoatEnd;
    }
}
