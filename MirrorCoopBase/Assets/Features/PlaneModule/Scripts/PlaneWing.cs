using UnityEngine;

namespace Features.PlaneModule {
    // One wing of the plane. Broken off, it flies away as a piece of debris with the rocket under it.
    public sealed class PlaneWing : MonoBehaviour {
        [SerializeField] private PlaneDebris _debris;
        [Tooltip("Stays on the plane and goes off with the wing.")]
        [SerializeField] private Collider _collider;
        [Tooltip("The rocket hanging under it.")]
        [SerializeField] private Transform _rocket;

        public Collider Collider => _collider;
        public Transform Rocket => _rocket;
        public bool IsLost { get; private set; }

        public void BreakOff(PlaneDebrisMotion motion, PlaneBurstPace pace, float seconds, PlaneDissolveSettings dissolve) {
            IsLost = true;
            _collider.enabled = false;
            _rocket.SetParent(transform, true);
            _debris.Fly(motion, pace, seconds, dissolve);
        }
    }
}
