using Features.CharacterMovableModule.Scripts;
using Mirror;
using UnityEngine;

namespace Features.PirateModule.Body {
    // On the server: hands the pirate's movement its controls, so the server simulates the body the way an owner
    // simulates a player's (CharacterMovableBase.SetServerInput).
    public sealed class PirateBodyDriver : NetworkBehaviour {
        [SerializeField] private CharacterMovableBase _movable;

        private readonly PirateMovementControls _controls = new();

        public override void OnStartServer() =>
            _movable.SetServerInput(_controls);

        public override void OnStopServer() =>
            _movable.SetServerInput(null);
    }
}
