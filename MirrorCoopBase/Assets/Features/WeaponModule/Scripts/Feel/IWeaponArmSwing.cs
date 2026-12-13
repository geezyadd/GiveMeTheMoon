namespace Features.WeaponModule.Scripts.Feel {
    // A weapon whose feel swings the arm that holds it (a melee blow): how far the arm is pitched off the aim now,
    // degrees; negative raises it, positive brings it down. 0 at rest.
    public interface IWeaponArmSwing {
        public float ArmPitchDegrees { get; }
    }
}
