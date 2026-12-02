using UnityEngine;

namespace Features.PoiEyeModule.Core {
    // One laser shot of the eye, in the path's axes: chosen for a target, it leaves the eye after the flash and flies
    // straight at where the target is now until it reaches it; a target that is gone leaves its last place.
    public sealed class PoiEyeShot {
        public string TargetId { get; }
        public double FiresAt { get; }
        public Vector3 Bolt { get; private set; }
        public Vector3 TargetPlace { get; private set; }
        public bool HasLeft { get; private set; }

        public PoiEyeShot(string targetId, double firesAt, Vector3 from, Vector3 targetPlace) {
            TargetId = targetId;
            FiresAt = firesAt;
            Bolt = from;
            TargetPlace = targetPlace;
        }

        public void Follow(Vector3 targetPlace) =>
            TargetPlace = targetPlace;

        // True when the bolt reached the target on this step.
        public bool Fly(double now, float speed, float deltaSeconds) {
            if (now < FiresAt)
                return false;

            HasLeft = true;
            Bolt = Vector3.MoveTowards(Bolt, TargetPlace, speed * deltaSeconds);
            return Bolt == TargetPlace;
        }
    }
}
