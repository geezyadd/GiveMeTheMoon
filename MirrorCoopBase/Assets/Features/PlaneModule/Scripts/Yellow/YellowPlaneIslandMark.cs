using Features.CharacterMovableModule.Scripts;
using Features.CharacterMovableModule.Scripts.Models;
using Features.DiveModule;
using Features.PlayerLifeModule.Scripts;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.PlaneModule.Yellow {
    // Marks the cartridge's island for the local player: from when somebody of the crew has taken the yellow plane's note until the
    // cartridge is taken, while the player is not there.
    public sealed class YellowPlaneIslandMark : MonoBehaviour {
        [SerializeField] private YellowPlane _plane;
        [SerializeField] private YellowPlaneCalls _calls;

        private PlaneConfiguration _configuration;
        private DiveIslandMarkModel _mark;
        private PlayerControlBlockModel _controlBlock;

        [Inject]
        private void InjectDependencies(PlaneConfiguration configuration, DiveIslandMarkModel mark, PlayerControlBlockModel controlBlock) {
            _configuration = configuration;
            _mark = mark;
            _controlBlock = controlBlock;
        }

        private void Update() =>
            _mark.Place = _calls.IsCrewCalled && IsLocalPlayerAway() ? _plane.IslandPosition : null;

        private void OnDisable() {
            if (_mark != null)
                _mark.Place = null;
        }

        // Not while a window has the controls.
        private bool IsLocalPlayerAway() {
            NetworkIdentity player = NetworkClient.localPlayer;
            if (player == null || _controlBlock.IsBlocked || player.TryGetComponent(out CharacterMovableBase movable) == false
                || (player.TryGetComponent(out PlayerLifeBody life) && life.LifeState == PlayerLifeState.Dead))
                return false;

            return Vector3.Distance(movable.DrivenBody.Position, _plane.IslandPosition) > _configuration.Yellow.IslandMarkBeyond;
        }
    }
}
