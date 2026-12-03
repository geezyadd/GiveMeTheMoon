using System.Collections.Generic;
using Features.PlayerLifeModule.Scripts;

namespace Features.ContractModule.Scripts.Server {
    // Server: counts the live players among the bodies the server has, as the pirates' senses tell the living.
    public sealed class ContractCrewCount : IContractCrewCount {
        private readonly IPlayerBodyRegistry _playerBodyRegistry;

        public ContractCrewCount(IPlayerBodyRegistry playerBodyRegistry) =>
            _playerBodyRegistry = playerBodyRegistry;

        public int ServerAlivePlayers =>
            CountAlive(_playerBodyRegistry.ServerBodies);

        private static int CountAlive(IReadOnlyList<PlayerLifeBody> bodies) {
            int alive = 0;
            for (int i = 0; i < bodies.Count; i++) {
                PlayerLifeBody body = bodies[i];
                if (body != null && body.LifeState == PlayerLifeState.Alive)
                    alive++;
            }

            return alive;
        }
    }
}
