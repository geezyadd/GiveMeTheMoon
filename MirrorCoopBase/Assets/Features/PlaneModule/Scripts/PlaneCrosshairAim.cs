using Features.WeaponModule.Scripts.Parts.Delivery;
using UnityEngine;

namespace Features.PlaneModule {
    // The point under the pilot's crosshair: the first thing the view's middle meets past the plane, or the far end of the
    // range. The camera stands behind the plane, so the look starts ahead of it: neither the plane nor a rock behind it
    // is aimed at.
    public sealed class PlaneCrosshairAim {
        private readonly IWeaponRaycast _raycast;
        private readonly uint _pilotBodyId;
        private readonly float _rangeMeters;
        private readonly float _startAhead;

        public PlaneCrosshairAim(IWeaponRaycast raycast, uint pilotBodyId, float rangeMeters, float startAhead) {
            _raycast = raycast;
            _pilotBodyId = pilotBodyId;
            _rangeMeters = rangeMeters;
            _startAhead = startAhead;
        }

        public Vector3 GetPoint(Transform view, Vector3 planePosition) {
            float along = Mathf.Max(Vector3.Dot(planePosition - view.position, view.forward) + _startAhead, 0f);
            Vector3 start = view.position + view.forward * along;
            return _raycast.TryRaycast(start, view.forward, _rangeMeters, _pilotBodyId, out WeaponRaycastHit hit)
                ? hit.Point
                : start + view.forward * _rangeMeters;
        }
    }
}
