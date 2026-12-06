using Features.WatcherModule.Configuration;
using Features.WatcherModule.Core;
using UnityEngine;
using Zenject;

namespace Features.WatcherModule.Body {
    // Every peer, cosmetic: moves the tail's IK target (a ChainIK constraint of the model's Animation Rigging rig) on a
    // damped spring toward the tail's rest place on the body. The spring runs in the space of the watcher's parent (the
    // ship), so the ship's own flight drags nothing: only the watcher's own turns and dashes swing the tail. (A
    // DampedTransform chain damps the bones in world space: on a ship flying tens of m/s it left the tail bones metres
    // behind and the skin stretched into a long spike.)
    public sealed class WatcherTailLag : MonoBehaviour {
        [Tooltip("The tail tip's rest place, a child of the pelvis (follows the body's animation).")]
        [SerializeField] private Transform _rest;
        [Tooltip("The ChainIK constraint's target the tail tip reaches for.")]
        [SerializeField] private Transform _target;
        [Tooltip("The watcher's root: the spring runs in its parent's space.")]
        [SerializeField] private Transform _body;

        private IWatcherTailSpringRule _watcherTailSpringRule;
        private WatcherConfiguration _watcherConfiguration;
        private Vector3 _tip;
        private Vector3 _velocity;

        [Inject]
        private void InjectDependencies(IWatcherTailSpringRule watcherTailSpringRule, WatcherConfiguration watcherConfiguration) {
            _watcherTailSpringRule = watcherTailSpringRule;
            _watcherConfiguration = watcherConfiguration;
        }

        private void OnEnable() {
            _tip = ToSpace(_rest.position);
            _velocity = Vector3.zero;
        }

        // Before the animator and its rig run this frame: the target is where the tip should reach.
        private void Update() {
            float deltaTime = Time.deltaTime;
            if (deltaTime <= 0f)
                return;

            WatcherTailSpringLimits limits = new(_watcherConfiguration.TailStiffness, _watcherConfiguration.TailDamping,
                _watcherConfiguration.TailMaxLag);
            _watcherTailSpringRule.Step(ref _tip, ref _velocity, ToSpace(_rest.position), limits, deltaTime);
            _target.position = FromSpace(_tip);
        }

        private Vector3 ToSpace(Vector3 world) =>
            _body.parent != null ? _body.parent.InverseTransformPoint(world) : world;

        private Vector3 FromSpace(Vector3 point) =>
            _body.parent != null ? _body.parent.TransformPoint(point) : point;
    }
}
