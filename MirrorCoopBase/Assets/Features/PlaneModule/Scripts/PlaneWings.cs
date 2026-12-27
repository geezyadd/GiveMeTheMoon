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
                _leftStubSmoke.Begin();
            if ((now & PlaneWingSides.Right) != 0)
                _rightStubSmoke.Begin();

            BreakOff(sides, planeVelocity, settings.WingSlowDown, settings);
        }

        // The plane has blown up: what is left flies on where it flew.
        public void Burst(Vector3 planeVelocity, PlaneDamageSettings settings) {
            _leftStubSmoke.LetGo();
            _rightStubSmoke.LetGo();
            BreakOff(PlaneWingSides.Both, planeVelocity * settings.BurstSpeedShare, settings.BurstSlowDown, settings);
        }

        private void BreakOff(PlaneWingSides sides, Vector3 planeVelocity, float slowDown, PlaneDamageSettings settings) {
            PlaneWingSides now = sides & ~Lost;
            Lost |= now;
            if ((now & PlaneWingSides.Left) != 0)
                BreakOff(_left, -1f, planeVelocity, slowDown, settings);
            if ((now & PlaneWingSides.Right) != 0)
                BreakOff(_right, 1f, planeVelocity, slowDown, settings);
        }

        private void BreakOff(PlaneWing wing, float side, Vector3 planeVelocity, float slowDown, PlaneDamageSettings settings) {
            Vector3 thrown = (transform.right * side + transform.up * 0.5f - transform.forward * 0.2f).normalized * settings.WingThrowSpeed;
            Vector3 tumble = (transform.forward * side - transform.right * 0.6f + transform.up * (side * 0.4f)).normalized * settings.WingTumbleDegrees;
            _rocketRack.Remove(wing.Rocket);
            wing.BreakOff(new PlaneDebrisMotion(planeVelocity + thrown, tumble, slowDown, _solid), settings.WingSeconds, _dissolve);
        }
    }
}
