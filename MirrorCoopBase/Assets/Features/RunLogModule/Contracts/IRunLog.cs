using System;
using Features.NetworkModelModule.Scripts;
using Mirror;

namespace Features.RunLogModule.Contracts {
    // The server's diary of a run, for comparing runs later. Every call is ignored while no run is being written (the
    // lobby, a client). Details are "key=value" pairs; the numbers come out the same on every machine.
    public interface IRunLog {
        // One line: something that happened.
        public void Write(string what, FormattableString details);
        public void Write(string what, PlayerKey player, FormattableString details);
        public void Write(string what, NetworkConnectionToClient player, FormattableString details);

        // Adds to a player's counter, for what is too frequent for a line of its own: the player's status line shows
        // what was added since the last one, the run's summary the total.
        public void Count(string what, PlayerKey player, float amount = 1f);
        public void Count(string what, NetworkConnectionToClient player, float amount = 1f);
    }
}
