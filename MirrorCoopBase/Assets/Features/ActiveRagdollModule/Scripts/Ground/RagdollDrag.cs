using UnityEngine;

namespace Features.ActiveRagdollModule {
    // Takes a share of every limb's velocity each physics step. This sets the top speed (a pushing force evens out
    // with it), gives a quick viscous stop and keeps the hover from bouncing. Scaled by the control factor, so a limp
    // body keeps its velocity. The share is given per 1/60 s, so the feel stays the same at any physics rate.
    [DefaultExecutionOrder(-75)]
    [RequireComponent(typeof(RagdollBody), typeof(RagdollGroundSensor))]
    public sealed class RagdollDrag : MonoBehaviour {
        private const float ReferenceStepsPerSecond = 60f;

        private RagdollBody _body;
        private RagdollGroundSensor _ground;

        // An owner that sets the walking speed itself (a player's movement) turns these off: the drag then only
        // steadies the hover and the spin, and leaves walking and falling to the owner. On those axes the limbs still
        // lose their speed against the whole body (the profile's Relative Velocity Kept), so they do not wobble
        // on the ground; in the air they swing more freely (Air Relative Velocity Kept).
        public bool DampsHorizontal { get; set; } = true;
        public bool DampsInAir { get; set; } = true;
        // The owner holds the body standing although the ground sensor sees no floor (a rock's side, a seat).
        public bool IsHeldStanding { get; set; }

        private void Awake() {
            _body = GetComponent<RagdollBody>();
            _ground = GetComponent<RagdollGroundSensor>();
        }

        private void FixedUpdate() {
            float keptPerStep = Mathf.Pow(_body.Profile.Stand.VelocityKeptPer60th,
                Time.fixedDeltaTime * ReferenceStepsPerSecond);
            float kept = Mathf.Lerp(1f, keptPerStep, _body.ControlFactor);
            RagdollStandSettings settings = _body.Profile.Stand;
            float relativeKeptPer60th = _ground.IsGrounded || IsHeldStanding
                ? settings.RelativeVelocityKeptPer60th
                : settings.AirRelativeVelocityKeptPer60th;
            float relativeKeptPerStep = Mathf.Pow(relativeKeptPer60th,
                Time.fixedDeltaTime * ReferenceStepsPerSecond);
            float relativeKept = Mathf.Lerp(1f, relativeKeptPerStep, _body.ControlFactor);
            bool dampsLinear = _ground.IsGrounded || DampsInAir;
            bool dampsHorizontal = dampsLinear && DampsHorizontal;
            Vector3 bodyVelocity = _body.AverageVelocity;

            foreach (RagdollLimb limb in _body.Limbs) {
                Rigidbody rigidbody = limb.Rigidbody;
                if (rigidbody.isKinematic)
                    continue;

                Vector3 velocity = rigidbody.linearVelocity;
                velocity.x = Damp(velocity.x, bodyVelocity.x, dampsHorizontal, kept, relativeKept);
                velocity.y = Damp(velocity.y, bodyVelocity.y, dampsLinear, kept, relativeKept);
                velocity.z = Damp(velocity.z, bodyVelocity.z, dampsHorizontal, kept, relativeKept);
                rigidbody.linearVelocity = velocity;
                rigidbody.angularVelocity *= kept;
            }
        }

        // One axis of a limb's velocity after the drag: all of it slowed where the drag sets the body's speed; where the
        // owner sets that speed itself, only the limb's speed against the whole body, so the body keeps flying or
        // walking as fast while its limbs stop swinging against each other.
        private static float Damp(float limbSpeed, float bodySpeed, bool dampsWhole, float kept, float relativeKept) =>
            dampsWhole ? limbSpeed * kept : bodySpeed + (limbSpeed - bodySpeed) * relativeKept;
    }
}
