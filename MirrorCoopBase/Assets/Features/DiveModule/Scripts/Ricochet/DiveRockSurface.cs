using UnityEngine;

namespace Features.DiveModule.Ricochet {
    // Where light flying between a rock and a point touches the rock: its surface on the side of that point.
    public static class DiveRockSurface {
        public static Vector3 Facing(DiveAsteroidHealth rock, Vector3 point) {
            Vector3 center = rock.transform.position;
            Vector3 toCenter = center - point;
            float distance = toCenter.magnitude;
            if (distance <= Mathf.Epsilon)
                return center;

            Ray ray = new Ray(point, toCenter / distance);
            Collider collider = rock.GetComponentInChildren<Collider>();
            if (collider != null && collider.Raycast(ray, out RaycastHit hit, distance))
                return hit.point;

            // A point inside the rock, or a rock the ray misses: about where its surface is.
            return center - ray.direction * Mathf.Min(distance, rock.transform.localScale.x * 0.5f);
        }
    }
}
