using UnityEngine;

namespace Features.ShipModule.Scripts.Throttle {
    // The handle goes the way the mouse drags it as the player sees it on the deck: away from the player is the mouse
    // up, toward the player is down, to a side is that side. At an angle both directions share the pull, so it changes
    // smoothly all the way round the lever.
    public sealed class ShipThrottlePullRule : IShipThrottlePullRule {
        private const float MIN_SQR_LENGTH = 0.0001f;

        public float Pull(Vector2 look, Vector3 handleForward, Vector3 viewForward, Vector3 up) {
            Vector3 handle = Vector3.ProjectOnPlane(handleForward, up);
            Vector3 view = Vector3.ProjectOnPlane(viewForward, up);
            // Looking straight up or down has no direction on the deck: the mouse up is toward Full.
            if (handle.sqrMagnitude < MIN_SQR_LENGTH || view.sqrMagnitude < MIN_SQR_LENGTH)
                return look.y;

            handle.Normalize();
            view.Normalize();
            Vector3 right = Vector3.Cross(up.normalized, view);
            return look.x * Vector3.Dot(handle, right) + look.y * Vector3.Dot(handle, view);
        }
    }
}
