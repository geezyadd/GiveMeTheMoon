using UnityEngine;

namespace Features.ShipModule.Scripts.Overboard {
    // The bounds of an area's floors as they are now, read from the colliders once a physics step or frame however many
    // bodies ask: the dive's platforms have about a hundred floors, and a moving platform's go with it.
    public sealed class OverboardFloorBounds {
        private readonly Collider[] _floors;
        // The floors that are on, and every floor there is: the distance counts those that are off too.
        private readonly Bounds[] _on;
        private readonly Bounds[] _every;
        private int _onCount;
        private int _everyCount;
        private Bounds _all;
        private int _readFrame = -1;
        private float _readStep = -1f;

        public OverboardFloorBounds(Collider[] floors) {
            _floors = floors;
            _on = new Bounds[floors.Length];
            _every = new Bounds[floors.Length];
        }

        public bool Contains(IShipOverboardRule rule, Vector3 point) {
            ReadOnce();
            for (int i = 0; i < _onCount; i++)
                if (rule.IsInArea(_on[i], point))
                    return true;
            return false;
        }

        public bool IsOverFloor(IShipOverboardRule rule, Vector3 point) {
            ReadOnce();
            if (IsBesideAll(point))
                return false;

            for (int i = 0; i < _onCount; i++)
                if (rule.IsOverFloor(_on[i], point))
                    return true;
            return false;
        }

        // From the point to the nearest floor's bounds, meters (0 inside them).
        public float DistanceTo(Vector3 point) {
            ReadOnce();
            float nearest = float.PositiveInfinity;
            for (int i = 0; i < _everyCount; i++)
                nearest = Mathf.Min(nearest, _every[i].SqrDistance(point));
            return Mathf.Sqrt(nearest);
        }

        // Over a floor is inside its bounds horizontally, so a point beside all of them together is over none.
        private bool IsBesideAll(Vector3 point) =>
            _onCount == 0 || point.x < _all.min.x || point.x > _all.max.x || point.z < _all.min.z || point.z > _all.max.z;

        private void ReadOnce() {
            bool isRead = Application.isPlaying && _readFrame == Time.frameCount && _readStep == Time.fixedTime;
            if (isRead)
                return;

            _readFrame = Time.frameCount;
            _readStep = Time.fixedTime;
            _onCount = 0;
            _everyCount = 0;
            foreach (Collider floor in _floors) {
                if (floor == null)
                    continue;

                Bounds bounds = floor.bounds;
                _every[_everyCount++] = bounds;
                if (floor.enabled == false)
                    continue;

                if (_onCount == 0)
                    _all = bounds;
                else
                    _all.Encapsulate(bounds);
                _on[_onCount++] = bounds;
            }
        }
    }
}
