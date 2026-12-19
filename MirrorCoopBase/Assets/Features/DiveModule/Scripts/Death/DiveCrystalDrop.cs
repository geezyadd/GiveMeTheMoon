using UnityEngine;

namespace Features.DiveModule.Death {
    // The crystals one player left where they died.
    public struct DiveCrystalDrop {
        public int Id;
        public Vector3 Point;
        public int Count;
        public long Worth;
    }
}
