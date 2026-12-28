using UnityEngine;

namespace Features.DroneModule.Flight {
    // Moves a drone's body one step: it stops at whatever it touches and slides along it, never through.
    public static class DroneMotion {
        private const float SKIN = 0.03f;
        private const int SLIDES = 3;
        // The fastest something pushes a drone aside, m/s; faster than the pieces of a broken rock.
        private const float PUSHED_SPEED = 8f;

        // What has come into the drone pushes it aside.
        public static Vector3 GiveWay(DroneObstacles obstacles, Vector3 position, float radius, float deltaTime) {
            Vector3 wayOut = obstacles.WayOut(position, radius);
            if (wayOut == Vector3.zero || deltaTime <= 0f)
                return position;

            Vector3 pushed = Vector3.ClampMagnitude(wayOut / deltaTime, PUSHED_SPEED);
            return Move(obstacles, position, ref pushed, radius, deltaTime);
        }

        public static Vector3 Move(DroneObstacles obstacles, Vector3 position, ref Vector3 velocity, float radius, float deltaTime) {
            float left = deltaTime;
            for (int i = 0; i < SLIDES; i++) {
                float speed = velocity.magnitude;
                float length = speed * left;
                if (length < 0.0001f)
                    return position;

                Vector3 direction = velocity / speed;
                if (obstacles.TryTouch(position, direction, length + SKIN, radius, out float distance, out Vector3 normal) == false)
                    return position + direction * length;

                float free = Mathf.Clamp(distance - SKIN, 0f, length);
                position += direction * free;
                left -= free / speed;
                if (Vector3.Dot(velocity, normal) < 0f)
                    velocity = Vector3.ProjectOnPlane(velocity, normal);
            }

            return position;
        }
    }
}
