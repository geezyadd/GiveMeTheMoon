using UnityEngine;

namespace Features.PlaneModule {
    // The plane's two wings: which side a hit is on and which of them are gone.
    public sealed class PlaneWings : MonoBehaviour {
        [SerializeField] private PlaneWing _left;
        [SerializeField] private PlaneWing _right;
        [SerializeField] private PlaneRocketRack _rocketRack;
        [Tooltip("Out of the stubs left on the plane.")]
        [SerializeField] private PlaneSmoke _leftStubSmoke;
        [SerializeField] private PlaneSmoke _rightStubSmoke;
        [Tooltip("Out of a wing that is worn but still on.")]
        [SerializeField] private PlaneSmoke _leftWornSmoke;
        [SerializeField] private PlaneSmoke _rightWornSmoke;

        private PlaneDissolveSettings _dissolve;
        private LayerMask _solid;

        public PlaneWingSides Lost { get; private set; }

        // How a lost wing goes away and what it bounces off.
        public void Prepare(PlaneDissolveSettings dissolve, LayerMask solid) {
            _dissolve = dissolve;
            _solid = solid;
        }

        // None: it is not a wing's collider.
        public PlaneWingSides WingOf(Collider own) {
            if (own == _left.Collider)
                return PlaneWingSides.Left;

            return own == _right.Collider ? PlaneWingSides.Right : PlaneWingSides.None;
        }

        public PlaneWingSides SideOf(Vector3 point) =>
            transform.InverseTransformPoint(point).x < 0f ? PlaneWingSides.Left : PlaneWingSides.Right;

        public Vector3 RootOf(PlaneWingSides side) =>
            side == PlaneWingSides.Left ? _left.Collider.ClosestPoint(transform.position) : _right.Collider.ClosestPoint(transform.position);

        // The plane flies on without them: they fall behind.
        public void Lose(PlaneWingSides sides, Vector3 planeVelocity, PlaneDamageSettings settings) {
            PlaneWingSides now = sides & ~Lost;
            if ((now & PlaneWingSides.Left) != 0)
                Smoke(_leftWornSmoke, _leftStubSmoke);
            if ((now & PlaneWingSides.Right) != 0)
                Smoke(_rightWornSmoke, _rightStubSmoke);

            BreakOff(sides, planeVelocity, settings.WingSlowDown, settings, null);
        }

        // The plane has blown up: what is left flies on where it flew.
        public void Burst(Vector3 planeVelocity, PlaneDamageSettings settings, PlaneBurstSettings burst) {
            _leftStubSmoke.LetGo();
            _rightStubSmoke.LetGo();
            _leftWornSmoke.LetGo();
            _rightWornSmoke.LetGo();
            BreakOff(PlaneWingSides.Both, planeVelocity * settings.BurstSpeedShare, settings.BurstSlowDown, settings, burst);
        }

        // How worn a wing is, 0 to 1.
        public void ShowWear(PlaneWingSides side, float wear, PlaneDamageSettings settings) {
            if ((Lost & side) == 0 && wear >= settings.WingSmokeFrom)
                (side == PlaneWingSides.Left ? _leftWornSmoke : _rightWornSmoke)
                    .Begin(settings.WingSmokeMost * Mathf.Lerp(0.4f, 1f, Mathf.InverseLerp(settings.WingSmokeFrom, 1f, wear)));
        }

        private static void Smoke(PlaneSmoke worn, PlaneSmoke stub) {
            worn.LetGo();
            stub.Begin();
        }

        private void BreakOff(PlaneWingSides sides, Vector3 planeVelocity, float slowDown, PlaneDamageSettings settings, PlaneBurstSettings burst) {
            PlaneWingSides now = sides & ~Lost;
            Lost |= now;
            if ((now & PlaneWingSides.Left) != 0)
                BreakOff(_left, -1f, planeVelocity, slowDown, settings, burst);
            if ((now & PlaneWingSides.Right) != 0)
                BreakOff(_right, 1f, planeVelocity, slowDown, settings, burst);
        }

        private void BreakOff(PlaneWing wing, float side, Vector3 planeVelocity, float slowDown, PlaneDamageSettings settings,
            PlaneBurstSettings burst) {
            Vector3 thrown = (transform.right * side + transform.up * 0.5f - transform.forward * 0.2f).normalized * settings.WingThrowSpeed;
            Vector3 tumble = (transform.forward * side - transform.right * 0.6f + transform.up * (side * 0.4f)).normalized * settings.WingTumbleDegrees;
            foreach (Transform rocket in wing.Rockets)
                _rocketRack.Remove(rocket);

            wing.BreakOff(new PlaneDebrisMotion(planeVelocity + thrown, tumble, slowDown, _solid),
                burst != null ? new PlaneBurstPace(burst) : null, settings.WingSeconds, _dissolve);
        }
    }
}
