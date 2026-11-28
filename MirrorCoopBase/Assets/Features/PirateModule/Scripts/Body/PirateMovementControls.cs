using Features.CharacterMovableModule.Scripts.Drift;
using Features.CharacterMovableModule.Scripts.MovementControls;
using UnityEngine;

namespace Features.PirateModule.Body {
    // The controls the server simulates a pirate's body from, set by its brain (the behaviour tree): the walk wish
    // and, while it drifts in open space, the push back to the island. A pirate never sprints or jumps.
    public sealed class PirateMovementControls : IMovementControls, IDriftSteering {
        private Vector3 _wish;
        private Vector3 _driftPush;
        private float _driftPushScale = 1f;

        public bool SprintHeld => false;
        public bool JumpHeld => false;

        public Vector3 ReadWish() =>
            _wish;

        public bool ConsumeJumpPress() =>
            false;

        public Vector3 ReadDriftPush() =>
            _driftPush;

        public float DriftPushScale => _driftPushScale;

        public void SetDriftPushScale(float scale) =>
            _driftPushScale = Mathf.Max(0f, scale);

        // The walk direction in world axes, flat, at most one long (its length is the share of the walk speed).
        public void SetWish(Vector3 wish) {
            wish.y = 0f;
            _wish = Vector3.ClampMagnitude(wish, 1f);
        }

        public void SetDriftPush(Vector3 push) =>
            _driftPush = Vector3.ClampMagnitude(push, 1f);

        public void Stop() {
            _wish = Vector3.zero;
            _driftPush = Vector3.zero;
        }
    }
}
