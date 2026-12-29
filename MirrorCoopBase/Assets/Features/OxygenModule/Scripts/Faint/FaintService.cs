using System.Collections.Generic;
using Features.PlayerLifeModule.Scripts;
using Features.RunLogModule.Contracts;

namespace Features.OxygenModule.Scripts {
    // Server: a player about to die of the lack of air faints instead while there is a crewmate to help. They come to with
    // any air in the tank (a crewmate's, CrewmateAirShare, or a bubble's) and die when the time is up or nobody is
    // left to help.
    public sealed class FaintService {
        private readonly IPlayerBodyRegistry _bodies;
        private readonly OxygenConfiguration _configuration;
        private readonly IRunLog _runLog;

        public FaintService(IPlayerBodyRegistry bodies, OxygenConfiguration configuration, IRunLog runLog) {
            _bodies = bodies;
            _configuration = configuration;
            _runLog = runLog;
        }

        public bool ServerTryFaint(PlayerLifeBody body) {
            if (_configuration.FaintSeconds <= 0f || HasHelper(body) == false)
                return false;

            body.ServerFaint();
            _runLog.Write("fainted", body.Key, $"seconds={_configuration.FaintSeconds:0}");
            return true;
        }

        // How long a player holds on with an empty tank: longer with nobody to help them once they faint.
        public float GraceSecondsOf(PlayerLifeBody body) =>
            _configuration.FaintSeconds > 0f && HasHelper(body) ? _configuration.GraceSeconds : _configuration.AloneGraceSeconds;

        // Gives how long the player has been unconscious.
        public float ServerStep(PlayerLifeBody body, float oxygen, float faintedSeconds, float deltaTime) {
            if (OxygenRule.IsEmpty(oxygen) == false) {
                _runLog.Write("came_to", body.Key, $"after={faintedSeconds:0.0} air={oxygen:0.0}");
                body.Damageable.ServerRestore();
                return 0f;
            }

            float seconds = faintedSeconds + deltaTime;
            if (seconds >= _configuration.FaintSeconds || HasHelper(body) == false)
                body.Damageable.ServerKill(DamageType.Suffocation);

            return seconds;
        }

        // The dead count: they are back in a moment.
        private bool HasHelper(PlayerLifeBody fainting) {
            IReadOnlyList<PlayerLifeBody> bodies = _bodies.ServerBodies;
            for (int i = 0; i < bodies.Count; i++) {
                PlayerLifeBody body = bodies[i];
                if (body != null && body != fainting && body.IsFainted == false)
                    return true;
            }

            return false;
        }
    }
}
