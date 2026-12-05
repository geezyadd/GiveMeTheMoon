using UnityEngine;

namespace Features.HandHoldModule {
    [CreateAssetMenu(
        fileName = nameof(HandHoldConfiguration) + "_Default",
        menuName = "Configurations/HandHoldModule/" + nameof(HandHoldConfiguration))]
    public sealed class HandHoldConfiguration : ScriptableObject {
        [Tooltip("Two players holding the button grip when their bodies are at most this far apart, metres.")]
        [SerializeField, Min(0f)] private float _pairRange = 1.5f;
        [Tooltip("A grip breaks when the bodies get farther apart than this, metres.")]
        [SerializeField, Min(0f)] private float _breakDistance = 3f;
        [Tooltip("The joint's rest length is the chest distance at the grip, clamped to this range, metres.")]
        [SerializeField, Min(0f)] private float _minRestDistance = 0.7f;
        [SerializeField, Min(0f)] private float _maxRestDistance = 1.2f;
        [Tooltip("Spring of the joint's soft linear limit, newtons per metre past the rest length.")]
        [SerializeField, Min(0f)] private float _limitSpring = 4000f;
        [Tooltip("Damper of the joint's soft linear limit.")]
        [SerializeField, Min(0f)] private float _limitDamper = 400f;

        public float PairRange =>
            _pairRange;

        public float BreakDistance =>
            _breakDistance;

        public float MinRestDistance =>
            _minRestDistance;

        public float MaxRestDistance =>
            _maxRestDistance;

        public float LimitSpring =>
            _limitSpring;

        public float LimitDamper =>
            _limitDamper;
    }
}
