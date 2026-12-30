using UnityEngine;

namespace Features.PlayerAnimationModule {
    // How a humanoid body is turned as a whole, from its bones, the way its clips count it: up along the trunk, right from
    // hip to hip.
    public sealed class BodyTurn {
        private readonly Transform _hips;
        private readonly Transform _chest;
        private readonly Transform _leftLeg;
        private readonly Transform _rightLeg;

        public BodyTurn(Animator animator) {
            _hips = animator.GetBoneTransform(HumanBodyBones.Hips);
            _chest = animator.GetBoneTransform(HumanBodyBones.Neck);
            if (_chest == null)
                _chest = animator.GetBoneTransform(HumanBodyBones.Head);

            _leftLeg = animator.GetBoneTransform(HumanBodyBones.LeftUpperLeg);
            _rightLeg = animator.GetBoneTransform(HumanBodyBones.RightUpperLeg);
        }

        public Quaternion Now() {
            Vector3 up = _chest.position - _hips.position;
            return Quaternion.LookRotation(Vector3.Cross(_rightLeg.position - _leftLeg.position, up), up);
        }

        // Seen from a facing, degrees around the up axis, on a surface tilted like this.
        public Quaternion From(float facingYaw, Quaternion tilt) =>
            Quaternion.Inverse(tilt * Quaternion.Euler(0f, facingYaw, 0f)) * Now();
    }
}
