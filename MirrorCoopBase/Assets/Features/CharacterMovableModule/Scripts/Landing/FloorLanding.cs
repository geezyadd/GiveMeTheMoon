namespace Features.CharacterMovableModule.Scripts.Landing {
    // A body coming down on a floor after a flight: approaching it (feet first, or through a somersault that ends on the
    // feet), then landed for a moment. FloorLandingWatch sets it on every peer; the pose, the animation and the rope read it.
    public sealed class FloorLanding {
        public bool IsApproaching { get; private set; }
        public bool IsLanded { get; private set; }
        public bool IsActive => IsApproaching || IsLanded;
        // Fast enough: it goes over in a somersault before it lands.
        public bool IsFlip { get; private set; }
        public bool IsFlipping => IsApproaching && IsFlip;
        // How much of the somersault is done, 0 to 1.
        public float FlipShare { get; set; }
        // Where it faces meanwhile, degrees around the up axis; null: where it looks.
        public float? FacingYaw { get; private set; }
        // The landing's own animation is on: it starts a moment before the touchdown, so the knees give in right on it.
        public bool IsSettling { get; private set; }
        // Grows by one on every such start.
        public int SettleCount { get; private set; }

        // Something carries the body somewhere else (a rope hooked to a rock): no floor on the way counts. Set by whoever
        // carries it.
        public bool IsBoundElsewhere { get; set; }

        // Something still lifts the body up over the floor's edge: no floor counts yet. Set by whoever lifts it.
        public bool IsClimbing { get; set; }

        // Whoever lifted the body lets it go into this arc onto the floor; the somersault takes the whole of it.
        public FloorThrow? Thrown { get; private set; }

        public void Throw(FloorThrow arc) =>
            Thrown = arc;

        public void Approach(bool isFlip, float? facingYaw) {
            IsApproaching = true;
            IsLanded = false;
            IsFlip = isFlip;
            FlipShare = 0f;
            FacingYaw = facingYaw;
            IsSettling = false;
        }

        public void Settle() {
            if (IsSettling)
                return;

            IsSettling = true;
            SettleCount++;
        }

        public void Land() {
            IsApproaching = false;
            IsLanded = true;
            Thrown = null;
            Settle();
        }

        public void Clear() {
            IsApproaching = false;
            IsLanded = false;
            IsFlip = false;
            FlipShare = 0f;
            FacingYaw = null;
            Thrown = null;
            IsSettling = false;
        }
    }
}
