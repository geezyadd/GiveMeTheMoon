#if UNITY_EDITOR || DEVELOPMENT_BUILD
using Features.ConfirmDialogModule;
using Features.LobbyModule.Scripts;
using Features.MenuModule.Scripts;
using Game.Connection;
using Mirror;
using TMPro;
using Tests.Shared;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Tests.Coop.Shared {
    // The menu and HUD steps a player takes to join and leave a direct-IP session, with the port and name the
    // coop test gives each process.
    public static class CoopSessionActions {
        public static void PrepareDirect(ushort port, string playerName) {
            ConnectionNetworkManager manager = SessionQueries.NetworkManager;
            manager.GetComponent<TelepathyTransport>().port = port;
            ConnectionAuthenticator authenticator = (ConnectionAuthenticator)manager.authenticator;
            authenticator.PlayerName = playerName;
            authenticator.UsesSteamIdentity = false;
        }

        public static void JoinThroughMenu(string address) {
            MenuSessionViewBase menu = Object.FindAnyObjectByType<MenuSessionViewBase>();
            menu.GetComponentInChildren<TMP_InputField>(true).text = address;
            menu.OnJoinClicked.Invoke();
        }

        // Leave, then Yes in the "Are you sure?" dialog.
        public static void LeaveThroughHud() {
            Object.FindAnyObjectByType<LeaveSessionViewBase>().OnLeaveClicked.Invoke();
            SessionQueries.Resolve<IConfirmDialogService>().Answer(true);
        }

        public static bool IsClientInLobby() {
            if (NetworkClient.isConnected == false || NetworkClient.ready == false || NetworkClient.connection.isAuthenticated == false)
                return false;

            ConnectionNetworkManager manager = SessionQueries.NetworkManager;
            bool isLobbyActive = SceneManager.GetActiveScene().name == manager.LobbySceneName;
            return isLobbyActive && manager.IsMapLoaded && SessionQueries.LocalPlayer != null;
        }

        public static bool IsRejectedInMenu() =>
            SessionQueries.Resolve<ConnectionRejectModel>().HasRejection && SessionQueries.IsBackInMenu();

        public static bool IsRejectTextShown(ConnectionRejectReason reason) {
            string expected = SessionQueries.Resolve<IConnectionRejectMessages>().Describe(reason);
            foreach (TMP_Text text in Object.FindAnyObjectByType<MenuSessionViewBase>().GetComponentsInChildren<TMP_Text>()) {
                if (text.isActiveAndEnabled && text.text == expected)
                    return true;
            }

            return false;
        }
    }
}
#endif
