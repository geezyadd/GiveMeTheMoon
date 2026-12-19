using UnityEngine;

namespace Features.CameraModule.Scripts.Models {
    // A scripted shot of this peer (the dive's opening): while IsActive, the output camera stands on Position / Rotation
    // with FieldOfView, as far as Weight says; below 1 it is on its way to the player's own view, so a shot can hand over
    // to play without a cut. The player's look is held at LookYaw / LookPitch (local to the body) meanwhile. The
    // explosions' screen shake still goes on top.
    public sealed class CinematicCameraModel {
        public bool IsActive { get; set; }
        public float Weight { get; set; } = 1f;
        public Vector3 Position { get; set; }
        public Quaternion Rotation { get; set; } = Quaternion.identity;
        public float FieldOfView { get; set; } = 60f;
        public float LookYaw { get; set; }
        public float LookPitch { get; set; }
    }
}
