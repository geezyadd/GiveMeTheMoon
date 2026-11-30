using UnityEngine;

namespace Features.ConstellationSearchModule.Scripts.Core {
    // Where a painted direction of the sky is as the sky is turned now (the same turn as ConstellationSkyYawModel).
    public static class ConstellationAimRule {
        public static Vector3 Turn(Vector3 paintedDirection, float skyYawDegrees) =>
            Quaternion.Euler(0f, skyYawDegrees, 0f) * paintedDirection;
    }
}
