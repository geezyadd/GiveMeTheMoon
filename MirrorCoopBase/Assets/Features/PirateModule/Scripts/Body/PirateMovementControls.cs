using Features.CharacterMovableModule.Scripts.MovementControls;
using UnityEngine;

namespace Features.PirateModule.Body {
    // The controls the server simulates a pirate's body from. A pirate only stands for now: no walk, no sprint, no
    // jump, so the movement brakes it like a player who presses nothing.
    public sealed class PirateMovementControls : IMovementControls {
        public bool SprintHeld => false;
        public bool JumpHeld => false;

        public Vector3 ReadWish() =>
            Vector3.zero;

        public bool ConsumeJumpPress() =>
            false;
    }
}
