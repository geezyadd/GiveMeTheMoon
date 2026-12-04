using UnityEngine;

namespace Features.ExplosionModule.Contracts {
    // A receiver too long to be reached by its centre alone (a tentacle): next to IExplosionReceiver, the wave measures
    // to its point nearest the explosion instead, so a blast at its far end reaches it too, at that distance.
    public interface IExplosionReachPoint {
        public Vector3 NearestPointTo(Vector3 center);
    }
}
