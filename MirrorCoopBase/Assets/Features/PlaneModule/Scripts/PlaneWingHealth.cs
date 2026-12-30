using UnityEngine;

namespace Features.PlaneModule {
    // The server's count of what the wings of one plane still take. It is seen only as the smoke of a worn wing.
    public sealed class PlaneWingHealth {
        private readonly PlaneDamageSettings _settings;
        private float _whole;
        private float _left;
        private float _right;
        private double _leftSafeUntil;
        private double _rightSafeUntil;

        public PlaneWingHealth(PlaneDamageSettings settings, float whole) {
            _settings = settings;
            Restore(whole);
        }

        // A new plane whose wings take this much each.
        public void Restore(float whole) {
            _whole = whole;
            _left = whole;
            _right = whole;
            _leftSafeUntil = double.NegativeInfinity;
            _rightSafeUntil = double.NegativeInfinity;
        }

        // True when the wing has nothing left.
        public bool Damage(PlaneWingSides side, float rockSize, double time) =>
            side == PlaneWingSides.Left
                ? Damage(ref _left, ref _leftSafeUntil, rockSize, time)
                : Damage(ref _right, ref _rightSafeUntil, rockSize, time);

        // 0: whole, 1: nothing left.
        public float WornShare(PlaneWingSides side) =>
            1f - Mathf.Clamp01((side == PlaneWingSides.Left ? _left : _right) / _whole);

        private bool Damage(ref float health, ref double safeUntil, float rockSize, double time) {
            if (time >= safeUntil) {
                health -= rockSize * _settings.WingDamagePerMetre;
                safeUntil = time + _settings.WingSafeSeconds;
            }

            return health <= 0f;
        }
    }
}
