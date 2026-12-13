namespace Features.WeaponModule.Scripts.Feel {
    // A weapon whose feel swings the arm that holds it (a melee blow): how far the arm is pitched off the aim now,
    // degrees (negative raises it, positive brings it down, 0 at rest), and how far it reaches as a share of its usual
    // reach (below 1 the elbow bends, above 1 it straightens; 1 at rest), and how far the wrist turns the hand on top
    // of the arm, pitched round the weapon's right axis through the palm (same signs).
    public interface IWeaponArmSwing {
        public float ArmPitchDegrees { get; }

        public float ArmReachScale { get; }

        public float WristPitchDegrees { get; }
    }
}
