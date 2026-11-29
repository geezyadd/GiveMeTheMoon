using Features.CharacterMovableModule.Scripts;
using Mirror;
using UnityEngine;

namespace Features.PirateModule.Body {
    // On the server: hands the pirate's movement its controls, so the server simulates the body the way an owner
    // simulates a player's (CharacterMovableBase.SetServerInput), and lets the brain steer it.
    public sealed class PirateBodyDriver : NetworkBehaviour {
        [SerializeField] private CharacterMovableBase _movable;

        private readonly PirateMovementControls _controls = new();

        public PirateMovementControls Controls => _controls;
        public Vector3 Position => _movable.DrivenBody.Position;
        public bool IsKnockedDown => _movable.IsKnockedDown;

        public override void OnStartServer() =>
            _movable.SetServerInput(_controls);

        public override void OnStopServer() {
            _controls.Stop();
            _movable.SetServerInput(null);
        }

        // Turns the body toward a world direction (only its flat part counts).
        [Server]
        public void LookAlong(Vector3 direction) {
            direction.y = 0f;
            if (direction.sqrMagnitude < 0.0001f)
                return;

            _movable.SetServerLook(Quaternion.LookRotation(direction.normalized, Vector3.up).eulerAngles.y);
        }
    }
}
