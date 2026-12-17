using UnityEngine;

namespace Features.CameraModule.Contracts {
    // A one-way jolt of the local view: it turns by the given degrees (pitch, yaw, roll; positive pitch looks down)
    // quickly, then eases back over the given seconds. All kicks add up; the player's camera shake setting scales them.
    public interface ICameraKickService {
        public void AddKick(Vector3 eulerDegrees, float seconds);
    }
}
