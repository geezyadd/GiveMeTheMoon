using System.Collections.Generic;
using UnityEngine;

namespace Features.AbilityModule {
    // Finds where an ability would go off: on the first thing under the crosshair within the range or, with nothing there,
    // at the range. It is thrown from the body, so what stands between the body and that place takes it.
    public sealed class AbilityAimer {
        private const int MAX_HITS = 32;

        private readonly RaycastHit[] _hits = new RaycastHit[MAX_HITS];

        public AbilityAim Find(Transform view, Vector3 from, float range, LayerMask layers, IReadOnlyList<Collider> ignored) {
            // The crosshair's line only counts from level with the body on: the camera may hang behind it.
            float behind = Mathf.Max(Vector3.Dot(from - view.position, view.forward), 0f);
            Vector3 start = view.position + view.forward * behind;
            float seen = NearestAlong(start, view.forward, range, layers, ignored);

            Vector3 toPoint = start + view.forward * seen - from;
            float distance = Mathf.Min(toPoint.magnitude, range);
            Vector3 direction = distance > 0.01f ? toPoint.normalized : view.forward;
            return new AbilityAim(from, direction, NearestAlong(from, direction, distance, layers, ignored));
        }

        // The distance to the nearest thing along the ray, maxDistance when there is none.
        private float NearestAlong(Vector3 start, Vector3 direction, float maxDistance, LayerMask layers, IReadOnlyList<Collider> ignored) {
            int count = Physics.RaycastNonAlloc(start, direction, _hits, maxDistance, layers, QueryTriggerInteraction.Ignore);
            float nearest = maxDistance;
            for (int i = 0; i < count; i++)
                if (_hits[i].distance < nearest && Contains(ignored, _hits[i].collider) == false)
                    nearest = _hits[i].distance;

            return nearest;
        }

        private static bool Contains(IReadOnlyList<Collider> colliders, Collider collider) {
            for (int i = 0; i < colliders.Count; i++)
                if (colliders[i] == collider)
                    return true;

            return false;
        }
    }
}
