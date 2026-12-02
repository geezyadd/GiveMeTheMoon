namespace Features.PoiEyeModule.Core {
    // The eye's numbers besides the signal times (PoiEyeConfiguration): the circles, the aim at a player without the
    // mark, and the shot.
    public readonly struct PoiEyeSettings {
        // How long after red begins the circles are put down, s (red reaches a client a little later).
        public float CircleDelaySeconds { get; }
        public float CircleRadius { get; }
        public float AimSeconds { get; }
        // From the choice of a target to the shot leaving the eye, s.
        public float FlashSeconds { get; }
        public float ShotSpeed { get; }
        // How far in front of the target, on the eye's side, the blast goes off, m.
        public float BlastAheadDistance { get; }
        // Everyone this close to the blast's centre counts as reached by its wave, m.
        public float WaveReach { get; }

        public PoiEyeSettings(float circleDelaySeconds, float circleRadius, float aimSeconds, float flashSeconds, float shotSpeed, float blastAheadDistance,
                              float waveReach) {
            CircleDelaySeconds = circleDelaySeconds;
            CircleRadius = circleRadius;
            AimSeconds = aimSeconds;
            FlashSeconds = flashSeconds;
            ShotSpeed = shotSpeed;
            BlastAheadDistance = blastAheadDistance;
            WaveReach = waveReach;
        }
    }
}
