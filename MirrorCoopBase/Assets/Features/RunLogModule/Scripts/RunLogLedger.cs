using System;

namespace Features.RunLogModule {
    // Whether an amount changes only by what was written down: the amount against the sum of the known incomes and
    // expenses since the start. A difference is told once, after it has lasted a moment, and then taken as it is.
    public struct RunLogLedger {
        // What happens in one frame may be counted a little before or after the amount changes.
        private const float LAST_SECONDS = 1f;
        // The start of a run empties the pockets and sets the crew's money.
        private const float SETTLE_SECONDS = 5f;
        private const double LEAST_DIFFERENCE = 0.5d;

        private double _unwritten;
        private float _wrongSeconds;
        private float _age;

        public bool TryFindDifference(double amount, double writtenDown, float deltaTime, out double difference) {
            double unwritten = amount - writtenDown;
            difference = unwritten - _unwritten;
            _age += deltaTime;
            if (_age < SETTLE_SECONDS) {
                _unwritten = unwritten;
                return false;
            }

            _wrongSeconds = Math.Abs(difference) > LEAST_DIFFERENCE ? _wrongSeconds + deltaTime : 0f;
            if (_wrongSeconds < LAST_SECONDS)
                return false;

            _unwritten = unwritten;
            _wrongSeconds = 0f;
            return true;
        }
    }
}
