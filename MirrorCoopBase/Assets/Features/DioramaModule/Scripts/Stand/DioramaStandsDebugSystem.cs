#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.Collections.Generic;
using Features.DebugModule.Contracts;
using Mirror;
using Zenject;

namespace Features.DioramaModule.Stand {
    // Debug only: the debug window's checkboxes for the toy television and for each game without its cartridge.
    public sealed class DioramaStandsDebugSystem : IInitializable, IDisposable {
        private const string TOY_LABEL = "Television with the toy ship";
        private const string TOY_DESCRIPTION = "On: the test television to look into stands on the trader's platform. The host's checkbox, for the whole crew.";
        private const string GAME_DESCRIPTION = "On: this game runs on the console's television without its cartridge and gives no blueprint. One at a time; the host's checkbox, for the whole crew.";
        private const string NOT_HOST_REASON = "Only the host.";
        // In the order of the console's games.
        private static readonly string[] GAME_LABELS = { "Mini-game: claw", "Mini-game: cube", "Mini-game: maze" };

        private readonly IDebugActionRegistry _debugActionRegistry;
        private readonly DioramaStandsModel _model;

        private readonly List<IDisposable> _registrations = new();

        public DioramaStandsDebugSystem(IDebugActionRegistry debugActionRegistry, DioramaStandsModel model) {
            _debugActionRegistry = debugActionRegistry;
            _model = model;
        }

        public void Initialize() {
            Register(TOY_LABEL, TOY_DESCRIPTION, () => _model.IsOn, isOn => _model.IsOn = isOn);
            for (int i = 0; i < GAME_LABELS.Length; i++) {
                int game = i;
                Register(GAME_LABELS[i], GAME_DESCRIPTION, () => _model.Game == game,
                    isOn => _model.Game = isOn ? game : DioramaStandsModel.NO_GAME);
            }
        }

        public void Dispose() {
            foreach (IDisposable registration in _registrations)
                registration.Dispose();
        }

        private void Register(string label, string description, Func<bool> read, Action<bool> write) =>
            _registrations.Add(_debugActionRegistry.Register(new DebugActionDefinition(DebugSections.FLIGHT, label, description,
                ReadUnavailableReason, read, write)));

        private static string ReadUnavailableReason() =>
            NetworkServer.active ? null : NOT_HOST_REASON;
    }
}
#endif
