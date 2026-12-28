using Features.CharacterMovableModule.Scripts.Landing;

namespace Features.GrappleModule {
    // The somersault a body flying to its rock ends the flight with: begun a set time before the rock, it is upright just
    // before the feet touch, then the knees give in. Once per hook, if the flight's plan (RockFlightPlan) has one. A flight
    // planned as a hop is a leap from its start instead, and one with a flight pose only comes down on its feet; the landing is the same. Only the pose: how
    // the body flies is the rope's and the plant's.
    public sealed class RockSomersault {
        private const float NoWalk = 0.01f;

        private double _pullTime = double.NaN;
        private float _landedSeconds;
        private bool _isSpent;

        // One physics step. secondsLeft: to the rock, 0 while the rope does not pull yet.
        public void Step(FloorLanding landing, in Flight flight, RockFlightPlan plan, GrappleConfiguration configuration, float deltaTime) {
            if (flight.IsPlanted == false) {
                landing.Clear();
                _pullTime = double.NaN;
                return;
            }

            if (flight.PullTime.Equals(_pullTime) == false) {
                _pullTime = flight.PullTime;
                _isSpent = false;
                landing.Clear();
            }

            if (landing.IsLanded)
                Stand(landing, flight.Walk, configuration, deltaTime);
            else if (landing.IsApproaching)
                TurnOver(landing, flight, configuration, deltaTime);
            else
                Begin(landing, flight, plan, configuration);
        }

        private void Stand(FloorLanding landing, float walk, GrappleConfiguration configuration, float deltaTime) {
            _landedSeconds += deltaTime;
            if (walk > NoWalk || _landedSeconds >= configuration.RockLandSeconds)
                landing.Clear();
        }

        // It comes round right at the rock, however the flight's speed changes on the way.
        private void TurnOver(FloorLanding landing, in Flight flight, GrappleConfiguration configuration, float deltaTime) {
            if (flight.IsStanding) {
                landing.Land(FloorLandingEnd.Stand);
                _landedSeconds = 0f;
                return;
            }

            float share = flight.SecondsLeft > deltaTime ? deltaTime / flight.SecondsLeft : 1f;
            landing.FlipShare += (1f - landing.FlipShare) * share;
            bool isOpen = landing.IsFlip == false
                ? flight.SecondsLeft <= configuration.RockHopSettleSeconds
                : landing.FlipShare >= FloorFlipTurn.UprightShare;
            if (isOpen)
                landing.Settle();
        }

        private void Begin(FloorLanding landing, in Flight flight, RockFlightPlan plan, GrappleConfiguration configuration) {
            if (_isSpent || flight.IsStanding || flight.SecondsLeft <= 0f)
                return;

            if (plan.IsHopOf(flight.PullTime)) {
                _isSpent = true;
                landing.Hop(flight.FacingYaw);
                return;
            }

            if (plan.HasPose && plan.IsFor(flight.PullTime)) {
                if (flight.SecondsLeft > configuration.PlantLandingTurnSeconds)
                    return;

                _isSpent = true;
                landing.Approach(false, flight.FacingYaw);
                return;
            }

            if (plan.HasSomersault == false || flight.SecondsLeft > configuration.RockFlipSeconds)
                return;

            _isSpent = true;
            landing.Approach(true, flight.FacingYaw);
            landing.FlipSeconds = flight.SecondsLeft;
        }

        // The flight to the rock now.
        public readonly struct Flight {
            public bool IsPlanted { get; }
            public bool IsStanding { get; }
            // Tells one hook from another.
            public double PullTime { get; }
            public float SecondsLeft { get; }
            public float FacingYaw { get; }
            // How much the player walks over the rock, 0 to 1.
            public float Walk { get; }

            public Flight(bool isPlanted, bool isStanding, double pullTime, float secondsLeft, float facingYaw, float walk) {
                IsPlanted = isPlanted;
                IsStanding = isStanding;
                PullTime = pullTime;
                SecondsLeft = secondsLeft;
                FacingYaw = facingYaw;
                Walk = walk;
            }
        }
    }
}
