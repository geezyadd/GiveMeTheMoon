using UnityEngine;

namespace Features.SettingsModule.Video {
    // Picks the render scale from the video card's frame time: down at once by as many steps as it takes, back up one step
    // at a time once there is time to spare. Between the two limits nothing changes, so it does not swing.
    public sealed class DynamicResolution {
        private const float SMOOTHING = 0.1f;
        // One long hitch must not drop the picture to the lowest scale.
        private const float MOST_BUDGETS_COUNTED = 2f;

        private readonly DynamicResolutionOptions _options;
        private float _averageMilliseconds;
        private float _lateSeconds;
        private float _spareSeconds;

        public DynamicResolution(DynamicResolutionOptions options) =>
            _options = options;

        // To draw at now, never above the player's own.
        public float Scale { get; private set; } = 1f;

        public void Reset(float scale) {
            Scale = scale;
            _averageMilliseconds = 0f;
            _lateSeconds = _spareSeconds = 0f;
        }

        // Chosen scale: the player's render scale, the highest allowed. True: the scale has changed.
        public bool Step(float gpuMilliseconds, float budgetMilliseconds, float chosenScale, float deltaTime) {
            if (gpuMilliseconds <= 0f || budgetMilliseconds <= 0f)
                return false;

            gpuMilliseconds = Mathf.Min(gpuMilliseconds, budgetMilliseconds * MOST_BUDGETS_COUNTED);
            _averageMilliseconds = _averageMilliseconds <= 0f
                ? gpuMilliseconds
                : Mathf.Lerp(_averageMilliseconds, gpuMilliseconds, SMOOTHING);

            float lowest = Mathf.Min(_options.MinScale, chosenScale);
            float limit = budgetMilliseconds * _options.LowerAbove;
            _lateSeconds = _averageMilliseconds > limit && Scale > lowest ? _lateSeconds + deltaTime : 0f;
            if (_lateSeconds >= _options.LowerSeconds)
                return Change(FittingScale(lowest, limit));

            float next = Mathf.Min(Scale + _options.Step, chosenScale);
            bool hasSpareTime = Scale < chosenScale && CostAt(next) < budgetMilliseconds * _options.RaiseBelow;
            _spareSeconds = hasSpareTime ? _spareSeconds + deltaTime : 0f;
            return _spareSeconds >= _options.RaiseSeconds && Change(next);
        }

        private float FittingScale(float lowest, float limitMilliseconds) {
            float scale = Scale;
            do
                scale = Mathf.Max(scale - _options.Step, lowest);
            while (scale > lowest && CostAt(scale) > limitMilliseconds);

            return scale;
        }

        // As if the whole frame cost by the pixel: a guess, the next frames correct it.
        private float CostAt(float scale) =>
            _averageMilliseconds * (scale * scale) / (Scale * Scale);

        private bool Change(float scale) {
            _averageMilliseconds = CostAt(scale);
            Scale = scale;
            _lateSeconds = _spareSeconds = 0f;
            return true;
        }
    }
}
