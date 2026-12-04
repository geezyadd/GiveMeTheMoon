using UnityEngine;

namespace Features.TraderModule.Scripts.Core {
    // The ship has left the trader behind: the island lies behind the ship's heading and farther than the distance on
    // the ground plane. Ahead of the ship it stays however far it is, so a freshly placed island is never taken away.
    public sealed class TraderLeftBehindRule {
        public bool IsLeftBehind(Vector3 platformPosition, Vector3 shipPosition, Vector3 shipForward, float distance) {
            Vector3 offset = platformPosition - shipPosition;
            offset.y = 0f;
            bool isBehind = Vector3.Dot(offset, TraderHeading.Flatten(shipForward)) < 0f;
            return isBehind && offset.sqrMagnitude > distance * distance;
        }
    }
}
