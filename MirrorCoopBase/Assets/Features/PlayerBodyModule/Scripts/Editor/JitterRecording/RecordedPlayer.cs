using System.Reflection;
using Features.ActiveRagdollModule;
using Features.CameraModule.Scripts.Services;
using Features.CharacterMovableModule.Scripts;
using Features.PlayerAnimationModule;
using UnityEngine;

namespace Features.PlayerBodyModule.Editor.JitterRecording {
    // The parts of the local player that are recorded, private ones too.
    public sealed class RecordedPlayer {
        private const BindingFlags PrivateField = BindingFlags.Instance | BindingFlags.NonPublic;

        private readonly FieldInfo _legReachDrop = typeof(RagdollHover).GetField("_legReachDrop", PrivateField);
        private readonly FieldInfo _groundEase = typeof(RagdollHover).GetField("_groundEase", PrivateField);
        private readonly FieldInfo _easeBehind = typeof(GroundHeightEase).GetField("_behind", PrivateField);
        private readonly FieldInfo _eyeOffset = typeof(RagdollEyeSteadier).GetField("_offset", PrivateField);
        private readonly FieldInfo _eyeWeight = typeof(RagdollEyeSteadier).GetField("_weight", PrivateField);
        private readonly FieldInfo _camerasField = typeof(PlayerRagdollBody).GetField("_cameras", PrivateField);
        private readonly RagdollHover _hover;
        private readonly RagdollEyeSteadier _eyeSteadier;

        public PlayerRagdollBody Body { get; }
        public CharacterMovableBase Movable { get; }
        public RagdollBody Ragdoll { get; }
        public RagdollGroundSensor Ground { get; }
        public AnimatedPoseSampler Sampler { get; }
        public Transform Eye { get; }
        public RecordedTurnSteps TurnSteps { get; }
        public RecordedLanding Landing { get; }
        public IGameCameraService Cameras => (IGameCameraService)_camerasField.GetValue(Body);
        public float LegReachDrop => (float)_legReachDrop.GetValue(_hover);
        public float GroundBehind => (float)_easeBehind.GetValue(_groundEase.GetValue(_hover));
        public Vector3 EyeOffset => (Vector3)_eyeOffset.GetValue(_eyeSteadier);
        public float EyeWeight => (float)_eyeWeight.GetValue(_eyeSteadier);

        public RecordedPlayer(GameObject player) {
            Body = player.GetComponent<PlayerRagdollBody>();
            Movable = player.GetComponent<CharacterMovableBase>();
            Ragdoll = (RagdollBody)typeof(PlayerRagdollBody).GetField("_ragdoll", PrivateField).GetValue(Body);
            TurnSteps = new RecordedTurnSteps(Body);
            Ground = Ragdoll.GetComponent<RagdollGroundSensor>();
            Sampler = Ragdoll.GetComponent<AnimatedPoseSampler>();
            Landing = new RecordedLanding(Movable, Sampler.Animator);
            _hover = Ragdoll.GetComponent<RagdollHover>();
            _eyeSteadier = player.GetComponent<RagdollEyeSteadier>();
            Eye = (Transform)typeof(RagdollEyeSteadier).GetField("_eye", PrivateField).GetValue(_eyeSteadier);
        }
    }
}
