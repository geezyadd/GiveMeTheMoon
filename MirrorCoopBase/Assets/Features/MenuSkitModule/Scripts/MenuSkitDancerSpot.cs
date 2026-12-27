using Features.ActiveRagdollModule;
using UnityEngine;

namespace Features.MenuSkitModule {
    // Keeps a ragdoll dancer on its spot: a dance pushes the body around through its feet, so each physics step the whole
    // body is pulled back sideways by a damped spring. The hover keeps its height.
    public sealed class MenuSkitDancerSpot : MonoBehaviour {
        [SerializeField] private RagdollBody _body;
        [Tooltip("Acceleration back to the spot per metre away from it, 1/s^2.")]
        [SerializeField, Min(0f)] private float _spring = 20f;
        [Tooltip("Slows the whole body's sideways speed, 1/s.")]
        [SerializeField, Min(0f)] private float _damping = 8f;

        private void FixedUpdate() {
            Vector3 offset = transform.position - _body.Root.Rigidbody.position;
            Vector3 pull = offset * _spring - _body.AverageVelocity * _damping;
            pull.y = 0f;
            _body.AddAccelerationToAll(pull);
        }
    }
}
