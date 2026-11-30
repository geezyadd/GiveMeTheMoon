using System;
using System.Threading.Tasks;
using Mirror;
using UnityEngine.SceneManagement;

namespace Game.Connection
{
    public sealed class ConnectionSessionService : IConnectionSessionService
    {
        private readonly ConnectionSessionModel _model;
        private readonly ISteamLobbyService _steamLobby;
        private readonly ConnectionNetworkEvents _networkEvents;
        private readonly ConnectionRejectModel _rejectModel;
        private readonly ConnectionConfig _connectionConfig;
        private bool _isStarting;

        public bool CanStartGame => RequireNetworkManager().CanStartGame();

        public ConnectionSessionService(
            ConnectionSessionModel model,
            ISteamLobbyService steamLobby,
            ConnectionNetworkEvents networkEvents,
            ConnectionRejectModel rejectModel,
            ConnectionConfig connectionConfig)
        {
            _model = model ?? throw new ArgumentNullException(nameof(model));
            _steamLobby = steamLobby ?? throw new ArgumentNullException(nameof(steamLobby));
            _networkEvents = networkEvents ?? throw new ArgumentNullException(nameof(networkEvents));
            _rejectModel = rejectModel;
            _connectionConfig = connectionConfig;
        }

        public bool IsInLobby =>
            SceneManager.GetActiveScene().name == RequireNetworkManager().LobbySceneName;

        // One session at a time: a second join on top of the first (a Steam invite accepted while the Join button's
        // join runs) would leave the lobby, switch the transport and reload the lobby under the live connection.
        public bool IsSessionActive =>
            _isStarting || NetworkClient.active || NetworkServer.active;

        public event Action OnMapReady
        {
            add => _networkEvents.MapReady += value;
            remove => _networkEvents.MapReady -= value;
        }

        public Task HostAsync() =>
            StartSessionAsync(async () =>
            {
                ConnectionNetworkManager networkManager = RequireNetworkManager();
                PrepareDirect(networkManager);
                await networkManager.PrepareLobbySceneAsync();
                await networkManager.UnloadSceneIfLoadedAsync(networkManager.MenuSceneName);
                networkManager.StartHost();
            });

        public Task JoinAsync(string address) =>
            StartSessionAsync(async () =>
            {
                ConnectionNetworkManager networkManager = RequireNetworkManager();
                PrepareDirect(networkManager);
                networkManager.networkAddress = string.IsNullOrWhiteSpace(address) ? "localhost" : address;
                await networkManager.PrepareLobbySceneAsync();
                await networkManager.UnloadSceneIfLoadedAsync(networkManager.MenuSceneName);
                networkManager.StartClient();
            });

        public Task HostSteamAsync() =>
            StartSessionAsync(HostSteamSessionAsync);

        public Task JoinSteamAsync(ulong lobbyId) =>
            StartSessionAsync(() => JoinSteamSessionAsync(lobbyId));

        async Task StartSessionAsync(Func<Task> start)
        {
            if (IsSessionActive)
                throw new InvalidOperationException("A session is already starting or running.");

            _isStarting = true;
            try
            {
                await start();
            }
            finally
            {
                _isStarting = false;
            }
        }

        async Task HostSteamSessionAsync()
        {
            ConnectionNetworkManager networkManager = RequireNetworkManager();
            _rejectModel.Clear();
            try
            {
                await _steamLobby.CreateFriendsLobbyAsync(_connectionConfig.MaxConnections);
                networkManager.SetUseSteamTransport(true);
                networkManager.networkAddress = _steamLobby.HostSteamId.ToString();
                await networkManager.PrepareLobbySceneAsync();
                await networkManager.UnloadSceneIfLoadedAsync(networkManager.MenuSceneName);
                networkManager.StartHost();
            }
            catch
            {
                ResetSteam(networkManager);
                throw;
            }
        }

        async Task JoinSteamSessionAsync(ulong lobbyId)
        {
            ConnectionNetworkManager networkManager = RequireNetworkManager();
            _rejectModel.Clear();
            try
            {
                await _steamLobby.JoinLobbyAsync(lobbyId);
                networkManager.SetUseSteamTransport(true);
                networkManager.networkAddress = _steamLobby.HostSteamId.ToString();
                await networkManager.PrepareLobbySceneAsync();
                await networkManager.UnloadSceneIfLoadedAsync(networkManager.MenuSceneName);
                networkManager.StartClient();
            }
            catch
            {
                ResetSteam(networkManager);
                throw;
            }
        }

        public async Task StopToMenuAsync()
        {
            ConnectionNetworkManager networkManager = RequireNetworkManager();
            await networkManager.StopSessionToMenuAsync();
            ResetSteam(networkManager);
        }

        public void StartGame()
        {
            RequireNetworkManager().StartGame();
        }

        public bool ReturnToLobby()
        {
            return RequireNetworkManager().ReturnToLobby();
        }

        void PrepareDirect(ConnectionNetworkManager networkManager)
        {
            _rejectModel.Clear();
            ResetSteam(networkManager);
        }

        void ResetSteam(ConnectionNetworkManager networkManager)
        {
            _steamLobby.LeaveLobby();
            networkManager.SetUseSteamTransport(false);
        }

        ConnectionNetworkManager RequireNetworkManager()
        {
            if (_model.NetworkManager != null)
                return _model.NetworkManager;

            throw new InvalidOperationException("ConnectionSessionService: NetworkManager is not registered in ConnectionSessionModel.");
        }
    }
}
