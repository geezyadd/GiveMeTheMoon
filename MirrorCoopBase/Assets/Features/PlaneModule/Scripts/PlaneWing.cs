using UnityEngine;

namespace Features.PlaneModule {
    // One wing of the plane. Broken off, it flies away as a piece of debris with the rockets under it.
    public sealed class PlaneWing : MonoBehaviour {
        [SerializeField] private PlaneDebris _debris;
        [Tooltip("Stays on the plane and goes off with the wing.")]
        [SerializeField] private Collider _collider;
        [Tooltip("The rockets hanging under it.")]
        [SerializeField] private Transform[] _rockets;

        public Collider Collider => _collider;
        public Transform[] Rockets => _rockets;
        public bool IsLost { get; private set; }

        public void BreakOff(PlaneDebrisMotion motion, PlaneBurstPace pace, float seconds, PlaneDissolveSettings dissolve) {
            IsLost = true;
            _collider.enabled = false;
            foreach (Transform rocket in _rockets)
                rocket.SetParent(transform, true);

            _debris.Fly(motion, pace, seconds, dissolve);
        }
    }
}
