using Features.GrabModule.Scripts;
using Features.NetworkModelModule.Scripts;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.PoiChallengeModule {
    // The lobby's test challenge: one press of the interact key on the button completes it, credited to the presser.
    public sealed class PoiTestChallengeButton : InteractableBase {
        [SerializeField] private PoiChallenge _challenge;

        private IPlayerIdentityService _playerIdentityService;

        [Inject]
        private void InjectDependencies(IPlayerIdentityService playerIdentityService) =>
            _playerIdentityService = playerIdentityService;

        public override bool CanUse(NetworkIdentity user, GrabController grab) =>
            _challenge.State.IsCompleted == false;

        public override void ServerUse(NetworkIdentity user, GrabController grab) =>
            _challenge.ServerComplete(_playerIdentityService.GetKey(user.connectionToClient));
    }
}
