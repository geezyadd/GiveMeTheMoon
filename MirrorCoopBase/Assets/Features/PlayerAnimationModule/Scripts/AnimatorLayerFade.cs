using UnityEngine;

namespace Features.PlayerAnimationModule {
    // Fades one layer of an animator, found by its name, in and out; nothing when its controller has no such layer.
    public sealed class AnimatorLayerFade {
        private readonly Animator _animator;
        private readonly string _layerName;

        private RuntimeAnimatorController _controller;
        private int _layer = -1;

        public AnimatorLayerFade(Animator animator, string layerName) {
            _animator = animator;
            _layerName = layerName;
        }

        public void Step(bool isShown, float inSeconds, float outSeconds, float deltaTime) {
            int layer = LayerIndex();
            if (layer < 0)
                return;

            float seconds = isShown ? inSeconds : outSeconds;
            float target = isShown ? 1f : 0f;
            float weight = seconds > 0f
                ? Mathf.MoveTowards(_animator.GetLayerWeight(layer), target, deltaTime / seconds)
                : target;
            _animator.SetLayerWeight(layer, weight);
        }

        // Looked up again only when the animator gets another controller.
        private int LayerIndex() {
            RuntimeAnimatorController controller = _animator.runtimeAnimatorController;
            if (controller != _controller) {
                _controller = controller;
                _layer = controller != null ? _animator.GetLayerIndex(_layerName) : -1;
            }

            return _layer;
        }
    }
}
