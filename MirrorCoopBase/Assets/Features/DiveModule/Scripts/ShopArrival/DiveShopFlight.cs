using System;
using UnityEngine;

namespace Features.DiveModule.ShopArrival {
    // The shop's flight, worked out once: one curve from far away right onto its place, at an even speed and then
    // braking, while the body hangs on soft springs. The braking itself throws the nose down and the end of the fall
    // presses the body into its cushion, so it lands like something heavy; at the end it is exactly in its place.
    public sealed class DiveShopFlight {
        private const float STEP = 1f / 60f;
        private const int CURVE_POINTS = 256;
        // The last of the sway is faded out over this share of the settling.
        private const float CALM_SHARE = 0.5f;

        private readonly DiveShopFlightShape _shape;
        private readonly Pose _place;
        private readonly float[] _lengths = new float[CURVE_POINTS + 1];
        private readonly Pose[] _poses;

        public DiveShopFlight(DiveShopFlightShape shape, Pose place) {
            _shape = shape;
            _place = place;
            _poses = new Pose[Mathf.CeilToInt(Seconds / STEP) + 1];
            MeasureCurve();
            Fly();
        }

        // With the sway after it stands.
        public float Seconds => _shape.Seconds + _shape.SettleSeconds;

        // 1 until it stands, then down to 0 while the sway dies.
        public float EngineShareAt(float seconds) =>
            1f - Mathf.SmoothStep(0f, 1f, (seconds - _shape.Seconds) / _shape.SettleSeconds);

        public Pose At(float seconds) {
            float step = Mathf.Clamp(seconds / STEP, 0f, _poses.Length - 1);
            int index = Mathf.Min((int)step, _poses.Length - 2);
            Pose before = _poses[index];
            Pose after = _poses[index + 1];
            return new Pose(Vector3.Lerp(before.position, after.position, step - index),
                Quaternion.Slerp(before.rotation, after.rotation, step - index));
        }

        // From a point to the middle of the van's way, metres.
        public float DistanceToWay(Vector3 point) {
            float nearest = float.PositiveInfinity;
            for (int i = 0; i <= CURVE_POINTS; i++)
                nearest = Mathf.Min(nearest, (CurveAt(i / (float)CURVE_POINTS) - point).sqrMagnitude);

            return Mathf.Sqrt(nearest);
        }

        private void MeasureCurve() {
            for (int i = 1; i <= CURVE_POINTS; i++)
                _lengths[i] = _lengths[i - 1] + Vector3.Distance(CurveAt((i - 1f) / CURVE_POINTS),
                    CurveAt(i / (float)CURVE_POINTS));
        }

        private void Fly() {
            float length = _lengths[CURVE_POINTS];
            float topSpeed = length / SumSpeedShares();
            var nod = new DiveShopSway(_shape.SwaysPerSecond, _shape.SwayDamping);
            var lean = new DiveShopSway(_shape.SwaysPerSecond, _shape.SwayDamping);
            var sink = new DiveShopSway(_shape.SwaysPerSecond, _shape.SwayDamping);
            float travelled = 0f;
            float lastYaw = YawAt(0f);
            float lastHeight = CurveAt(0f).y;
            float lastFall = 0f;
            for (int i = 0; i < _poses.Length; i++) {
                float seconds = i * STEP;
                float speed = topSpeed * SpeedShareAt(seconds);
                float brake = (speed - topSpeed * SpeedShareAt(seconds + STEP)) / STEP;
                float share = ShareAt(Mathf.Min(travelled, length));
                Vector3 position = CurveAt(share);
                float yaw = YawAt(share);
                float fall = (position.y - lastHeight) / STEP;
                float press = i < 2 ? 0f : (fall - lastFall) / STEP;

                nod.Advance(SoftLimit(brake * _shape.NodPerBrake, _shape.NodMost), STEP);
                lean.Advance(-Mathf.Clamp(Mathf.DeltaAngle(lastYaw, yaw) / STEP / 90f, -1f, 1f) * _shape.Bank, STEP);
                sink.Push(-press * _shape.SinkShare, STEP);

                float calm = 1f - Mathf.SmoothStep(0f, 1f,
                    (seconds - Seconds + _shape.SettleSeconds * CALM_SHARE) / (_shape.SettleSeconds * CALM_SHARE));
                _poses[i] = new Pose(
                    position + Vector3.up * (SoftLimit(sink.Value, _shape.SinkMost) * calm),
                    Quaternion.Euler(nod.Value * calm, yaw, lean.Value * calm));

                travelled += speed * STEP;
                lastYaw = yaw;
                lastHeight = position.y;
                lastFall = fall;
            }

            _poses[^1] = _place;
        }

        private float SumSpeedShares() {
            float sum = 0f;
            for (float seconds = 0f; seconds < _shape.Seconds; seconds += STEP)
                sum += SpeedShareAt(seconds) * STEP;

            return sum;
        }

        private float SpeedShareAt(float seconds) {
            float braked = Mathf.Clamp01((seconds - _shape.Seconds + _shape.BrakeSeconds) / _shape.BrakeSeconds);
            return 1f - Mathf.SmoothStep(0f, 1f, Mathf.Pow(braked, _shape.BrakeLate));
        }

        // The curve's own share at a length along it.
        private float ShareAt(float travelled) {
            int index = Array.BinarySearch(_lengths, travelled);
            if (index >= 0)
                return index / (float)CURVE_POINTS;

            index = Mathf.Clamp(~index, 1, CURVE_POINTS);
            return (index - 1 + Mathf.InverseLerp(_lengths[index - 1], _lengths[index], travelled)) / CURVE_POINTS;
        }

        private Vector3 CurveAt(float share) {
            float rest = 1f - share;
            return _place.position + rest * rest * rest * _shape.Start + 3f * rest * rest * share * _shape.StartBend
                + 3f * rest * share * share * BeforePlace();
        }

        private float YawAt(float share) {
            Vector3 before = BeforePlace();
            float rest = 1f - share;
            Vector3 along = rest * rest * (_shape.StartBend - _shape.Start)
                + 2f * rest * share * (before - _shape.StartBend) + share * share * -before;
            return Mathf.Atan2(along.x, along.z) * Mathf.Rad2Deg;
        }

        private Vector3 BeforePlace() =>
            Vector3.up * _shape.FinalHeight - _place.forward * _shape.FinalStraight;

        private static float SoftLimit(float value, float most) =>
            most * (float)Math.Tanh(value / most);
    }
}
