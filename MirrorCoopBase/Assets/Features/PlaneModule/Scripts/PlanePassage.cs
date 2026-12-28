using UnityEngine;

namespace Features.PlaneModule {
    // Where the called plane meets the player. It always comes from below: right under a floating player, and with a floor
    // under them it climbs out ahead, from behind the floor's edge.
    public static class PlanePassage {
        private const float ClimbStep = 3f;
        private const float CheckStep = 0.1f;

        // The call with its passage chosen.
        public static PlaneRide Choose(PlaneRide call, LayerMask solid, PlaneBoardingSettings settings, float flightSpeed) {
            PlaneRide under = Under(call, settings);
            if (call.IsStanding == false && IsFree(under, solid, settings, flightSpeed))
                return under;

            for (float ahead = settings.ClimbNearest; ahead <= settings.ClimbFarthest; ahead += ClimbStep) {
                PlaneRide climb = Climb(call, settings, ahead);
                if (IsFree(climb, solid, settings, flightSpeed))
                    return climb;
            }

            return call.IsStanding ? Climb(call, settings, settings.ClimbFarthest * 0.5f) : under;
        }

        private static PlaneRide Under(PlaneRide call, PlaneBoardingSettings settings) {
            call.IsClimbing = false;
            call.PassOffset = call.Rotation * Vector3.down * settings.PassDistance;
            return call;
        }

        // On a level course, wherever the player looks up or down.
        private static PlaneRide Climb(PlaneRide call, PlaneBoardingSettings settings, float ahead) {
            call.IsClimbing = true;
            call.Rotation = Quaternion.Euler(0f, call.Rotation.eulerAngles.y, 0f);
            call.PassOffset = call.Rotation * Vector3.forward * ahead + Vector3.up * settings.ClimbHeight;
            return call;
        }

        // From where the player sees it come up to where they stand on it.
        private static bool IsFree(PlaneRide call, LayerMask solid, PlaneBoardingSettings settings, float flightSpeed) {
            PlaneApproach approach = new(call, settings, flightSpeed);
            for (float time = settings.ApproachSeconds * 0.5f; time <= settings.StandFrom; time += CheckStep)
                if (Physics.CheckSphere(approach.PoseAt(time).position, settings.ClearRadius, solid, QueryTriggerInteraction.Ignore))
                    return false;

            return true;
        }
    }
}
