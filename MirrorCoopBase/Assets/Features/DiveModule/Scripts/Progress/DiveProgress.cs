using System;
using System.Collections.Generic;
using Features.DebugModule.Contracts;
using Features.DiveModule.Progress.Generated;
using Features.DiveModule.Sectors;
using Features.NetworkModelModule.Scripts;
using Features.RunLogModule.Contracts;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.DiveModule.Progress {
    // The server's record of the crew's way through a dive: every broken rock gives experience to the players who hit it,
    // and the shop's tier follows the player who has the most, whose experience is the synced one (the light flies from the
    // rock to the shop on every peer). Every earned coin moves the ship's bar.
    // A found blueprint opens the shop's nodes that wait for it.
    public sealed class DiveProgress : DiveProgressBridge {
        [SerializeField] private DiveStockTrail _trail;

        private readonly DiveCrewExperience _crewExperience = new();

        private DiveProgressConfiguration _configuration;
        private DiveSectorsConfiguration _sectors;
        private IRunLog _runLog;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        private IDebugActionRegistry _debugActions;
        private IDisposable _debugAction;
        private Debugging.DiveSectorJump _debugJump;
        private IPlayerIdentityService _debugIdentities;

        [Inject]
        private void InjectDebugActions(IDebugActionRegistry debugActions, Debugging.DiveSectorJump debugJump,
            IPlayerIdentityService debugIdentities) {
            _debugActions = debugActions;
            _debugIdentities = debugIdentities;
            _debugJump = debugJump;
        }
#endif

        [Inject]
        private void InjectDependencies(DiveProgressConfiguration configuration, DiveSectorsConfiguration sectors, IRunLog runLog) {
            _sectors = sectors;
            _configuration = configuration;
            _runLog = runLog;
        }

        public override void OnStartServer() {
            base.OnStartServer();
            _crewExperience.Clear();
            ServerSetState(new DiveProgressState { OpenTier = _configuration.StartTier, Earned = 0, Experience = 0, Blueprints = 0, Crew = 1 });
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            _debugAction = _debugActions.Register(new DebugActionDefinition(DebugSections.UPGRADES, "Give a blueprint",
                "The crew has found the next blueprint, as if the mini-game was won. Only the host.", () => null,
                () => ServerAddBlueprint(transform.position)));
            _debugJump.Attach(this);
#endif
        }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        public override void OnStopServer() {
            _debugAction?.Dispose();
            _debugJump?.Detach(this);
            base.OnStopServer();
        }

        // For tests: everything the sectors before this one open is open, as if every player had broken their rocks.
        [Server]
        public void ServerReachSector(int sector, int blueprints) {
            int steps = _sectors.StepsBefore(sector);
            if (steps == 0)
                return;

            DiveProgressState state = State;
            int[] totals = _sectors.TierExperience;
            foreach (NetworkConnectionToClient connection in NetworkServer.connections.Values)
                if (connection.identity != null)
                    _crewExperience.RaiseTo(_debugIdentities.GetKey(connection), totals[steps - 1]);

            state.Experience = Mathf.Max(state.Experience, totals[steps - 1]);
            state.OpenTier = Mathf.Max(state.OpenTier, DiveExperienceRule.TierAt(totals, _configuration.StartTier, state.Experience));
            state.Blueprints = Mathf.Max(state.Blueprints, blueprints);
            ServerSetState(state);
        }
#endif

        [Server]
        public void ServerAddExperience(PlayerKey player, int amount, Vector3 from) {
            if (amount <= 0)
                return;

            int own = _crewExperience.Add(player, amount);
            _runLog.Count("experience", player, amount);
            // Only the player who has the most moves the shop.
            if (own <= State.Experience)
                return;

            DiveProgressState state = State;
            int before = state.OpenTier;
            state.Experience = own;
            state.OpenTier = Mathf.Max(before,
                DiveExperienceRule.TierAt(_sectors.TierExperience, _configuration.StartTier, state.Experience));
            ServerSetState(state);
            if (state.OpenTier == before)
                return;

            _runLog.Write("tier_opened", player, $"tier={state.OpenTier} experience={state.Experience} earned={state.Earned}");
            RpcFlyTrail(from);
        }

        // For a save: every player's own experience, by the stable key.
        public IReadOnlyDictionary<string, int> ServerExperienceByPlayer => _crewExperience.ByPlayer;

        [Server]
        public void ServerRestoreExperience(IEnumerable<KeyValuePair<string, int>> byPlayer) =>
            _crewExperience.Set(byPlayer);

        // The light flies to the shop from where it was found.
        [Server]
        public void ServerAddBlueprint(Vector3 from) {
            if (State.Blueprints == int.MaxValue)
                return;

            ServerSetBlueprints(State.Blueprints + 1);
            _runLog.Write("blueprint_found", $"count={State.Blueprints}");
            RpcFlyTrail(from);
        }

        // For tests: the whole stock at once, with no rock broken and no blueprint found.
        [Server]
        public void ServerOpenAllTiers() {
            DiveProgressState state = State;
            state.OpenTier = int.MaxValue;
            state.Blueprints = int.MaxValue;
            ServerSetState(state);
        }

        [Server]
        public void ServerAddEarned(long amount) {
            if (amount > 0)
                ServerSetEarned((int)Mathf.Min(int.MaxValue, State.Earned + amount));
        }

        [ClientRpc]
        private void RpcFlyTrail(Vector3 from) =>
            _trail.Fly(from);
    }
}
