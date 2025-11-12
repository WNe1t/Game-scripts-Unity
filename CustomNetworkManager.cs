using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using Mirror;
using Steamworks;

// Manages Mirror network connection with Steam integration, handles scene switching and player spawning
public class CustomNetworkManager : NetworkManager
{
    [SerializeField] private PlayerObjectController GamePlayerPrefab;
    public List<PlayerObjectController> GamePlayers { get; } = new List<PlayerObjectController>();

    [Header("Scene Management")]
    public string menuScene = "MainMenu";
    public string gameScene = "Lobby";

    public override void OnServerAddPlayer(NetworkConnectionToClient conn)
    {
        if (SceneManager.GetActiveScene().name == gameScene)
        {
            PlayerObjectController GamePlayerInstance = Instantiate(GamePlayerPrefab);

            GamePlayerInstance.ConnectionID = conn.connectionId;
            GamePlayerInstance.PlayerIdNumber = GamePlayers.Count + 1;
            GamePlayerInstance.PlayerSteamID = (ulong)SteamMatchmaking.GetLobbyMemberByIndex(
                (CSteamID)SteamLobby.Instance.CurrentLobbyID, 
                GamePlayers.Count
            );

            NetworkServer.AddPlayerForConnection(conn, GamePlayerInstance.gameObject);
        }
    }

    public override void OnStartHost()
    {
        base.OnStartHost();
        if (SceneManager.GetActiveScene().name != gameScene)
        {
            ServerChangeScene(gameScene);
        }
    }

    public override void OnStopHost()
    {
        base.OnStopHost();
        SceneManager.LoadScene(menuScene);
    }

    public override void OnStopClient()
    {
        base.OnStopClient();
        SceneManager.LoadScene(menuScene);
    }

    public override void OnClientDisconnect()
    {
        base.OnClientDisconnect();
        SceneManager.LoadScene(menuScene);
    }
}