using UnityEngine;

namespace Features.PlaneModule.Yellow {
    // One flight, as it goes over the network: when it began and the points its way bends after.
    public struct YellowPlanePass {
        public double StartTime;
        // Null: it has not flown yet.
        public Vector3[] Points;
        // The last so many points are a circle it flies until it gets another pass; 0: it ends with its way.
        public int CirclePoints;
        public YellowPlanePace Pace;
        // It is gone this far on its way, metres; 0: at its end.
        public float GoneAt;
        // How long it had flown before this pass, seconds: its rocking goes on evenly.
        public float SecondsBefore;
        // Only to be seen: no rope hooks it.
        public bool IsIntro;

        public bool IsOn => Points != null && Points.Length >= YellowPlaneRoute.FewestPoints;
    }
}
