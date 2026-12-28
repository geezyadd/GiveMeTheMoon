using UnityEngine;

namespace Features.CharacterMovableModule.Scripts.Landing {
    // A body coming down on a floor after a flight: approaching it (feet first, or through a somersault that ends on the
    // feet), then landed for a moment. FloorLandingWatch sets it on every peer; the pose, the animation and the rope read it.
    public sealed class FloorLanding {
        private bool _isHop;

        public bool IsApproaching { get; private set; }
        public bool IsLanded { get; private set; }
        public bool IsActive => IsApproaching || IsLanded;
        // Fast enough: it goes over in a somersault before it lands.
        public bool IsFlip { get; private set; }
        public bool IsFlipping => IsApproaching && IsFlip;
        // Grows by one on every somersault.
        public int FlipCount { get; private set; }
        // The somersault's animation turns the body over itself. Set by whoever shows it.
        public bool IsTurnedByClip { get; set; }
        // What the landed body does now; a slide goes over into a run.
        public FloorLandingEnd End { get; private set; }
        public bool IsSliding => IsLanded && End == FloorLandingEnd.Slide;
        // The end of a somersault that goes over into a slide: the body lies down already, a moment before the touchdown.
        public bool IsSlidingIn { get; private set; }
        // How fast the keys turn the slide, degrees per second.
        public float SlideTurnPerSecond { get; set; }
        // How hard the slide is braked now, metres per second squared.
        public float SlideBraking { get; set; }
        // The legs run with the speed that is left, unless the player walks.
        public bool IsRunningOut => IsLanded && End == FloorLandingEnd.Run;
        // A short jump over to a rock: the body leaps off the back leg and lands on the front one, with no somersault.
        public bool IsHopping => IsApproaching && _isHop;
        // Grows by one on every such jump.
        public int HopCount { get; private set; }
        // Where such a jump goes, in the world; zero: not known. Set by whoever flies the body there.
        public Vector3 HopDirection { get; set; }
        // How long the somersault takes, seconds.
        public float FlipSeconds { get; set; }
        // How much of the somersault or the hop is done, 0 to 1.
        public float FlipShare { get; set; }
        // Where it faces meanwhile, degrees around the up axis; null: where it looks.
        public float? FacingYaw { get; private set; }
        // The animation of a landing that ends standing is on: it starts a moment before the touchdown, so the knees give in right on it.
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

        public void Hop(float? facingYaw) {
            Approach(false, facingYaw);
            _isHop = true;
            HopCount++;
        }

        public void Approach(bool isFlip, float? facingYaw) {
            IsApproaching = true;
            _isHop = false;
            IsLanded = false;
            IsSlidingIn = false;
            IsFlip = isFlip;
            IsTurnedByClip = false;
            if (isFlip)
                FlipCount++;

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

        public void SlideIn() =>
            IsSlidingIn = true;

        public void Land(FloorLandingEnd end) {
            IsApproaching = false;
            IsSlidingIn = false;
            IsLanded = true;
            Thrown = null;
            End = end;
            if (end == FloorLandingEnd.Stand)
                Settle();
            else
                IsSettling = false;
        }

        // The slide was turned: the body faces along it.
        public void Face(float yaw) =>
            FacingYaw = yaw;

        // The slide is over: the body gets up and runs on.
        public void GoOn(FloorLandingEnd end) =>
            End = end;

        public void Clear() {
            IsApproaching = false;
            IsSlidingIn = false;
            IsLanded = false;
            IsFlip = false;
            _isHop = false;
            FlipShare = 0f;
            FacingYaw = null;
            Thrown = null;
            IsSettling = false;
        }
    }
}
