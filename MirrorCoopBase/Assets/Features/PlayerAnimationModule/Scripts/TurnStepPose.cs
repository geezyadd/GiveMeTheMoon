using System;
using Features.ActiveRagdollModule;
using Features.FloatingControllerModule;
using UnityEngine;

namespace Features.PlayerAnimationModule {
    // Shows the steps of a body that turns on the spot (TurnSteps) on every sampled pose, over the animation. It turns
    // by the facing the pose really has; turning together with a carrier is no turn.
    public sealed class TurnStepPose : IDisposable {
        private readonly AnimatedPoseSampler _sampler;
        private readonly TurnStepSettings _settings;
        private readonly Transform _hips;
        private readonly LegPose[] _legs = new LegPose[2];
        private readonly TurnSteps _steps = new();

        private ICarrier _carrier;
        private float _lastYaw;
        private bool _hasLastYaw;

        // Whether the body stands on its feet and does not walk.
        public bool IsStanding { get; set; }

        public TurnStepPose(AnimatedPoseSampler sampler, Animator animator, TurnStepSettings settings) {
            _sampler = sampler;
            _settings = settings;
            _hips = animator.GetBoneTransform(HumanBodyBones.Hips);
            _legs[TurnSteps.Left] = new LegPose(animator,
                HumanBodyBones.LeftUpperLeg, HumanBodyBones.LeftLowerLeg, HumanBodyBones.LeftFoot);
            _legs[TurnSteps.Right] = new LegPose(animator,
                HumanBodyBones.RightUpperLeg, HumanBodyBones.RightLowerLeg, HumanBodyBones.RightFoot);
            _sampler.PoseSampled += OnPoseSampled;
        }

        public void Dispose() =>
            _sampler.PoseSampled -= OnPoseSampled;

        public void SetCarrier(ICarrier carrier) {
            if (carrier == _carrier)
                return;

            _carrier = carrier;
            _hasLastYaw = false;
        }

        private void OnPoseSampled(float deltaTime) {
            float carrierYaw = _carrier != null ? _carrier.DrawnRotation.eulerAngles.y : 0f;
            float yaw = _sampler.ShownFacingYaw - carrierYaw;
            float turned = _hasLastYaw ? Mathf.DeltaAngle(_lastYaw, yaw) : 0f;
            _lastYaw = yaw;
            _hasLastYaw = true;

            _steps.Step(turned, IsStanding, _settings, deltaTime);
            for (int foot = 0; foot < _legs.Length; foot++) {
                float degrees = _steps.GetDegrees(foot);
                float lift = _steps.GetLift(foot) * _settings.LiftMeters;
                if (Mathf.Abs(degrees) > 0.1f || lift > 0f)
                    _legs[foot].TurnFoot(_hips.position, degrees, lift);
            }
        }
    }
}
