using UnityEngine;

namespace Features.ShipModule.Scripts.Overboard {
    // Marks a loose physical body that is not an item (no Grabbable) as one ShipOverboardItemSystem covers: it falls
    // on a platform and drifts weightless outside every platform, like an item. Its rigidbody's own gravity and damping
    // are what it gets back over a floor. While drifting it gets the items' drift damping, or its own once its owner
    // has set one (a dive rock's size class).
    [RequireComponent(typeof(Rigidbody))]
    public sealed class OverboardDriftBody : MonoBehaviour {
        public bool HasOwnDriftDamping { get; private set; }
        public float DriftLinearDamping { get; private set; }
        public float DriftAngularDamping { get; private set; }

        // Destroyed, or switched off to be used again later (the dive's rocks): it is not in space any more.
        public static bool IsGone(Rigidbody body) =>
            body == null || (body.gameObject.activeInHierarchy == false && body.TryGetComponent(out OverboardDriftBody _));

        public void SetDriftDamping(float linearDamping, float angularDamping) {
            HasOwnDriftDamping = true;
            DriftLinearDamping = linearDamping;
            DriftAngularDamping = angularDamping;
        }
    }
}
