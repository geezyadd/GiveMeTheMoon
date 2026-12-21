using System;
using Features.NetworkModelModule.Scripts;
using Mirror;

namespace Features.RunLogModule.Contracts {
    // A peer's diary of a run, for comparing runs and finding what went wrong: the server's has everything, a client's
    // only what that client sees. Every call is ignored while no run is being written (the lobby). Details are "key=value" pairs; the numbers come out the same on every machine.
    public interface IRunLog {
        // One line: something that happened.
        public void Write(string what, FormattableString details);
        public void Write(string what, PlayerKey player, FormattableString details);
        public void Write(string what, NetworkConnectionToClient player, FormattableString details);

        // Something is not as it should be: a "problem" line, counted by kind in the run's summary.
        public void Problem(string kind, PlayerKey player, FormattableString details);
        public void Problem(string kind, NetworkConnectionToClient player, FormattableString details);

        // Adds to a player's counter, for what is too frequent for a line of its own: the player's status line shows
        // what was added since the last one, the run's summary the total.
        public void Count(string what, PlayerKey player, float amount = 1f);
        public void Count(string what, NetworkConnectionToClient player, float amount = 1f);
    }
}
