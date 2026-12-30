using System;
using Features.DebugModule.Contracts;
using Features.DiveModule.Progress.Generated;
using Features.DiveModule.Sectors;
using Features.NetworkModelModule.Scripts;
using Features.RunLogModule.Contracts;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.DiveModule.Progress {
    // The server's record of the crew's way through a dive: every broken rock gives experience, and enough of it opens the
    // shop's next tier (the light flies from the rock to the shop on every peer), and every earned coin moves the ship's bar.
    // A found blueprint opens the shop's nodes that wait for it.
    public sealed class DiveProgress : DiveProgressBridge {
        [SerializeField] private DiveStockTrail _trail;

        private DiveProgressConfiguration _configuration;
        private DiveSectorsConfiguration _sectors;
        private IRunLog _runLog;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        private IDebugActionRegistry _debugActions;
        private IDisposable _debugAction;
        private Debugging.DiveSectorJump _debugJump;

        [Inject]
        private void InjectDebugActions(IDebugActionRegistry debugActions, Debugging.DiveSectorJump debugJump) {
            _debugActions = debugActions;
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

        // For tests: everything the sectors before this one open is open, as if the crew had broken their rocks.
        [Server]
        public void ServerReachSector(int sector, int blueprints) {
            int steps = _sectors.StepsBefore(sector);
            if (steps == 0)
                return;

            DiveProgressState state = State;
            int[] totals = _sectors.TierExperience(state.Crew);
            state.Experience = Mathf.Max(state.Experience, totals[steps - 1]);
            state.OpenTier = Mathf.Max(state.OpenTier, DiveExperienceRule.TierAt(totals, _configuration.StartTier, state.Experience));
            state.Blueprints = Mathf.Max(state.Blueprints, blueprints);
            ServerSetState(state);
        }
#endif

        [Server]
        public void ServerAddExperience(int amount, Vector3 from, PlayerKey opener) {
            if (amount <= 0)
                return;

            DiveProgressState state = State;
            int before = state.OpenTier;
            state.Experience += amount;
            state.OpenTier = Mathf.Max(before,
                DiveExperienceRule.TierAt(_sectors.TierExperience(state.Crew), _configuration.StartTier, state.Experience));
            ServerSetState(state);
            if (state.OpenTier == before)
                return;

            _runLog.Write("tier_opened", opener, $"tier={state.OpenTier} experience={state.Experience} earned={state.Earned}");
            RpcFlyTrail(from);
        }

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
