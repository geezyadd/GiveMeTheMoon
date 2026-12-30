using UnityEngine;

namespace Features.PlayerAnimationModule {
    // Moves one leg of a pose so that its foot stands somewhere else, bending the knee (two bones and a foot).
    public sealed class LegPose {
        private const float MaxStretch = 0.999f;

        private readonly Transform _thigh;
        private readonly Transform _shin;
        private readonly Transform _foot;

        public LegPose(Animator animator, HumanBodyBones thigh, HumanBodyBones shin, HumanBodyBones foot) {
            _thigh = animator.GetBoneTransform(thigh);
            _shin = animator.GetBoneTransform(shin);
            _foot = animator.GetBoneTransform(foot);
        }

        // Turns the foot around the body's upright axis through this point and lifts it.
        public void TurnFoot(Vector3 center, float degrees, float liftMeters) {
            Quaternion turn = Quaternion.AngleAxis(degrees, Vector3.up);
            Vector3 place = center + turn * (_foot.position - center) + Vector3.up * liftMeters;
            Quaternion footRotation = turn * _foot.rotation;

            // The knee looks halfway to where the foot does.
            _thigh.rotation = Quaternion.AngleAxis(degrees * 0.5f, Vector3.up) * _thigh.rotation;
            Reach(place);
            _foot.rotation = footRotation;
        }

        private void Reach(Vector3 place) {
            Vector3 hip = _thigh.position;
            float thighLength = Vector3.Distance(hip, _shin.position);
            float shinLength = Vector3.Distance(_shin.position, _foot.position);
            float distance = Mathf.Min(Vector3.Distance(hip, place), (thighLength + shinLength) * MaxStretch);

            Vector3 toHip = hip - _shin.position;
            Vector3 toFoot = _foot.position - _shin.position;
            Vector3 kneeAxis = Vector3.Cross(toHip, toFoot);
            if (kneeAxis.sqrMagnitude < 1e-8f)
                kneeAxis = -_thigh.right;

            float cosine = (thighLength * thighLength + shinLength * shinLength - distance * distance)
                           / (2f * thighLength * shinLength);
            float bend = Mathf.Acos(Mathf.Clamp(cosine, -1f, 1f)) * Mathf.Rad2Deg;
            _shin.rotation = Quaternion.AngleAxis(bend - Vector3.Angle(toHip, toFoot), kneeAxis.normalized) * _shin.rotation;
            _thigh.rotation = Quaternion.FromToRotation(_foot.position - hip, place - hip) * _thigh.rotation;
        }
    }
}
