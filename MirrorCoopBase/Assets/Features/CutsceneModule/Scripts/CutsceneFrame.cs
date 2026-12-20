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

        public CutsceneFrame(Pose camera, float fieldOfView, float weight, float bodyYaw, float lookPitch) {
            Camera = camera;
            FieldOfView = fieldOfView;
            Weight = weight;
            BodyYaw = bodyYaw;
            LookPitch = lookPitch;
        }
    }
}
