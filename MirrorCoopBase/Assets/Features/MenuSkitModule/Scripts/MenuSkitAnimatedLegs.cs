using Features.ActiveRagdollModule;
using UnityEngine;

namespace Features.MenuSkitModule {
    // The legs of a ragdoll that walks across a studio: not limbs of its physics but bones exactly in the animation, so a foot
    // stands still where it steps. The pose is sampled once per physics step; between the steps the legs turn smoothly, as
    // the interpolated hips above them move. Before the reflection that copies the bones.
    [DefaultExecutionOrder(-50)]
    public sealed class MenuSkitAnimatedLegs : MonoBehaviour {
        [SerializeField] private AnimatedPoseSampler _sampler;
        [Tooltip("Thighs, shins and feet, parents first.")]
        [SerializeField] private Transform[] _bones;

        private Quaternion[] _before;
        private Quaternion[] _now;
        private bool _hasPose;

        private void Awake() {
            _before = new Quaternion[_bones.Length];
            _now = new Quaternion[_bones.Length];
        }

        private void OnEnable() =>
            _sampler.PoseSampled += Remember;

        private void OnDisable() {
            _sampler.PoseSampled -= Remember;
            _hasPose = false;
        }

        private void LateUpdate() {
            if (_hasPose == false)
                return;

            float share = Mathf.Clamp01((Time.time - Time.fixedTime) / Time.fixedDeltaTime);
            for (int i = 0; i < _bones.Length; i++)
                _bones[i].localRotation = Quaternion.Slerp(_before[i], _now[i], share);
        }

        private void Remember(float deltaTime) {
            for (int i = 0; i < _bones.Length; i++) {
                Quaternion turn = _bones[i].localRotation;
                _before[i] = _hasPose ? _now[i] : turn;
                _now[i] = turn;
            }

            _hasPose = true;
        }
    }
}
