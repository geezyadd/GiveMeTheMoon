using UnityEngine;

namespace Features.CameraModule.Scripts.Models {
    // A world rotation laid over the local player's view: standing on a rock's side the look's level frame turns with
    // the player, so the rock stays under the feet on screen. None by default. Local.
    public sealed class CameraTiltModel {
        public Quaternion Tilt { get; set; } = Quaternion.identity;
    }
}
