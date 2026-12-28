using Features.WeaponModule.Scripts.Feel;
using UnityEngine;

namespace Features.PlaneModule {
    // The frame of the plane gun's effects: there is no floor under a flying plane, so nothing lands on one.
    public sealed class OpenSpaceFeelFloor : IWeaponFeelFloor {
        public Transform Frame { get; }

        public OpenSpaceFeelFloor(Transform frame) =>
            Frame = frame;

        public bool TryGetFloorHeight(Vector3 framePoint, out float floorHeight) {
            floorHeight = 0f;
            return false;
        }
    }
}
