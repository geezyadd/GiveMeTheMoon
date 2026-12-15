namespace Features.WeaponModule.Scripts.Feel {
    // A melee weapon whose blows the holder's body plays as an animation: how many blows it has shown (one more on each)
    // and whether one is under way (from its wind-up to the end of its return); how many have landed on something (one
    // more on each) and how long the body holds still when one lands (the hit stop).
    public interface IMeleeBlowSource {
        int BlowCount { get; }

        bool IsBlowing { get; }

        int LandedCount { get; }

        float HitStopSeconds { get; }
    }
}
