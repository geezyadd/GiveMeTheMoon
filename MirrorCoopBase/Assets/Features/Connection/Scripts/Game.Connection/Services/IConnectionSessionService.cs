using System;
using System.Threading.Tasks;

namespace Game.Connection
{
    public interface IConnectionSessionService
    {
        bool IsInLobby { get; }
        // A host or a join is starting or a session runs on this peer: a new one is refused until it is over.
        bool IsSessionActive { get; }
        event Action OnMapReady;
        Task HostAsync();
        Task JoinAsync(string address);
        Task HostSteamAsync();
        Task JoinSteamAsync(ulong lobbyId);
        Task StopToMenuAsync();
        bool CanStartGame { get; }
        void StartGame();
        bool ReturnToLobby();
    }
}
