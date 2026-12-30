using Mirror;
using Zenject;

namespace Features.NewYearModule {
    // Carries the host's choice to the other peers. It is on the player, so it is there in the lobby and in a run, and one
    // who joins later has it at once.
    public sealed class NewYearSync : NetworkBehaviour {
        [SyncVar(hook = nameof(OnSynced))] private bool _isOn;

        private NewYearModel _model;

        [Inject]
        private void InjectDependencies(NewYearModel model) =>
            _model = model;

        public override void OnStartServer() {
            _isOn = _model.IsOn;
            _model.Changed += ServerTake;
        }

        public override void OnStopServer() =>
            _model.Changed -= ServerTake;

        public override void OnStartClient() =>
            Follow();

        private void ServerTake() =>
            _isOn = _model.IsOn;

        private void OnSynced(bool previous, bool current) =>
            Follow();

        // The host's model is where it comes from.
        private void Follow() {
            if (isServer == false && _model != null)
                _model.IsOn = _isOn;
        }
    }
}
