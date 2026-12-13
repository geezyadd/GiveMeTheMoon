using Features.ActiveRagdollModule;
using UnityEngine;
using Zenject;

namespace Features.PlayerAnimationModule {
    // Clenches the player's right hand into a fist while something asks for it (a hand weapon in the hand): fades the
    // animator's right fist layer (masked to the right fingers) in, and out once nobody asks. On every peer that
    // simulates the body, from that peer's own state; nothing goes over the network.
    public sealed class RightFistLayer : MonoBehaviour {
        [SerializeField] private RagdollBody _ragdoll;

        private PlayerAnimationConfiguration _configuration;
        private Animator _animator;
        private RuntimeAnimatorController _layerController;
        private int _layer = -1;

        // Whether the fist should be clenched.
        public bool IsClenched { get; set; }

        [Inject]
        private void Construct(PlayerAnimationConfiguration configuration) =>
            _configuration = configuration;

        private void Awake() {
            AnimatedPoseSampler sampler = _ragdoll.GetComponent<AnimatedPoseSampler>();
            _animator = sampler != null && sampler.Animator != null
                ? sampler.Animator
                : _ragdoll.GetComponentInChildren<Animator>();
        }

        private void Update() {
            if (_animator == null || _animator.isActiveAndEnabled == false)
                return;

            int layer = LayerIndex();
            if (layer < 0)
                return;

            float seconds = _configuration.FistBlendSeconds;
            float target = IsClenched ? 1f : 0f;
            float weight = seconds > 0f
                ? Mathf.MoveTowards(_animator.GetLayerWeight(layer), target, Time.deltaTime / seconds)
                : target;
            _animator.SetLayerWeight(layer, weight);
        }

        // Looked up again only when the animator gets another controller; -1 when it has no fist layer.
        private int LayerIndex() {
            RuntimeAnimatorController controller = _animator.runtimeAnimatorController;
            if (controller != _layerController) {
                _layerController = controller;
                _layer = controller != null ? _animator.GetLayerIndex(PlayerAnimatorParameters.RightFistLayerName) : -1;
            }

            return _layer;
        }
    }
}
