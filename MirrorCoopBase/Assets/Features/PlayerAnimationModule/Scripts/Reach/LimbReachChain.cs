using System;
using UnityEngine;
using UnityEngine.Animations.Rigging;

namespace Features.PlayerAnimationModule.Reach {
    // One limb's constraint in the body's rig (a two bone IK for a hand, an aim for the head) and the transform the
    // constraint reaches for. LimbReach moves the goal and sets the constraint's weight; nothing else should. A two bone
    // IK also turns the hand to the goal's rotation while the winning request has one (eased in and out like the weight).
    [Serializable]
    public sealed class LimbReachChain {
        [SerializeField] private LimbId _limb;
        [Tooltip("A constraint of the rig the ragdoll's AnimatedPoseSampler builds (TwoBoneIKConstraint, MultiAimConstraint, ...).")]
        [SerializeField] private MonoBehaviour _constraint;
        [Tooltip("The constraint's target. Not under the animated model, or the animation would move it.")]
        [SerializeField] private Transform _goal;

        [NonSerialized] private float _shownWeight;
        [NonSerialized] private Vector3 _shownGoal;
        [NonSerialized] private float _shownRotationWeight;
        [NonSerialized] private Quaternion _shownRotation = Quaternion.identity;

        public LimbId Limb => _limb;
        public bool IsValid => _constraint is IRigConstraint && _goal != null;

        // Just before the rig is evaluated. The goal is moved by the shift of the animated pose from the real body, so it
        // stands to the animated pose as it stands to the real body. While the weight fades out the last goal is kept.
        public void Step(LimbReachRequest winner, Vector3 animatedPoseShift, float blendSeconds, float smoothingSeconds,
            float deltaTime) {
            float wanted = 0f;
            float wantedRotation = 0f;
            if (winner != null && winner.TryGetGoal(out Vector3 goal)) {
                wanted = winner.Weight;
                _shownGoal = _shownWeight <= 0f ? goal : LimbReachRule.StepGoal(_shownGoal, goal, smoothingSeconds, deltaTime);
                if (winner.TryGetGoalRotation(out Quaternion rotation)) {
                    wantedRotation = 1f;
                    _shownRotation = _shownRotationWeight <= 0f
                        ? rotation
                        : LimbReachRule.StepGoalRotation(_shownRotation, rotation, smoothingSeconds, deltaTime);
                }
            }

            _shownWeight = LimbReachRule.StepWeight(_shownWeight, wanted, blendSeconds, deltaTime);
            _shownRotationWeight = LimbReachRule.StepWeight(_shownRotationWeight, wantedRotation, blendSeconds, deltaTime);
            if (_shownWeight > 0f)
                _goal.SetPositionAndRotation(_shownGoal + animatedPoseShift, _shownRotation);
            ((IRigConstraint)_constraint).weight = _shownWeight;
            if (_constraint is TwoBoneIKConstraint twoBoneIK)
                twoBoneIK.data.targetRotationWeight = _shownRotationWeight;
        }

        public void Reset() {
            _shownWeight = 0f;
            _shownRotationWeight = 0f;
            if (_constraint is IRigConstraint constraint)
                constraint.weight = 0f;
            if (_constraint is TwoBoneIKConstraint twoBoneIK)
                twoBoneIK.data.targetRotationWeight = 0f;
        }
    }
}
