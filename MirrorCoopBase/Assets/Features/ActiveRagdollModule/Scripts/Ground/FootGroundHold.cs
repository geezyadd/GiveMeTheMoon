using UnityEngine;

namespace Features.ActiveRagdollModule {
    // Remembers the ground the legs last touched, so it stays the body's ground while the feet are only a little off
    // it. Feet standing on two rocks leave them by a few centimetres with every sway; without this the ground then
    // fell to whatever the probe found in the gap between the rocks and jumped back on the next touch, and each jump
    // pushed the standing body down and up again. The ground is kept in the frame of what was touched, so a moving
    // deck carries it; it is let go once the legs are higher above it than the hold height, once no leg is over it
    // (the body stepped off a ledge: it must go down at once, not hang), after the hold seconds with no touch, or
    // when what was touched is gone.
    public sealed class FootGroundHold {
        private Vector3 _point;
        private Vector3 _normal;
        private Collider _collider;
        private bool _hadCollider;
        private bool _holds;
        private float _secondsSinceTouch;

        public void Remember(GroundSample touched) {
            _collider = touched.Collider;
            _hadCollider = touched.Collider != null;
            _point = _hadCollider ? _collider.transform.InverseTransformPoint(touched.Point) : touched.Point;
            _normal = _hadCollider ? _collider.transform.InverseTransformDirection(touched.Normal) : touched.Normal;
            _secondsSinceTouch = 0f;
            _holds = true;
        }

        public void Forget() =>
            _holds = false;

        // Where the remembered ground is now, for the caller to see whether a leg is still over it.
        public bool TryGetPoint(out Vector3 point) {
            point = default;
            if (_holds == false || (_hadCollider && _collider == null))
                return false;

            point = _hadCollider ? _collider.transform.TransformPoint(_point) : _point;
            return true;
        }

        // Called on a step with no touch of the legs: the remembered ground, if it still holds and lies above the
        // ground found otherwise.
        public bool TryHold(bool isLegOverIt, float lowestLegHeight, float foundGroundHeight, float holdHeight,
            float holdSeconds, float deltaTime, out GroundSample held) {
            held = default;
            if (_holds == false)
                return false;

            _secondsSinceTouch += deltaTime;
            if (isLegOverIt == false || _secondsSinceTouch > holdSeconds || (_hadCollider && _collider == null)) {
                _holds = false;
                return false;
            }

            Vector3 point = _hadCollider ? _collider.transform.TransformPoint(_point) : _point;
            if (lowestLegHeight > point.y + holdHeight) {
                _holds = false;
                return false;
            }

            if (point.y <= foundGroundHeight)
                return false;

            Vector3 normal = _hadCollider ? _collider.transform.TransformDirection(_normal) : _normal;
            held = new GroundSample(point, normal, _collider);
            return true;
        }
    }
}
