using UnityEngine;

namespace Features.ActiveRagdollModule {
    // Turns the whole body, all limbs at once around its centre of mass, with its animated root. The springs alone turn it
    // no faster than about 17 radians per second and late, so in a quick somersault the body came down on the floor
    // while the pose was on its feet already. The limbs keep their motion against each other and the body its speed.
    public static class RagdollWholeTurn {
        // The spin that follows the target's own and closes what is left between them.
        public static Vector3 WantedSpin(Quaternion now, Quaternion target, Vector3 targetSpin, float closePerSecond, float maxSpin) {
            (target * Quaternion.Inverse(now)).ToAngleAxis(out float degrees, out Vector3 axis);
            if (degrees > 180f)
                degrees -= 360f;

            Vector3 closing = float.IsInfinity(axis.x) || float.IsNaN(axis.x)
                ? Vector3.zero
                : axis * (degrees * Mathf.Deg2Rad * closePerSecond);
            return Vector3.ClampMagnitude(targetSpin + closing, maxSpin);
        }

        public static void Step(RagdollBody body, Quaternion target, Vector3 targetSpin, float share) {
            Rigidbody root = body.Root.Rigidbody;
            if (root.isKinematic)
                return;

            RagdollBodyProfile profile = body.Profile;
            Vector3 wanted = WantedSpin(root.rotation, target, targetSpin, profile.WholeTurnClosePerSecond, profile.WholeTurnMaxSpin);
            Vector3 change = (wanted - root.angularVelocity) * Mathf.Clamp01(share);
            Vector3 centre = MassCentre(body);
            foreach (RagdollLimb limb in body.Limbs) {
                Rigidbody rigidbody = limb.Rigidbody;
                rigidbody.linearVelocity += Vector3.Cross(change, rigidbody.worldCenterOfMass - centre);
                rigidbody.angularVelocity += change;
            }
        }

        private static Vector3 MassCentre(RagdollBody body) {
            Vector3 sum = Vector3.zero;
            float mass = 0f;
            foreach (RagdollLimb limb in body.Limbs) {
                sum += limb.Rigidbody.worldCenterOfMass * limb.Rigidbody.mass;
                mass += limb.Rigidbody.mass;
            }

            return sum / mass;
        }
    }
}
