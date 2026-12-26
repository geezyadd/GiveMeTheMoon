using System.Collections.Generic;
using UnityEngine;

namespace Features.ActiveRagdollModule {
    // Goes over from one animated pose into another with no jump, however far apart they are. For the first steps, while the
    // new pose comes together, every limb goes on turning as it did; then what is left between it and the new pose fades out
    // like a damped spring, starting from the turn the limb still has.
    public sealed class PoseTransition {
        // The change is made of a few parts (layers, the tilt) that come within a step or two of each other.
        private const int CoastSteps = 3;
        // A damped spring this many times stiffer than one over the seconds is there by their end.
        private const float SettleFactor = 6f;
        // Radians per second: a faster turn is not carried over.
        private const float MaxRootSpin = 8f;
        private const float MaxLimbSpin = 4f;
        // An animated pose that turned faster than this jumped: it is no turn of the new pose.
        private const float MaxAnimatedSpin = 20f;

        private LimbMotion[] _limbs = new LimbMotion[0];
        private bool _hasShown;
        private int _coastLeft;
        private float _stiffness;
        private float _secondsLeft;

        public bool IsOn { get; private set; }

        public void Begin(float seconds) {
            if (seconds <= 0f || _hasShown == false)
                return;

            _stiffness = SettleFactor / seconds;
            _secondsLeft = seconds * 1.5f;
            _coastLeft = CoastSteps;
            IsOn = true;
        }

        public void Reset() {
            IsOn = false;
            _hasShown = false;
        }

        // The bones stand in the animated pose, parents first; they are left in the shown one.
        public void Apply(IReadOnlyList<RagdollLimb> limbs, float deltaTime) {
            if (_limbs.Length != limbs.Count) {
                _limbs = new LimbMotion[limbs.Count];
                Reset();
            }

            for (int i = 0; i < _limbs.Length; i++) {
                Transform bone = limbs[i].transform;
                if (limbs[i].IsRoot)
                    bone.rotation = Step(ref _limbs[i], bone.rotation, MaxRootSpin, deltaTime);
                else
                    bone.localRotation = Step(ref _limbs[i], bone.localRotation, MaxLimbSpin, deltaTime);
            }

            _hasShown = true;
            if (IsOn == false)
                return;

            _coastLeft = Mathf.Max(_coastLeft - 1, 0);
            _secondsLeft -= deltaTime;
            IsOn = _secondsLeft > 0f;
        }

        private Quaternion Step(ref LimbMotion limb, Quaternion animated, float maxSpin, float deltaTime) {
            Quaternion shown = IsOn ? Shown(ref limb, animated, maxSpin, deltaTime) : animated;
            limb.Spin = _hasShown ? Turn(limb.Shown, shown) / deltaTime : Vector3.zero;
            limb.Shown = shown;
            limb.Animated = animated;
            return shown;
        }

        private Quaternion Shown(ref LimbMotion limb, Quaternion animated, float maxSpin, float deltaTime) {
            if (_coastLeft > 0) {
                Vector3 spin = Vector3.ClampMagnitude(limb.Spin, maxSpin);
                Quaternion shown = Rotation(spin * deltaTime) * limb.Shown;
                limb.Left = Turn(animated, shown);
                Vector3 animatedSpin = Turn(limb.Animated, animated) / deltaTime;
                limb.LeftSpin = animatedSpin.magnitude > MaxAnimatedSpin ? spin : spin - animatedSpin;
                return shown;
            }

            // A critically damped spring, exact for any step.
            Vector3 pull = limb.LeftSpin + limb.Left * _stiffness;
            float fade = Mathf.Exp(-_stiffness * deltaTime);
            limb.Left = (limb.Left + pull * deltaTime) * fade;
            limb.LeftSpin = (limb.LeftSpin - pull * (_stiffness * deltaTime)) * fade;
            return Rotation(limb.Left) * animated;
        }

        // The shortest turn from one rotation to another: its axis as long as its angle in radians.
        private static Vector3 Turn(Quaternion from, Quaternion to) {
            (to * Quaternion.Inverse(from)).ToAngleAxis(out float degrees, out Vector3 axis);
            if (degrees > 180f)
                degrees -= 360f;

            return float.IsInfinity(axis.x) || float.IsNaN(axis.x) ? Vector3.zero : axis * (degrees * Mathf.Deg2Rad);
        }

        private static Quaternion Rotation(Vector3 turn) =>
            Quaternion.AngleAxis(turn.magnitude * Mathf.Rad2Deg, turn);

        private struct LimbMotion {
            public Quaternion Shown;
            public Quaternion Animated;
            // How the shown limb turns, radians per second.
            public Vector3 Spin;
            // What is left from the animated rotation to the shown one, and how that changes.
            public Vector3 Left;
            public Vector3 LeftSpin;
        }
    }
}
