using Features.ContractModule.Scripts.Configurations;
using UnityEngine;

namespace Features.ContractModule.Scripts.Network {
    // A place on a point's platform where a trap, a hint or decor may stand (its tag says which); the server fills the
    // slots from the variant's rules. Its pose is on the ground; the entity's pivot goes its
    // LayOutHeight above it.
    public sealed class PoiSlot : MonoBehaviour {
        [SerializeField] private PoiTag _tag;

        public PoiTag Tag => _tag;
        public Pose Pose => new(transform.position, transform.rotation);
    }
}
