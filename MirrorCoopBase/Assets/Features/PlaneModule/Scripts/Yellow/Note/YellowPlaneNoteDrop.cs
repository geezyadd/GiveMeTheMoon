using UnityEngine;

namespace Features.PlaneModule.Yellow.Note {
    // How the yellow plane has let the note go, as it goes over the network.
    public struct YellowPlaneNoteDrop {
        // Network time; 0: it has not.
        public double Time;
        public Vector3 From;

        public bool IsDropped => Time > 0d;
    }
}
