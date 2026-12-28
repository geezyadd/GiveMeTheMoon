using Features.CharacterMovableModule.Scripts;
using Features.DioramaModule.Cartridge;
using Features.GrappleModule;
using Features.PlayerLifeModule.Scripts;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.PlaneModule.Yellow {
    // On the server: sends the circling yellow plane from the island to the shop once the players there are ready
    // (YellowPlaneStayRule), and calls it back for whoever is left on the island.
    public sealed class YellowPlaneStay : MonoBehaviour {
        [SerializeField] private YellowPlane _plane;
        [Tooltip("The plane waits until somebody has taken it from the island.")]
        [SerializeField] private DioramaCartridge _cartridge;

        private PlaneConfiguration _configuration;
        private float _waitedSeconds;
        private float? _secondsToWait;

        [Inject]
        private void InjectDependencies(PlaneConfiguration configuration) =>
            _configuration = configuration;

        private void Update() {
            if (NetworkServer.active == false)
                return;

            CountPlayers(out int near, out int aboard);
            YellowPlaneSettings settings = _configuration.Yellow;
            float? secondsToWait = null;
            if (_plane.IsCircling)
                secondsToWait = YellowPlaneStayRule.SecondsToLeave(near, aboard, _cartridge.IsOnIsland, settings);
            else if (_plane.IsFlying == false && near > 0)
                secondsToWait = settings.ComeBackSeconds;

            // Something has changed: the wait starts over.
            if (secondsToWait != _secondsToWait)
                _waitedSeconds = 0f;
            _secondsToWait = secondsToWait;
            if (secondsToWait == null)
                return;

            _waitedSeconds += Time.deltaTime;
            if (_waitedSeconds < secondsToWait)
                return;

            _secondsToWait = null;
            if (_plane.IsCircling)
                _plane.ServerLeaveIsland();
            else
                _plane.ServerFlyToIsland();
        }

        private void CountPlayers(out int near, out int aboard) {
            near = 0;
            aboard = 0;
            foreach (NetworkConnectionToClient connection in NetworkServer.connections.Values) {
                NetworkIdentity player = connection.identity;
                if (player == null || player.TryGetComponent(out CharacterMovableBase movable) == false || IsDead(player)
                    || Vector3.Distance(movable.DrivenBody.Position, _plane.IslandPosition) > _configuration.Yellow.CrewDistance)
                    continue;

                near++;
                if (player.TryGetComponent(out PlayerGrapple grapple) && grapple.Anchor.IsPlanted && grapple.Anchor.TargetNetId == _plane.netId)
                    aboard++;
            }
        }

        private static bool IsDead(NetworkIdentity player) =>
            player.TryGetComponent(out PlayerLifeBody life) && life.LifeState == PlayerLifeState.Dead;
    }
}
