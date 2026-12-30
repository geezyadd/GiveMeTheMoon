using UnityEngine;

namespace Features.GameCoreModule.Contracts {
    // A running map that takes new players at any moment, and where the next one appears.
    public interface IMapJoinPlace {
        public Pose TakeJoinPose();
    }
}
