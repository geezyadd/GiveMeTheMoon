using UnityEngine;

namespace Features.CutsceneModule {
    // What this peer sees at one moment of a cutscene.
    public readonly struct CutsceneFrame {
        public readonly Pose Camera;
        public readonly float FieldOfView;
        // 1 is the shot alone, 0 the player's own view; between them the camera glides back to the player.
        public readonly float Weight;
        // Where the player's body faces, and so where the view it gets back looks, degrees.
        public readonly float BodyYaw;
        public readonly float LookPitch;
        // The player's own look and facing are left as they were; BodyYaw and LookPitch say nothing.
        public readonly bool KeepsLook;

        public CutsceneFrame(Pose camera, float fieldOfView, float weight, float bodyYaw, float lookPitch) {
            Camera = camera;
            FieldOfView = fieldOfView;
            Weight = weight;
            BodyYaw = bodyYaw;
            LookPitch = lookPitch;
            KeepsLook = false;
        }

        // A shot that leaves from the player's own view and comes back to it.
        public CutsceneFrame(Pose camera, float fieldOfView, float weight) {
            Camera = camera;
            FieldOfView = fieldOfView;
            Weight = weight;
            BodyYaw = 0f;
            LookPitch = 0f;
            KeepsLook = true;
        }
    }
}
