using UnityEngine;

namespace Features.AbilityModule {
    // Where an ability is thrown from and where it goes off.
    public readonly struct AbilityAim {
        public Vector3 Origin { get; }
        public Vector3 Direction { get; }
        public float Distance { get; }
        public Vector3 Point => Origin + Direction * Distance;

        public AbilityAim(Vector3 origin, Vector3 direction, float distance) {
            Origin = origin;
            Direction = direction;
            Distance = distance;
        }
    }
}
