#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.Collections.Generic;
using Features.DebugModule.Contracts;
using Mirror;
using Zenject;

namespace Features.DiveModule.Debugging {
    // Debug only, host: the debug window's "Rocks have physics" checkbox. Off, every rock there is now stands frozen
    // where it is and does not turn, to see what the rocks' physics and scripts cost. A rock that comes later (a
    // broken one's pieces) moves as usual until the checkbox is used again.
    public sealed class DiveRockPhysicsDebugSystem : IInitializable, IDisposable {
        private const string LABEL = "Rocks have physics";
        private const string DESCRIPTION = "Off: every rock stands still where it is, does not turn and cannot be pushed. You can still hook to it, stand on it and break it.";
        private const string HOST_ONLY_REASON = "Only the host.";
        private const string NO_ROCKS_REASON = "Only in a dive: there are no rocks here.";

        private readonly IDebugActionRegistry _debugActionRegistry;
        private readonly DiveRockRegistry _rocks;

        private IDisposable _registration;

        public DiveRockPhysicsDebugSystem(IDebugActionRegistry debugActionRegistry, DiveRockRegistry rocks) {
            _debugActionRegistry = debugActionRegistry;
            _rocks = rocks;
        }

        public void Initialize() =>
            _registration = _debugActionRegistry.Register(new DebugActionDefinition(DebugSections.FLIGHT, LABEL, DESCRIPTION,
                ReadUnavailableReason, ReadIsOn, SetOn));

        public void Dispose() =>
            _registration.Dispose();

        private string ReadUnavailableReason() {
            if (NetworkServer.active == false)
                return HOST_ONLY_REASON;

            return _rocks.Rocks.Count == 0 ? NO_ROCKS_REASON : null;
        }

        // Asked of the oldest rock, so a new dive with new rocks starts with the physics on.
        private bool ReadIsOn() =>
            _rocks.Rocks.Count == 0 || _rocks.Rocks[0].Rest.IsFrozen == false;

        private void SetOn(bool isOn) {
            IReadOnlyList<DiveAsteroidHealth> rocks = _rocks.Rocks;
            for (int i = 0; i < rocks.Count; i++)
                rocks[i].Rest.ServerSetFrozen(isOn == false);
        }
    }
}
#endif
