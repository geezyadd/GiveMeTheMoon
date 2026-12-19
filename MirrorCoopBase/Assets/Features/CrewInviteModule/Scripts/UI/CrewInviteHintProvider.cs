using System;
using System.Collections.Generic;
using Features.CrewInviteModule.Data.Generated;
using Features.CrewInviteModule.Scripts.Core;
using Features.CrewInviteModule.Scripts.Network;
using Features.HintModule.Contracts;
using Game.Connection;
using Zenject;

namespace Features.CrewInviteModule.Scripts.UI {
    // The "Hire crew" terminal's hint: invite, or why the player cannot.
    public sealed class CrewInviteHintProvider : IHintStateProvider, IInitializable, IDisposable {
        private readonly ICrewInviteStatusService _crewInviteStatusService;
        private readonly IReadOnlyCrewRosterModel _crewRosterModel;
        private readonly ISteamLobbyService _steamLobbyService;

        public event Action OnStateChanged;

        public CrewInviteHintProvider(
            ICrewInviteStatusService crewInviteStatusService,
            IReadOnlyCrewRosterModel crewRosterModel,
            ISteamLobbyService steamLobbyService) {
            _crewInviteStatusService = crewInviteStatusService;
            _crewRosterModel = crewRosterModel;
            _steamLobbyService = steamLobbyService;
        }

        public void Initialize() {
            _crewRosterModel.OnChanged += OnInviteInputChanged;
            _steamLobbyService.OnInviteStateChanged += OnInviteInputChanged;
        }

        public void Dispose() {
            _crewRosterModel.OnChanged -= OnInviteInputChanged;
            _steamLobbyService.OnInviteStateChanged -= OnInviteInputChanged;
        }

        public bool TrySelect(InteractionHint hint, List<HintType> selected) {
            if (hint.TryGetComponent(out CrewInviteInteractable _) == false)
                return false;

            selected.Add(SelectHint(_crewInviteStatusService.EvaluateForLocalPlayer()));
            return true;
        }

        private static HintType SelectHint(CrewInviteStatus status) =>
            status switch {
                CrewInviteStatus.Available => HintType.HireCrew,
                CrewInviteStatus.CrewFull => HintType.CrewFull,
                CrewInviteStatus.NotAtStation => HintType.NotAtStation,
                CrewInviteStatus.NoSteam => HintType.SteamNotRunning,
                CrewInviteStatus.OverlayDisabled => HintType.SteamOverlayDisabled,
                _ => throw new ArgumentOutOfRangeException(nameof(status), status, "No crew invite hint for this status.")
            };

        private void OnInviteInputChanged() =>
            OnStateChanged?.Invoke();
    }
}
