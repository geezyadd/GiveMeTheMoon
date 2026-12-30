using System;
using UnityEngine;

namespace Features.ActiveRagdollModule {
    // How a body finds the ground, hovers over it, falls through the air and slows down.
    [Serializable]
    public sealed class RagdollStandSettings {
        [Header("Ground")]
        [Tooltip("Layers the body can stand on.")]
        public LayerMask GroundMask = ~0;
        [Tooltip("Steepest surface the body stands on, degrees.")]
        public float MaxStandSlope = 50f;
        [Tooltip("A rigidbody lighter than this is not stood on (crates, items); still and kinematic ones are.")]
        public float MinSupportMass = 500f;
        [Tooltip("Radius of the support probe cast down from the root limb.")]
        public float ProbeRadius = 0.15f;
        [Tooltip("The probe reaches the root limb's animated height plus this.")]
        public float ProbeExtraLength = 0.3f;

        [Tooltip("The ground the legs last touched stays the ground while their lowest point is no higher than this above it, metres. 0: the ground is taken anew every step.")]
        [Min(0f)]
        public float FootGroundHoldHeight = 0.1f;
        [Tooltip("That ground is let go after this long with no touch of the legs, seconds.")]
        [Min(0f)]
        public float FootGroundHoldSeconds = 0.3f;

        [Tooltip("After a jump the body does not stand for this long, so the hover does not cancel the jump.")]
        public float StandPauseAfterJump = 0.3f;

        [Header("Held on a spot (a seat)")]
        [Tooltip("Horizontal pull toward the held spot, acceleration per metre off it. Gentle: the body may sway, it " +
                 "only must not drift away over time.")]
        public float HeldSpotSpring = 4f;
        [Tooltip("Damping of the body's horizontal speed relative to its carrier while held, per second.")]
        public float HeldSpotDamping = 4f;
        [Tooltip("Closer than this to the held spot, metres, the body is left alone.")]
        public float HeldSpotTolerance = 0.05f;
        [Tooltip("Farther than this from the held spot, metres, in any direction, the body is put back on it at once.")]
        public float HeldSpotSnapDistance = 1f;
        [Tooltip("With nothing to stand on (a seat over a gap), the body sunk this far below the held spot, metres, is " +
                 "held up like on a floor; on the floor it is left to the hover.")]
        public float HeldFloorTolerance = 0.15f;
        [Tooltip("Upward pull of that floor on top of cancelling gravity, acceleration per metre below it.")]
        public float HeldFloorSpring = 40f;
        [Tooltip("Damping of the body's vertical speed relative to its carrier while held up by that floor, per second.")]
        public float HeldFloorDamping = 10f;

        [Header("Hover")]
        [Tooltip("Up / down acceleration on the hovered limbs when the height limb is a full smoothing band off.")]
        public float StandForce = 100f;
        [Tooltip("Height band, metres, over which the stand force grows from zero to full.")]
        public float StandSmoothing = 0.25f;

        [Tooltip("Uneven ground: the body follows a change of the ground's height over about this time, seconds, so it does not " +
                 "bounce with every stone its feet touch. 0: at once.")]
        [Min(0f)]
        public float GroundEaseSeconds = 0.12f;
        [Tooltip("The body is never held further than this from its height over the ground for that, metres: a higher step " +
                 "takes it along at once.")]
        [Min(0f)]
        public float MaxGroundEase = 0.25f;

        [Header("Legs reaching the floor")]
        [Tooltip("The legs may hang this far higher over the floor than the animation has them, metres, before the trunk is lowered onto them.")]
        [Min(0f)]
        public float LegReachTolerance = 0.05f;
        [Tooltip("How fast the trunk drops onto legs that no longer reach the floor: the time constant, seconds.")]
        [Min(0f)]
        public float LegReachSmoothing = 0.1f;
        [Tooltip("Once a leg reaches the floor again, the trunk rises back at this speed, metres per second.")]
        [Min(0f)]
        public float LegReachRiseSpeed = 0.5f;
        [Tooltip("The trunk is never lowered more than this for its legs, metres.")]
        [Min(0f)]
        public float MaxLegReachDrop = 0.6f;

        [Header("Landing sag")]
        [Tooltip("On landing the hover lets the trunk sink this many metres per m/s of the landing speed, then lifts it " +
                 "back. 0: no sag. Read every physics step, so it can be tuned in Play mode.")]
        public float LandingSagPerSpeed = 0.03f;
        [Tooltip("The deepest landing sag, metres.")]
        public float MaxLandingSag = 0.3f;
        [Tooltip("How long a landing sag lasts from touching down until the trunk is back up, seconds.")]
        public float LandingSagSeconds = 0.35f;
        [Tooltip("Share of the sag time spent sinking (the rest is coming back up), 0..1.")]
        [Range(0.05f, 0.95f)]
        public float LandingSagSinkShare = 0.3f;

        [Header("In the air")]
        [Tooltip("Share of the full air gravity by time since the ground, 0..1 over the curve's time.")]
        public AnimationCurve AirGravityRamp = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
        [Tooltip("Speeds the ramp up: curve time = seconds in the air * this.")]
        public float AirGravityRampSpeed = 1f;
        [Tooltip("Full air gravity, vertical acceleration. Large because the drag eats most of it every step.")]
        public float MaxAirGravity = -500f;
        [Tooltip("Below this control factor the body falls with Unity's own gravity instead.")]
        public float UnityGravityBelowControl = 0.9f;

        [Header("Drag")]
        [Tooltip("Share of the velocity kept per 1/60 s at full control; the same feel at any physics rate. " +
                 "Sets the top speed and stops the hover from bouncing. A limp body keeps all its velocity.")]
        public float VelocityKeptPer60th = 0.85f;
        [Tooltip("On the ground, where the owner sets the body's speed itself (a player walking), share of each limb's speed " +
                 "against the whole body kept per 1/60 s at full control: the body keeps its speed, the limbs stop " +
                 "swinging against each other. 1: no such drag.")]
        [Range(0f, 1f)]
        public float RelativeVelocityKeptPer60th = 0.85f;
        [Tooltip("The same in the air (a jump, a flight), where loose limbs look better. 1: no such drag.")]
        [Range(0f, 1f)]
        public float AirRelativeVelocityKeptPer60th = 1f;
    }
}
