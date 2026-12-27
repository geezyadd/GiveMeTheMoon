using Features.ScreenShakeModule;
using Features.VfxModule;
using UnityEngine;

namespace Features.PlaneModule {
    // The pilot's peer: a rock passed closely shakes the view and gives off dust. Looks out to all sides of the plane, square
    // to its course, so it answers right as the rock is beside it.
    public sealed class PlaneNearMiss {
        private const int SIDES = 12;

        private readonly PlaneNearMissSettings _settings;
        private readonly LayerMask _solid;
        private readonly IVfxService _vfx;
        private readonly IScreenShakeService _screenShake;
        private readonly RaycastHit[] _hits = new RaycastHit[16];
        private float _nextTime;

        public PlaneNearMiss(PlaneNearMissSettings settings, LayerMask solid, IVfxService vfx, IScreenShakeService screenShake) {
            _settings = settings;
            _solid = solid;
            _vfx = vfx;
            _screenShake = screenShake;
        }

        // A physics step of the plane in flight.
        public void Step(Rigidbody plane, Vector3 velocity) {
            if (Time.time < _nextTime || velocity.magnitude < _settings.FromSpeed)
                return;

            float nearest = float.MaxValue;
            RaycastHit passed = default;
            for (int i = 0; i < SIDES; i++) {
                float angle = i * 2f * Mathf.PI / SIDES;
                Vector2 side = new(Mathf.Cos(angle), Mathf.Sin(angle));
                float hull = HullAt(side, _settings.Hull);
                if (TryFind(plane, plane.rotation * side, hull + _settings.Reach, out RaycastHit hit) && hit.distance - hull < nearest) {
                    nearest = hit.distance - hull;
                    passed = hit;
                }
            }

            // Inside the hull it is a hit and not a miss.
            if (nearest <= 0f || nearest > _settings.Reach)
                return;

            _nextTime = Time.time + _settings.PauseSeconds;
            float strength = Mathf.Lerp(1f, _settings.LeastStrength, nearest / _settings.Reach);
            _screenShake.Shake(_settings.Shake, strength);
            _vfx.Play(_settings.Dust, passed.point, Quaternion.LookRotation(velocity.normalized + passed.normal * 0.5f), strength);
        }

        // How far the hull, an ellipse seen from behind, reaches to this side.
        public static float HullAt(Vector2 side, Vector2 hull) =>
            1f / new Vector2(side.x / hull.x, side.y / hull.y).magnitude;

        private bool TryFind(Rigidbody plane, Vector3 direction, float distance, out RaycastHit nearest) {
            nearest = default;
            int count = Physics.RaycastNonAlloc(plane.position, direction, _hits, distance, _solid, QueryTriggerInteraction.Ignore);
            bool isFound = false;
            for (int i = 0; i < count; i++) {
                if (_hits[i].rigidbody == plane || isFound && _hits[i].distance >= nearest.distance)
                    continue;

                nearest = _hits[i];
                isFound = true;
            }

            return isFound;
        }
    }
}
