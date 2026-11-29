using Features.FlightFieldModule.Scripts.Model;
using UnityEngine;

namespace Features.FlightFieldModule.Scripts.Generation.Steps {
    // The straight course cruise start -> B in field space (x along Right, y up, z along Forward, on the flight plane):
    // a point at a share of the way moved sideways, the stations, the field's bounds and the way back to the world.
    public readonly struct FieldPoiWay {
        private const float MIN_LENGTH = 0.01f;

        private readonly FieldFrame _frame;
        private readonly Vector3 _start;
        private readonly Vector3 _direction;
        private readonly Vector3 _side;
        private readonly float _length;

        public Vector3 StationA { get; }
        public Vector3 StationB { get; }

        private float Width => _frame.WidthCells * _frame.CellSize;
        private float Length => _frame.LengthCells * _frame.CellSize;

        public FieldPoiWay(FieldFrame frame, Vector3 stationA, Vector3 cruiseStart, Vector3 stationB) {
            _frame = frame;
            _start = ToField(frame, cruiseStart);
            StationA = ToField(frame, stationA);
            StationB = ToField(frame, stationB);
            Vector3 way = StationB - _start;
            _length = way.magnitude;
            _direction = _length > MIN_LENGTH ? way / _length : Vector3.forward;
            _side = new Vector3(_direction.z, 0f, -_direction.x);
        }

        public Vector3 At(float share, float sideOffset) =>
            _start + _direction * (_length * share) + _side * sideOffset;

        public bool IsInside(Vector3 point, float edgeReach) =>
            point.x >= edgeReach && point.x <= Width - edgeReach && point.z >= edgeReach && point.z <= Length - edgeReach;

        public Vector3 Clamp(Vector3 point, float edgeReach) =>
            new(ClampAxis(point.x, edgeReach, Width), point.y, ClampAxis(point.z, edgeReach, Length));

        // How far the point lies inside the field from its nearest edge, meters (negative: outside).
        public float Depth(Vector3 point) =>
            Mathf.Min(Mathf.Min(point.x, Width - point.x), Mathf.Min(point.z, Length - point.z));

        // A world direction on the ground plane in field space, of unit length (zero when it points straight up or down).
        public Vector3 ToFieldDirection(Vector3 worldDirection) {
            Vector3 field = new(Vector3.Dot(worldDirection, _frame.Right), 0f, Vector3.Dot(worldDirection, _frame.Forward));
            return field.sqrMagnitude > MIN_LENGTH * MIN_LENGTH ? field.normalized : Vector3.zero;
        }

        public Vector3 ToWorld(Vector3 fieldPoint) =>
            _frame.Origin + _frame.Right * fieldPoint.x + Vector3.up * fieldPoint.y + _frame.Forward * fieldPoint.z;

        private static float ClampAxis(float value, float edgeReach, float size) =>
            Mathf.Clamp(value, Mathf.Min(edgeReach, size / 2f), Mathf.Max(size - edgeReach, size / 2f));

        private static Vector3 ToField(FieldFrame frame, Vector3 world) {
            Vector2 plane = frame.WorldToPlane(world);
            return new Vector3(plane.x, 0f, plane.y);
        }
    }
}
