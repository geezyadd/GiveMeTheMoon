using UnityEngine;

namespace Features.PlaneModule.Yellow {
    // One flight, as it goes over the network: when it began and the points its way bends after.
    public struct YellowPlanePass {
        public double StartTime;
        // Null: it has not flown yet.
        public Vector3[] Points;
        // The last so many points are a circle it flies until it gets another pass; 0: it ends with its way.
        public int CirclePoints;
        // How far it had flown before this pass: its rocking goes on evenly.
        public float FlownBefore;

        public bool IsOn => Points != null && Points.Length >= YellowPlaneRoute.FewestPoints;
    }
}
