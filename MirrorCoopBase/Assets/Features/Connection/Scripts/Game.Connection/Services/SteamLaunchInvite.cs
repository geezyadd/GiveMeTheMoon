using System;

namespace Game.Connection
{
    // An invite accepted while the game was closed: Steam starts the game with "+connect_lobby <id>". It is taken once.
    public sealed class SteamLaunchInvite
    {
        private const string CONNECT_LOBBY = "+connect_lobby";

        private bool _isTaken;

        public bool TryTake(out ulong lobbyId)
        {
            lobbyId = 0;
            if (_isTaken)
                return false;

            _isTaken = true;
            return TryFind(Environment.GetCommandLineArgs(), out lobbyId);
        }

        public static bool TryFind(string[] arguments, out ulong lobbyId)
        {
            lobbyId = 0;
            int name = Array.IndexOf(arguments, CONNECT_LOBBY);
            return name >= 0 && name + 1 < arguments.Length && ulong.TryParse(arguments[name + 1], out lobbyId) && lobbyId != 0;
        }
    }
}
