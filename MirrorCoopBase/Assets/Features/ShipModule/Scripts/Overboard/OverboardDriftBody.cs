using UnityEngine;

namespace Features.ShipModule.Scripts.Overboard {
    // Marks a loose physical body that is not an item (no Grabbable) as one ShipOverboardItemSystem covers: it falls
    // on a platform and drifts weightless outside every platform, like an item. Its rigidbody's own gravity and damping
    // are what it gets back over a floor.
    [RequireComponent(typeof(Rigidbody))]
    public sealed class OverboardDriftBody : MonoBehaviour {
    }
}
