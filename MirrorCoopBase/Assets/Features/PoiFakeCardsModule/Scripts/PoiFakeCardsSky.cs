using Features.PoiFakeCardsModule.Core;
using Features.TelescopeModule.Models;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.PoiFakeCardsModule {
    // Only the player at the riddle's telescope gets the answer, and only while they sit there: the server tells that
    // one peer (TargetRpc) the constellation and when it lights up, and takes it back when they get up, die, leave or
    // are thrown off, when the set changes (the new one lights after the telescope's turn) and once the riddle is
    // solved. The peer draws it only while its own player looks through this telescope.
    public sealed class PoiFakeCardsSky : NetworkBehaviour {
        [SerializeField] private PoiFakeCards _riddle;
        [SerializeField] private PoiFakeCardsSkyView _skyView;

        private readonly PoiFakeCardsSkyWatch _watch = new();

        private LocalTelescopeModel _localTelescopeModel;
        private string _constellationId;
        private double _revealStartTime;

        [Inject]
        private void InjectDependencies(LocalTelescopeModel localTelescopeModel) =>
            _localTelescopeModel = localTelescopeModel;

        private void Update() {
            if (isServer)
                ServerWatch();
            if (isClient)
                ShowOwn();
        }

        private void ServerWatch() {
            NetworkIdentity observer = _riddle.Telescope.Observer;
            PoiFakeCardsSkyChange change = _watch.Step(observer != null ? observer.netId : PoiFakeCardsSkyWatch.NOBODY, _riddle.ServerRunningSet);
            if (TryGetConnection(change.HideFrom, out NetworkConnectionToClient hideFrom))
                TargetHide(hideFrom);
            if (TryGetConnection(change.ShowTo, out NetworkConnectionToClient showTo))
                TargetShow(showTo, _riddle.ServerAnswerId, _riddle.ServerRevealStart(NetworkTime.time));
        }

        private static bool TryGetConnection(uint playerNetId, out NetworkConnectionToClient connection) {
            connection = null;
            if (playerNetId == PoiFakeCardsSkyWatch.NOBODY || NetworkServer.spawned.TryGetValue(playerNetId, out NetworkIdentity player) == false)
                return false;

            connection = player.connectionToClient;
            return connection != null;
        }

        private void ShowOwn() {
            bool isSeated = _constellationId != null && ReferenceEquals(_localTelescopeModel.Current, _riddle.Telescope);
            if (isSeated && _skyView.IsLit == false)
                _skyView.Show(_constellationId, _revealStartTime);
            else if (isSeated == false && _skyView.IsLit)
                _skyView.Hide();
        }

        [TargetRpc]
        private void TargetShow(NetworkConnectionToClient target, string constellationId, double revealStartTime) {
            _constellationId = constellationId;
            _revealStartTime = revealStartTime;
            if (_skyView.IsLit)
                _skyView.Show(constellationId, revealStartTime);
        }

        [TargetRpc]
        private void TargetHide(NetworkConnectionToClient target) {
            _constellationId = null;
            _skyView.Hide();
        }
    }
}
