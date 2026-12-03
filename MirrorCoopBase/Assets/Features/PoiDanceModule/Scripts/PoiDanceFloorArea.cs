using UnityEngine;

namespace Features.PoiDanceModule {
    // The dance floor as a box over its surface, in its own axes: a body whose middle is over the floor and not higher
    // than the box is on it. Read from the floor's transform each time, so a world shift changes nothing.
    public readonly struct PoiDanceFloorArea {
        private readonly Vector3 _center;
        private readonly Quaternion _rotation;
        private readonly Vector2 _halfSize;
        private readonly float _height;

        public PoiDanceFloorArea(Vector3 center, Quaternion rotation, Vector2 halfSize, float height) {
            _center = center;
            _rotation = rotation;
            _halfSize = halfSize;
            _height = height;
        }

        public Vector3 Center =>
            _center;

        public bool Contains(Vector3 world) {
            Vector3 local = Quaternion.Inverse(_rotation) * (world - _center);
            return Mathf.Abs(local.x) <= _halfSize.x && Mathf.Abs(local.z) <= _halfSize.y && local.y >= 0f && local.y <= _height;
        }
    }
}
