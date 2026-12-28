using UnityEngine;

namespace Features.DiveModule.Places {
    // A ball round this object that the field lays no rocks into: something else has its place there.
    public sealed class DiveClearSpace : MonoBehaviour {
        [SerializeField, Min(0f)] private float _radius = 20f;

        public bool IsOff(Vector3 point, float radius) {
            float least = _radius + radius;
            return (point - transform.position).sqrMagnitude >= least * least;
        }
    }
}
