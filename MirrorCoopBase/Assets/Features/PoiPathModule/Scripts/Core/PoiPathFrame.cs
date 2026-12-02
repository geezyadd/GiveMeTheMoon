using UnityEngine;

namespace Features.PoiPathModule.Core {
    // The path's axes in the world: its origin's pose now. Every position is read relative to it, so a world shift
    // that moves the platform moves nothing on the path.
    public readonly struct PoiPathFrame {
        private readonly Vector3 _origin;
        private readonly Quaternion _rotation;

        public PoiPathFrame(Vector3 origin, Quaternion rotation) {
            _origin = origin;
            _rotation = rotation;
        }

        public Vector3 ToLocal(Vector3 world) =>
            Quaternion.Inverse(_rotation) * (world - _origin);

        public Vector3 ToWorld(Vector3 local) =>
            _origin + _rotation * local;
    }
}
