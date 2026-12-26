namespace Features.CharacterMovableModule.Scripts.Landing {
    // A fast body that has left a platform's edge dives into open space: an animation turns it over by itself and leaves it
    // head first. Set by whoever shows it (PlayerAnimationModule's DivePose) on every peer; the body's pose reads it.
    public sealed class PlatformDive {
        // The animation turns the body: nothing else does.
        public bool IsActive { get; private set; }

        public void Show() =>
            IsActive = true;

        public void Clear() =>
            IsActive = false;
    }
}
