using Features.ShipModule.Scripts.Contracts;
using UnityEngine;
using Zenject;

namespace Features.ShipModule.Scripts.Overboard {
    // A piece of ground a player can drift away from when the ship is not flying (the lobby's floor, its test platform,
    // a station's deck): its space is its floors' live bounds widened like the ship's volume (ShipOverboardRule), so
    // it follows a moving platform. A player put back after drifting too far appears at the return point. In a scene
    // with a context it adds itself to the area registry; a station pad is spawned without one, and the overboard
    // system takes its area from the current pad instead.
    public sealed class OverboardArea : MonoBehaviour {
        [Tooltip("The colliders of the floor players stand on here.")]
        [SerializeField] private Collider[] _floors = new Collider[0];
        [Tooltip("Where a player who drifted too far is put back. Empty: the standing ship's deck spawn point.")]
        [SerializeField] private Transform _returnPoint;
        [Tooltip("A box with gravity at every point, whatever is under it, in this object's axes: a place of its own with nowhere to drift (a mini-game's level). Size 0: only the floors count.")]
        [SerializeField] private Bounds _gravitySpace;
        [Tooltip("The trigger that knows the loose bodies near this area. Empty: the server checks every loose body all the time while this area is there.")]
        [SerializeField] private OverboardBodyZone _bodyZone;
        private IComponentRegistry<OverboardArea> _registry;
        private bool _isRegistered;
        private OverboardFloorBounds _floorBounds;

        private OverboardFloorBounds FloorBounds => _floorBounds ??= new OverboardFloorBounds(_floors);

        public OverboardBodyZone BodyZone => _bodyZone;
        public bool HasReturnPoint => _returnPoint != null;
        public Pose ReturnPose => new(_returnPoint.position, _returnPoint.rotation);
        [Inject]
        private void InjectDependencies(IComponentRegistry<OverboardArea> registry) {
            _registry = registry;
            Register();
        }

        private void OnEnable() =>
            Register();

        private void OnDisable() {
            if (_isRegistered)
                _registry.Remove(this);
            _isRegistered = false;
        }

        public bool Contains(IShipOverboardRule rule, Vector3 point) =>
            IsInGravitySpace(point) || FloorBounds.Contains(rule, point);

        public bool IsOverFloor(IShipOverboardRule rule, Vector3 point) =>
            IsInGravitySpace(point) || FloorBounds.IsOverFloor(rule, point);

        // From the point to the nearest floor's bounds, meters (0 inside them).
        public float DistanceTo(Vector3 point) =>
            FloorBounds.DistanceTo(point);

        // The bounds of all the floors together, false when none is on.
        public bool TryGetFloorBounds(out Bounds bounds) {
            bounds = default;
            bool isFound = false;
            foreach (Collider floor in _floors) {
                if (floor == null || floor.enabled == false || floor.gameObject.activeInHierarchy == false)
                    continue;

                if (isFound)
                    bounds.Encapsulate(floor.bounds);
                else
                    bounds = floor.bounds;
                isFound = true;
            }

            return isFound;
        }

        private bool IsInGravitySpace(Vector3 point) =>
            _gravitySpace.size != Vector3.zero && _gravitySpace.Contains(transform.InverseTransformPoint(point));

        private void Register() {
            if (_isRegistered || _registry == null || isActiveAndEnabled == false)
                return;

            _registry.Add(this);
            _isRegistered = true;
        }
    }
}
