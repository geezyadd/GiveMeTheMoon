using System;
using Features.ActiveRagdollModule;
using Features.CharacterMovableModule.Scripts;
using UnityEngine;

namespace Features.PlayerAnimationModule {
    // Turns the neck and the head to where the player looks (HeadLook) on every sampled pose, over the animation.
    public sealed class HeadLookPose : IDisposable {
        private readonly AnimatedPoseSampler _sampler;
        private readonly RagdollBody _ragdoll;
        private readonly CharacterMovableBase _movable;
        private readonly HeadLookSettings _settings;
        private readonly Transform _neck;
        private readonly Transform _head;
        private readonly HeadLook _look = new();

        // Off while the animation owns the head (a flight on the rope, a landing, an emote).
        public bool IsLooking { get; set; }

        // The body hangs in open space: the look is taken against the body, however it lies.
        public bool IsWeightless { get; set; }

        public HeadLookPose(AnimatedPoseSampler sampler, RagdollBody ragdoll, Animator animator, CharacterMovableBase movable,
            HeadLookSettings settings) {
            _sampler = sampler;
            _ragdoll = ragdoll;
            _movable = movable;
            _settings = settings;
            _neck = animator.GetBoneTransform(HumanBodyBones.Neck);
            _head = animator.GetBoneTransform(HumanBodyBones.Head);
            _sampler.PoseSampled += OnPoseSampled;
        }

        public void Dispose() =>
            _sampler.PoseSampled -= OnPoseSampled;

        // How the physical body is turned now. In open space the pose turns with the look at once and the body comes round
        // behind it: a head turned against the pose would come round with the body and not before it.
        private Quaternion RealRotation() =>
            _ragdoll.Root.Rigidbody.rotation * Quaternion.Inverse(_ragdoll.Root.transform.rotation) * _sampler.ShownRotation;

        private void OnPoseSampled(float deltaTime) {
            Vector2 wanted = IsWeightless
                ? WeightlessLook.From(RealRotation(), _movable.ShownLookYaw, _movable.ShownLookPitch)
                : new Vector2(_movable.ShownLookPitch, _movable.ShownLookYaw - _sampler.ShownFacingYaw);
            _look.Step(wanted.y, wanted.x, IsLooking, _settings,
                IsWeightless ? _settings.WeightlessUpDownSeconds : _settings.Seconds, deltaTime);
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
