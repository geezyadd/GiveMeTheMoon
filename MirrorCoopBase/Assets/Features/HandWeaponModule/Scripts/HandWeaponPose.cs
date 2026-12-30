using UnityEngine;

namespace Features.HandWeaponModule.Scripts {
    // Where a weapon in the hand sits, as a local pose under the arm point the held item follows: its grip (a point in
    // the weapon's own frame) in the palm and its barrel along the aim, rolled round the barrel. Where the hand should
    // hold the grip for that roll (RolledGrip): the weapon turns round its barrel (the line through the muzzle along the
    // aim), so the barrel stays where the upright weapon had it and the hand carries the grip round it.
    public sealed class HandWeaponPose {
        // A synced aim comes from another peer and may be empty: the weapon then points along the arm point.
        private const float MIN_AIM_SQUARED_LENGTH = 1e-6f;
        // The top can still lie along the aim (aimed just behind the body's up): no roll there.
        private const float MIN_TOP_SQUARED_LENGTH = 1e-4f;
        // Under this share of the aim along the body's horizon (about 17 degrees off its up or down) the body's facing
        // starts to give the heading.
        private const float FACING_TAKEOVER = 0.3f;
        // How far from the horizon a pitched arm may point, degrees.
        private const float MAX_PITCHED_ELEVATION = 80f;

        public Pose AtGrip(Transform arm, Vector3 gripPoint, Vector3 aimDirection, Vector3 gripOffset, float rollDegrees) {
            Quaternion rotation = aimDirection.sqrMagnitude < MIN_AIM_SQUARED_LENGTH
                ? arm.rotation
                : Rotation(aimDirection, rollDegrees);
            Vector3 position = gripPoint - rotation * gripOffset;
            Quaternion toArm = Quaternion.Inverse(arm.rotation);
            return new Pose(toArm * (position - arm.position), toArm * rotation);
        }

        // The weapon turned as given (as the hand holds it) with its grip in the palm.
        public Pose AtGrip(Transform arm, Vector3 gripPoint, Quaternion rotation, Vector3 gripOffset) {
            Vector3 position = gripPoint - rotation * gripOffset;
            Quaternion toArm = Quaternion.Inverse(arm.rotation);
            return new Pose(toArm * (position - arm.position), toArm * rotation);
        }

        // The aim pitched round its horizontal right axis (an arm swing): positive brings it down, negative up, never
        // past MAX_PITCHED_ELEVATION from the horizon, so an arm held low while looking down does not swing over to
        // behind the body. An aim straight up or down has no heading and stays.
        public Vector3 Pitched(Vector3 aimDirection, float pitchDegrees) {
            Vector3 heading = new Vector3(aimDirection.x, 0f, aimDirection.z);
            if (pitchDegrees == 0f || heading.sqrMagnitude < MIN_TOP_SQUARED_LENGTH)
                return aimDirection;

            float elevation = Mathf.Atan2(aimDirection.y, heading.magnitude) * Mathf.Rad2Deg;
            float pitched = Mathf.Clamp(elevation - pitchDegrees, -MAX_PITCHED_ELEVATION, MAX_PITCHED_ELEVATION);
            Vector3 right = Vector3.Cross(Vector3.up, heading).normalized;
            return Quaternion.AngleAxis(-pitched, right) * heading.normalized * aimDirection.magnitude;
        }

        // The weapon along a (non-empty) aim, upright, then rolled round the barrel.
        public Quaternion Rotation(Vector3 aimDirection, float rollDegrees) =>
            Quaternion.AngleAxis(rollDegrees, aimDirection.normalized) * Quaternion.LookRotation(aimDirection, Vector3.up);

        // Where the grip goes when the upright weapon with its grip at uprightGrip rolls round its barrel.
        public Vector3 RolledGrip(Vector3 uprightGrip, Vector3 aimDirection, Vector3 gripOffset, Vector3 muzzleOffset,
            float rollDegrees) {
            if (aimDirection.sqrMagnitude < MIN_AIM_SQUARED_LENGTH)
                return uprightGrip;

            Quaternion upright = Quaternion.LookRotation(aimDirection, Vector3.up);
            Vector3 muzzle = uprightGrip + upright * (muzzleOffset - gripOffset);
            return muzzle + Quaternion.AngleAxis(rollDegrees, aimDirection.normalized) * (uprightGrip - muzzle);
        }

        // How far round its barrel the weapon turns so its top leans with the body (a body drifting head first),
        // degrees: 0 for an upright body. Past a quarter turn it eases back to upright, so a body upside down to the aim
        // holds the weapon the usual way up, never upside down; the roll stays continuous through it. Aimed near the
        // body's up or down, the body's facing gives the roll, so it does not spin there.
        public float RollToward(Vector3 aimDirection, Quaternion body) {
            if (aimDirection.sqrMagnitude < MIN_AIM_SQUARED_LENGTH)
                return 0f;

            Vector3 aim = aimDirection.normalized;
            Vector3 bodyUp = body * Vector3.up;
            float rise = Vector3.Dot(bodyUp, aim);
            Vector3 heading = aim - bodyUp * rise;
            heading += body * Vector3.forward * Mathf.Max(0f, FACING_TAKEOVER - heading.magnitude);
            Vector3 top = bodyUp - heading.normalized * rise;
            if (Vector3.Cross(aim, top).sqrMagnitude < MIN_TOP_SQUARED_LENGTH)
                return 0f;

            Vector3 uprightTop = Quaternion.LookRotation(aim, Vector3.up) * Vector3.up;
            return FoldPastQuarterTurn(Vector3.SignedAngle(uprightTop, Vector3.ProjectOnPlane(top, aim), aim));
        }

        // 0..90 as it is, then back to 0 at 180: 120 gives 60, -170 gives -10.
        private static float FoldPastQuarterTurn(float degrees) {
            float size = Mathf.Abs(degrees);
            return size <= 90f ? degrees : Mathf.Sign(degrees) * (180f - size);
        }
    }
}
