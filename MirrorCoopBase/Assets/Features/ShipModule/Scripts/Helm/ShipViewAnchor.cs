using UnityEngine;

namespace Features.ShipModule.Scripts.Helm {
    // The middle of the pilot's view of the whole ship. It turns with the ship's heading only, so the view stays level
    // while the ship rocks and banks.
    public sealed class ShipViewAnchor : MonoBehaviour {
        private void LateUpdate() =>
            transform.rotation = Quaternion.Euler(0f, transform.parent.eulerAngles.y, 0f);
    }
}
