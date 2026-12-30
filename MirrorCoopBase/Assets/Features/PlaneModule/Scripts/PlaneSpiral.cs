using UnityEngine;

namespace Features.PlaneModule {
    // The flight without a wing: the plane keeps rolling over to the lost side while its nose pulls up, which winds its way
    // into a corkscrew. The pilot has no say in it.
    public sealed class PlaneSpiral {
        private readonly Vector3 _startRates;
        private readonly Vector3 _rates;
        private readonly float _buildUpSeconds;
        private float _seconds;

        // The start rates are how it turned before, degrees a second around its own axes.
        public PlaneSpiral(PlaneDamageSettings settings, PlaneWingSides lost, Vector3 startRates) {
            _rates = RatesOf(settings, lost);
            _startRates = startRates;
            _buildUpSeconds = settings.SpiralBuildUpSeconds;
        }

        // Degrees a second around the plane's own axes; a roll to the left is plus.
        public static Vector3 RatesOf(PlaneDamageSettings settings, PlaneWingSides lost) =>
            new(-settings.SpiralPitchDegrees, 0f, lost == PlaneWingSides.Right ? -settings.SpiralRollDegrees : settings.SpiralRollDegrees);

        public Quaternion Step(Quaternion rotation, float deltaTime) {
            _seconds += deltaTime;
            return Turn(rotation, Vector3.Lerp(_startRates, _rates, Mathf.SmoothStep(0f, 1f, _seconds / _buildUpSeconds)), deltaTime);
        }

        public static Quaternion Turn(Quaternion rotation, Vector3 rates, float deltaTime) =>
            rotation * Quaternion.AngleAxis(rates.magnitude * deltaTime, rates);
    }
}
