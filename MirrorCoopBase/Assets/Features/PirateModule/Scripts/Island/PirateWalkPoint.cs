using UnityEngine;

namespace Features.PirateModule.Island {
    // A spot on the pirate island where a pirate may stand: it appears at one and walks only between them.
    public sealed class PirateWalkPoint : MonoBehaviour {
        public Vector3 Position => transform.position;
        public Quaternion Rotation => transform.rotation;
    }
}
