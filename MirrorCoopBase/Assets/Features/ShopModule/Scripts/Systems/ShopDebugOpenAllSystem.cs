#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using Features.DebugModule.Contracts;
using Features.DiveModule.Progress.Generated;
using Features.GameFlowStateMachineModule.Scripts;
using Features.GameFlowStateMachineModule.Scripts.States;
using Features.ShopModule.Scripts.Data;
using Zenject;

namespace Features.ShopModule.Scripts.Systems {
    // Debug only: the debug window's "Open all shop items" action asks the server to open every rock tier of the shop's
    // stock; it works from a client too.
    public sealed class ShopDebugOpenAllSystem : IInitializable, IDisposable {
        private const string LABEL = "Open all shop items";
        private const string DESCRIPTION = "Opens every tier of the shop for the whole crew until the run ends. Items still cost money and are bought in the tree's order.";
        private const string NOT_IN_SESSION_REASON = "Only in a running session.";
        private const string NO_DIVE_REASON = "Only in a dive: elsewhere everything is on sale.";
        private const string ALREADY_OPEN_REASON = "Everything is open already.";

        private readonly IGameFlowStateMachineService _gameFlowStateMachineService;
        private readonly IReadOnlyDiveProgressModel _progress;
        private readonly ShopDebugOpenAllRequestEventClass _shopDebugOpenAllRequestEventClass;
        private readonly IDebugActionRegistry _debugActionRegistry;

        private IDisposable _registration;

        public ShopDebugOpenAllSystem(
            IGameFlowStateMachineService gameFlowStateMachineService,
            IReadOnlyDiveProgressModel progress,
            ShopDebugOpenAllRequestEventClass shopDebugOpenAllRequestEventClass,
            IDebugActionRegistry debugActionRegistry) {
            _gameFlowStateMachineService = gameFlowStateMachineService;
            _progress = progress;
            _shopDebugOpenAllRequestEventClass = shopDebugOpenAllRequestEventClass;
            _debugActionRegistry = debugActionRegistry;
        }

        public void Initialize() =>
            _registration = _debugActionRegistry.Register(new DebugActionDefinition(
                DebugSections.UPGRADES,
                LABEL,
                DESCRIPTION,
                ReadUnavailableReason,
                _shopDebugOpenAllRequestEventClass.InvokeOpenAllRequested));

        public void Dispose() =>
            _registration.Dispose();

        private string ReadUnavailableReason() {
            bool isInSession = _gameFlowStateMachineService.CurrentStateType == typeof(SessionGameFlowState) && _gameFlowStateMachineService.IsTransitioning == false;
            if (isInSession == false)
                return NOT_IN_SESSION_REASON;

            if (_progress.IsAvailable == false)
                return NO_DIVE_REASON;

            return _progress.OpenTier == int.MaxValue ? ALREADY_OPEN_REASON : null;
        }
    }
}
#endif
