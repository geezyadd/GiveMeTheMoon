using UnityEngine;

namespace Features.PlaneModule.Yellow.Note {
    public enum YellowPlaneNotePhase {
        None = 0,
        // The plane has let it go: it flies to its place or hangs there.
        Dropped = 1,
        // Somebody of the crew has it.
        Taken = 2
    }

    // The note as it goes over the network.
    public struct YellowPlaneNoteState {
        public YellowPlaneNotePhase Phase;
        // Network time the phase began.
        public double Since;
        // Where the plane let it go.
        public Vector3 From;
        // The net id of who took it; 0: it was taken before this run was saved.
        public uint Taker;
    }
}
