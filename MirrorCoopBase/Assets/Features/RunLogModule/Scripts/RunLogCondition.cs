namespace Features.RunLogModule {
    // Something wrong that counts only once it has lasted for a while: told once when it does and once when it is over.
    public struct RunLogCondition {
        private bool _isTold;

        // How long it has held; right after its end, how long it held, seconds.
        public float Seconds { get; private set; }

        public RunLogConditionChange Step(bool holds, float deltaTime, float afterSeconds) {
            if (holds == false) {
                if (_isTold) {
                    _isTold = false;
                    return RunLogConditionChange.Ended;
                }

                Seconds = 0f;
                return RunLogConditionChange.None;
            }

            // The time of the last one is still kept right after its end.
            bool isStale = _isTold == false && Seconds >= afterSeconds;
            Seconds = isStale ? deltaTime : Seconds + deltaTime;
            if (_isTold || Seconds < afterSeconds)
                return RunLogConditionChange.None;

            _isTold = true;
            return RunLogConditionChange.Began;
        }
    }
}
