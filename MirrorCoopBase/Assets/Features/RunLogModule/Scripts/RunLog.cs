using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using Features.NetworkModelModule.Scripts;
using Features.RunLogModule.Contracts;
using Mirror;

namespace Features.RunLogModule {
    // Writes the lines of the run that is on: the seconds since its start, what happened, to whom, the details.
    public sealed class RunLog : IRunLog {
        private readonly RunLogFile _file;
        private readonly RunLogCounters _counters;
        private readonly IPlayerIdentityService _identity;
        private readonly IPlayerNameSource _names;
        private readonly Dictionary<string, string> _nameByKey = new();
        private readonly Stopwatch _sinceStart = new();

        public RunLog(RunLogFile file, RunLogCounters counters, IPlayerIdentityService identity, IPlayerNameSource names) {
            _file = file;
            _counters = counters;
            _identity = identity;
            _names = names;
        }

        public bool IsOpen { get; private set; }
        public float Seconds => (float)_sinceStart.Elapsed.TotalSeconds;

        public void Open() {
            _counters.Clear();
            _nameByKey.Clear();
            _sinceStart.Restart();
            _file.Open(DateTime.Now);
            IsOpen = true;
        }

        public void Close() {
            IsOpen = false;
            _file.Close();
        }

        // Remembers the name, so a player who has left is still called by it.
        public void Introduce(PlayerKey player, NetworkConnectionToClient connection) {
            string name = connection != null ? _names.GetAuthenticatedName(connection) : null;
            _nameByKey[player.Id] = string.IsNullOrEmpty(name) ? player.Id : name.Replace('"', '\'');
        }

        public void Write(string what, FormattableString details) =>
            WriteLine(what, string.Empty, details);

        public void Write(string what, PlayerKey player, FormattableString details) =>
            WriteLine(what, $" player=\"{NameOf(player)}\"", details);

        public void Write(string what, NetworkConnectionToClient player, FormattableString details) {
            if (IsOpen)
                Write(what, KeyOf(player), details);
        }

        public void Count(string what, PlayerKey player, float amount = 1f) {
            if (IsOpen && player.IsEmpty == false)
                _counters.Add(player.Id, what, amount);
        }

        public void Count(string what, NetworkConnectionToClient player, float amount = 1f) {
            if (IsOpen)
                Count(what, KeyOf(player), amount);
        }

        private PlayerKey KeyOf(NetworkConnectionToClient player) =>
            player != null ? _identity.GetKey(player) : default;

        private string NameOf(PlayerKey player) =>
            player.IsEmpty ? "nobody" : _nameByKey.TryGetValue(player.Id, out string name) ? name : player.Id;

        private void WriteLine(string what, string player, FormattableString details) {
            if (IsOpen == false)
                return;

            string seconds = Seconds.ToString("0.0", CultureInfo.InvariantCulture);
            _file.WriteLine($"t={seconds} {what}{player} {details.ToString(CultureInfo.InvariantCulture)}");
        }
    }
}
