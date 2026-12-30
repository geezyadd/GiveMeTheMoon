using UnityEngine;

namespace Features.PlayerReplicaModule.Correction {
    // Turns the error between a copy and its target (target minus copy, in the platform's axes) into this physics
    // step's move. Horizontally a fixed share of the error goes each step, so the copy slides in without a visible
    // pull; while the owner presses no walk key the copy is left alone near the target and pulled only gently past
    // that, so a copy that ran a little past its stopped owner settles back unnoticed. Vertically nothing happens
    // inside the dead zone, the pull grows across it and is capped per step, so the network does not fight the copy's
    // own jumps and falls; when the copy is stuck (see GroundMismatchTimer) the dead zone is dropped. A very large
    // error snaps.
    public static class PositionCorrection {
        public static PositionCorrectionStep Compute(Vector3 error, bool ownerSteers, bool ignoreHeightTolerance, BodyCorrectionSettings settings) {
            if (error.magnitude > settings.TeleportDistance)
                return PositionCorrectionStep.Snap(error);

            Vector3 horizontal = ComputeHorizontalMove(new Vector3(error.x, 0f, error.z), ownerSteers, settings);
            float vertical = ComputeVerticalMove(error.y, ignoreHeightTolerance, settings);
            return PositionCorrectionStep.Move(horizontal + Vector3.up * vertical);
        }

        // A copy whose owner something carries (the drift, the rope): no floor and no jumps, so every axis is pulled by the
        // same share with no dead zone and no cap, and the snap distance grows with the speed: at 70 m/s three metres
        // are four hundredths of a second, which the pull closes unseen.
        public static PositionCorrectionStep ComputeCarried(Vector3 error, float ownerSpeed, BodyCorrectionSettings settings) =>
            error.magnitude > Mathf.Max(settings.TeleportDistance, ownerSpeed * settings.CarriedTeleportSeconds)
                ? PositionCorrectionStep.Snap(error)
                : PositionCorrectionStep.Move(error * settings.PullShare);

        private static Vector3 ComputeHorizontalMove(Vector3 horizontalError, bool ownerSteers, BodyCorrectionSettings settings) {
            if (ownerSteers)
                return horizontalError * settings.PullShare;

            if (horizontalError.magnitude <= settings.RestingTolerance)
                return Vector3.zero;

            return horizontalError * settings.RestingPullShare;
        }

        private static float ComputeVerticalMove(float verticalError, bool ignoreTolerance, BodyCorrectionSettings settings) {
            float distance = Mathf.Abs(verticalError);
            float strength = ignoreTolerance
                ? 1f
                : Mathf.InverseLerp(settings.HeightToleranceStart, settings.HeightToleranceFull, distance);

            // Never past the target: a small error is closed, not overshot.
            float move = Mathf.Min(distance, settings.HeightStepLimit) * strength;
            return Mathf.Sign(verticalError) * move;
        }
    }
}
