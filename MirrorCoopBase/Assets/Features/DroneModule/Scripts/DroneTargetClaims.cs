using System.Collections.Generic;

namespace Features.DroneModule {
    // Which rock or crystal drop each drone is busy with, so two drones never go for the same one. Server only.
    public sealed class DroneTargetClaims {
        private readonly HashSet<object> _claimed = new();

        public bool IsClaimed(object target) =>
            _claimed.Contains(target);

        public void Claim(object target) =>
            _claimed.Add(target);

        public void Release(object target) {
            if (target != null)
                _claimed.Remove(target);
        }
    }
}
