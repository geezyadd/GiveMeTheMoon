using UnityEngine;

namespace Features.PlaneModule.Yellow {
    // A way the course has laid: the points it bends after, how it begins, and where and which way it flies at its end.
    public readonly struct YellowPlaneWay {
        public readonly Vector3[] Points;
        public readonly YellowPlaneStart Start;
        public readonly Vector3 EndPlace;
        public readonly Vector3 EndHeading;

        public YellowPlaneWay(Vector3[] points, YellowPlaneStart start, Vector3 endPlace, Vector3 endHeading) {
            Points = points;
            Start = start;
            EndPlace = endPlace;
            EndHeading = endHeading;
        }
    }
}
