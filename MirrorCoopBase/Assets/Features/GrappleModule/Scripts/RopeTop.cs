using System;
using Features.FloatingControllerModule;
using UnityEngine;

namespace Features.GrappleModule {
    // The top of something that flies and holds the ropes (RopeHandle; the yellow plane): whoever hooks it is not towed, the
    // rope plants their feet up here as on a rock (RockGround). They walk only over these strips and never past an edge or
    // round it. All places are in this object's own axes; it rides a carrier.
    public sealed class RopeTop : MonoBehaviour {
        // A body this far under its standing spot still flies straight to it.
        private const float UnderSpot = 0.3f;
        // Past the edges a body still counts as over the top.
        private const float OverMargin = 0.5f;

        [Tooltip("What is walked on, side by side. The first one is where a player who comes from below lands (the wing).")]
        [SerializeField] private Strip[] _strips;
        [Tooltip("From below they land no nearer to the middle than this, metres to either side: clear of the body and the propeller.")]
        [SerializeField, Min(0f)] private float _leastAside = 3.5f;
        [Tooltip("And no nearer to the ends of the first strip.")]
        [SerializeField, Min(0f)] private float _endMargin = 1.5f;
        [Tooltip("From below they fly round its edge: this far past it, metres.")]
        [SerializeField, Min(0f)] private float _roundEdge = 4f;
        [Tooltip("And this much higher than they will stand.")]
        [SerializeField, Min(0f)] private float _roundHeight = 2f;

        private ICarrier _carrier;

        public ICarrier Carrier => _carrier ??= GetComponentInParent<ICarrier>(true);

        // The place on the top a rope thrown at worldHit brings the player to.
        public Vector3 LandingFor(Vector3 worldHit, Vector3 worldBody) {
            Vector3 hit = transform.InverseTransformPoint(worldHit);
            if (IsOver(transform.InverseTransformPoint(worldBody)))
                return Closest(hit);

            Strip wing = _strips[0];
            float aside = Mathf.Clamp(Mathf.Abs(hit.x), _leastAside, wing.To.x - _endMargin);
            return Closest(new Vector3(hit.x < 0f ? -aside : aside, 0f, (wing.From.y + wing.To.y) * 0.5f));
        }

        // The nearest place on the top, looked at from above.
        public Vector3 Closest(Vector3 local) {
            Vector3 closest = local;
            float nearest = float.MaxValue;
            foreach (Strip strip in _strips) {
                Vector3 place = strip.Closest(local);
                float distance = (new Vector2(place.x, place.z) - new Vector2(local.x, local.z)).sqrMagnitude;
                if (distance >= nearest)
                    continue;

                nearest = distance;
                closest = place;
            }

            return closest;
        }

        // Where a body flying to its standing spot heads now, as far away as its whole way is: straight at the spot, or from
        // below round the nearer edge of the wing, so that it comes down on it from above.
        public Vector3 AimAt(Vector3 worldBody, Vector3 worldSpot) {
            Vector3 body = transform.InverseTransformPoint(worldBody);
            Vector3 spot = transform.InverseTransformPoint(worldSpot);
            if (body.y > spot.y - UnderSpot || IsOver(body))
                return worldSpot;

            Strip wing = _strips[0];
            bool isBehind = body.z < (wing.From.y + wing.To.y) * 0.5f;
            var round = new Vector3(Mathf.Max(Mathf.Abs(spot.x), _leastAside) * (spot.x < 0f ? -1f : 1f),
                spot.y + _roundHeight, isBehind ? wing.From.y - _roundEdge : wing.To.y + _roundEdge);
            Vector3 way = round - body;
            float length = way.magnitude + Vector3.Distance(round, spot);
            return transform.TransformPoint(body + way.normalized * length);
        }

        private bool IsOver(Vector3 local) {
            Vector3 closest = Closest(local);
            return Mathf.Abs(closest.x - local.x) <= OverMargin && Mathf.Abs(closest.z - local.z) <= OverMargin
                && local.y > closest.y;
        }

        // A rectangle seen from above; its height goes evenly from its back edge to its front one.
        [Serializable]
        public struct Strip {
            [Tooltip("Its back left corner: x and z.")]
            public Vector2 From;
            [Tooltip("Its front right corner: x and z.")]
            public Vector2 To;
            public float BackHeight;
            public float FrontHeight;

            public Strip(Vector2 from, Vector2 to, float backHeight, float frontHeight) {
                From = from;
                To = to;
                BackHeight = backHeight;
                FrontHeight = frontHeight;
            }

            public Vector3 Closest(Vector3 local) {
                float z = Mathf.Clamp(local.z, From.y, To.y);
                float height = Mathf.Lerp(BackHeight, FrontHeight, Mathf.InverseLerp(From.y, To.y, z));
                return new Vector3(Mathf.Clamp(local.x, From.x, To.x), height, z);
            }
        }
    }
}
