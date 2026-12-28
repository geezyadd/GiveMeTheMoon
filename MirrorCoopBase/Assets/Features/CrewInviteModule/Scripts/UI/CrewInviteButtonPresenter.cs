using System;
using Features.CrewInviteModule.Data.Generated;
using Features.CrewInviteModule.Scripts.Core;
using Features.MvpModule;
using Game.Connection;

namespace Features.CrewInviteModule.Scripts.UI {
    // Any player of the crew opens Steam's invite window from the pause menu, in the lobby and in the middle of a run. When
    // that is not possible the button says why.
    public sealed class CrewInviteButtonPresenter : PresenterBehaviour<CrewInviteButtonViewBase> {
        private readonly ICrewInviteStatusService _statusService;
        private readonly IReadOnlyCrewRosterModel _crewRosterModel;
        private readonly ISteamLobbyService _steamLobbyService;

        public CrewInviteButtonPresenter(ICrewInviteStatusService statusService, IReadOnlyCrewRosterModel crewRosterModel,
            ISteamLobbyService steamLobbyService) {
            _statusService = statusService;
            _crewRosterModel = crewRosterModel;
            _steamLobbyService = steamLobbyService;
        }

        protected override void OnViewSet() {
            View.OnInviteClicked += _steamLobbyService.OpenInviteOverlay;
            _crewRosterModel.OnChanged += Refresh;
            _steamLobbyService.OnInviteStateChanged += Refresh;
        }

        protected override void OnDisposed() {
            View.OnInviteClicked -= _steamLobbyService.OpenInviteOverlay;
            _crewRosterModel.OnChanged -= Refresh;
            _steamLobbyService.OnInviteStateChanged -= Refresh;
        }

        protected override void OnViewEnabled() =>
            Refresh();

        private void Refresh() {
            CrewInviteStatus status = _statusService.EvaluateForLocalPlayer();
            View.Show(Describe(status), status == CrewInviteStatus.Available);
        }

        private static string Describe(CrewInviteStatus status) =>
            status switch {
                CrewInviteStatus.Available => "Invite friends",
                CrewInviteStatus.CrewFull => "Crew is full",
                CrewInviteStatus.NotAtStation => "Invite: not now",
                CrewInviteStatus.NoSteam => "Invite: no Steam lobby",
                CrewInviteStatus.OverlayDisabled => "Steam overlay is off",
                _ => throw new ArgumentOutOfRangeException(nameof(status), status, "No text for this status.")
            };
    }
}
