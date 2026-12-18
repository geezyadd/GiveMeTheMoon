using System.Collections.Generic;
using UnityEngine;

namespace Features.CameraModule.Scripts {
    // How far along the line from the eye to the camera's place the camera may go before it comes within its radius of an
    // obstacle (a share of the line, 1 when nothing is in the way).
    public static class CameraObstacleReach {
        private const int STEPS = 24;
        private const int REFINE_STEPS = 6;

        public static float Share(Vector3 eye, Vector3 place, IReadOnlyList<Collider> obstacles, float radius) {
            float free = 0f;
            for (int i = 1; i <= STEPS; i++) {
                float share = (float)i / STEPS;
                if (IsFree(Vector3.Lerp(eye, place, share), obstacles, radius) == false)
                    return Refine(eye, place, obstacles, radius, free, share);

                free = share;
            }

            return 1f;
        }

        private static float Refine(Vector3 eye, Vector3 place, IReadOnlyList<Collider> obstacles, float radius,
            float free, float blocked) {
            for (int i = 0; i < REFINE_STEPS; i++) {
                float middle = (free + blocked) * 0.5f;
                if (IsFree(Vector3.Lerp(eye, place, middle), obstacles, radius))
                    free = middle;
                else
                    blocked = middle;
            }

            return free;
        }

        private static bool IsFree(Vector3 point, IReadOnlyList<Collider> obstacles, float radius) {
            for (int i = 0; i < obstacles.Count; i++) {
                Collider obstacle = obstacles[i];
                if (obstacle == null || obstacle.enabled == false)
                    continue;

                Transform pose = obstacle.transform;
                Vector3 nearest = Physics.ClosestPoint(point, obstacle, pose.position, pose.rotation);
                if ((nearest - point).sqrMagnitude < radius * radius)
                    return false;
            }

            return true;
        }
    }
}
