using UnityEngine;

namespace Features.PlaneModule {
    public enum PlaneBoardingStage { Wait, Reach, Pull, Land, Hop }

    // The way of the player's hips onto the plane and into its cabin, by the time since the key: torn after it by the rope,
    // stretched out along it, feet forward onto the plane's back at the edge of the cabin, and a hop inside.
    public sealed class PlaneBoardingMotion {
        // The landing clip begins this long before its feet touch the ground, with the hips this high over it.
        private const float LandLead = 0.15f;
        private const float LandHips = 1.47f;
        private const float LeanSeconds = 0.35f;
        // The way up or down to the plane is over this much sooner than the way along it.
        private const float HeightLead = 1.4f;
        // The player hangs back at first and then is torn off: the higher, the later.
        private const float PullLag = 1.5f;
        // The top of the arc is over the tail, near the end of the way.
        private const float ArcLag = 1.6f;

        private readonly PlaneBoardingSettings _settings;
        // The player goes on turning as they did when the plane was called, this far at most.
        private const float MaxSpinDegrees = 100f;
        // How fast the player turns after the rope, shares a second.
        private const float TurnPerSecond = 20f;

        private readonly Quaternion _startRotation;
        private readonly Vector3 _startSpin;
        private readonly float _spinStopSeconds;
        private Quaternion _rotation;
        private float _startedAt = float.NaN;
        private float _turnedAt;

        private float LandFrom => _settings.StandFrom - LandLead;

        public PlaneBoardingMotion(PlaneBoardingSettings settings, Quaternion startRotation, Vector3 startSpin, bool isStanding) {
            _settings = settings;
            _startRotation = startRotation;
            _rotation = startRotation;
            _startSpin = startSpin;
            _spinStopSeconds = isStanding ? settings.WalkStopSeconds : settings.DriftSeconds;
        }

        public PlaneBoardingStage StageAt(float seconds) {
            if (seconds >= _settings.HopFrom)
                return PlaneBoardingStage.Hop;
            if (seconds >= LandFrom)
                return PlaneBoardingStage.Land;
            if (seconds >= _settings.ApproachSeconds)
                return PlaneBoardingStage.Pull;

            return seconds >= _settings.RopeFrom ? PlaneBoardingStage.Reach : PlaneBoardingStage.Wait;
        }

        // Left behind at first, then torn after the plane, over its tail and down onto it.
        public Pose Pull(float seconds, Vector3 start, PlaneVehicle vehicle) {
            float share = Mathf.Clamp01(Mathf.InverseLerp(_settings.ApproachSeconds, LandFrom, seconds));
            Transform plane = vehicle.transform;
            Vector3 end = vehicle.StandPoint.position + plane.up * LandHips;
            float along = Mathf.SmoothStep(0f, 1f, Mathf.Pow(share, PullLag));
            float height = Mathf.SmoothStep(0f, 1f, share * HeightLead);
            Vector3 back = start - end;
            float up = Vector3.Dot(back, plane.up);
            Vector3 level = back - plane.up * up;
            float arc = (_settings.PullArc + level.magnitude * _settings.PullArcPerMetre) * Mathf.Sin(Mathf.PI * Mathf.Pow(along, ArcLag));
            Vector3 hips = end + level * (1f - along) + plane.up * (up * (1f - height) + arc);
            return new Pose(hips, PullRotation(seconds, share, hips, vehicle));
        }

        // Hands first and belly down along the rope, swinging around it; then the feet go forward, as onto a rock.
        private Quaternion PullRotation(float seconds, float share, Vector3 hips, PlaneVehicle vehicle) {
            if (float.IsNaN(_startedAt))
                _startedAt = seconds;

            if (share <= 0f) {
                _turnedAt = seconds;
                _rotation = BoneTurn.Carried(_startSpin, seconds - _startedAt, _spinStopSeconds, MaxSpinDegrees) * _startRotation;
                return _rotation;
            }

            Transform plane = vehicle.transform;
            Vector3 rope = Vector3.Slerp(plane.forward, (vehicle.StandPoint.position - hips).normalized, 0.5f);
            float swing = Mathf.Sin(share * 3f * Mathf.PI) * _settings.SwingDegrees * (1f - share);
            Quaternion stretched = Quaternion.AngleAxis(swing, rope) * Quaternion.LookRotation(rope, plane.up)
                                   * Quaternion.Euler(90f, 0f, 0f);
            float feet = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(_settings.FeetFromShare, 1f, share));
            Quaternion wanted = Quaternion.Slerp(stretched, plane.rotation * Lean(1f), feet);
            return TurnAfter(wanted, seconds, Mathf.SmoothStep(0f, 1f, share / _settings.StretchShare));
        }

        // From where the player is turned now, not from where they began: a blend from the start changed its side halfway and threw
        // them round in one frame.
        private Quaternion TurnAfter(Quaternion wanted, float seconds, float grip) {
            float passed = Mathf.Max(0f, seconds - _turnedAt);
            _turnedAt = seconds;
            _rotation = Quaternion.Slerp(_rotation, wanted, 1f - Mathf.Exp(-TurnPerSecond * grip * passed));
            return _rotation;
        }

        // Out of the lean back the player comes upright over the feet.
        public Quaternion StandRotation(float seconds, PlaneVehicle vehicle) =>
            TurnAfter(vehicle.transform.rotation * Lean(1f - Mathf.SmoothStep(0f, 1f, (seconds - LandFrom) / LeanSeconds)), seconds, 1f);

        // From these hips, in the plane's own space, up over the edge and down onto the seat.
        public Vector3 Hop(float seconds, Vector3 from, PlaneVehicle vehicle) {
            float share = HopShare(seconds);
            Vector3 seat = vehicle.Seat.localPosition;
            Vector3 hips = Vector3.Lerp(from, seat, Mathf.SmoothStep(0f, 1f, share));
            hips.y = Mathf.Lerp(from.y, seat.y, share * share) + _settings.HopHeight * Mathf.Sin(Mathf.PI * share);
            return vehicle.transform.TransformPoint(hips);
        }

        public float HopShare(float seconds) =>
            Mathf.Clamp01((seconds - _settings.HopFrom) / _settings.HopSeconds);

        private Quaternion Lean(float share) =>
            Quaternion.Euler(-_settings.FeetLeanDegrees * share, 0f, 0f);
    }
}
