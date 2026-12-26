using System;
using Features.ActiveRagdollModule;
using Features.CharacterMovableModule.Scripts;
using UnityEngine;

namespace Features.PlayerAnimationModule {
    // Turns the neck and the head to where the player looks (HeadLook) on every sampled pose, over the animation.
    public sealed class HeadLookPose : IDisposable {
        private readonly AnimatedPoseSampler _sampler;
        private readonly CharacterMovableBase _movable;
        private readonly HeadLookSettings _settings;
        private readonly Transform _neck;
        private readonly Transform _head;
        private readonly HeadLook _look = new();

        // Off while the animation owns the head (a flight, a landing, an emote).
        public bool IsLooking { get; set; }

        public HeadLookPose(AnimatedPoseSampler sampler, Animator animator, CharacterMovableBase movable,
            HeadLookSettings settings) {
            _sampler = sampler;
            _movable = movable;
            _settings = settings;
            _neck = animator.GetBoneTransform(HumanBodyBones.Neck);
            _head = animator.GetBoneTransform(HumanBodyBones.Head);
            _sampler.PoseSampled += OnPoseSampled;
        }

        public void Dispose() =>
            _sampler.PoseSampled -= OnPoseSampled;

        private void OnPoseSampled(float deltaTime) {
            float yaw = _movable.ShownLookYaw - _sampler.ShownFacingYaw;
            _look.Step(yaw, _movable.ShownLookPitch, IsLooking, _settings, deltaTime);
            Vector2 shown = _look.Shown;
            if (_head == null || shown.sqrMagnitude < 0.01f)
                return;

            Quaternion body = _sampler.ShownRotation;
            Quaternion turn = body * Quaternion.Euler(shown.x, shown.y, 0f) * Quaternion.Inverse(body);
            Quaternion headRotation = turn * _head.rotation;
            if (_neck != null)
                _neck.rotation = Quaternion.Slerp(Quaternion.identity, turn, _settings.NeckShare) * _neck.rotation;

            _head.rotation = headRotation;
        }
    }
}
