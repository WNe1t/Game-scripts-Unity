using UnityEngine;
using Steamworks;
using TMPro;

// Displays lobby information in the lobby list UI
// Shows lobby name and player count, handles join lobby action

public class LobbyDataEntry : MonoBehaviour
{
    [Header("Lobby Data")]
    public CSteamID lobbyID;
    public string lobbyName;
    public TextMeshProUGUI lobbyNameText;
    
    [Header("Player Count Display")]
    public TextMeshProUGUI playerCountText;

    public void SetLobbyData()
    {
        if (lobbyName == "")
        {
            lobbyNameText.text = "Null";
        }
        else
        {
            lobbyNameText.text = lobbyName;
        }
        
        UpdatePlayerCountDisplay();
    }
    
    private void UpdatePlayerCountDisplay()
    {
        if (playerCountText != null)
        {
            int currentPlayers = SteamMatchmaking.GetNumLobbyMembers(lobbyID);
            playerCountText.text = $"{currentPlayers}";
        }
    }
    
    public int GetCurrentPlayerCount()
    {
        return SteamMatchmaking.GetNumLobbyMembers(lobbyID);
    }

    public void JoinLobby()
    {
        SteamLobby.Instance.JoinLobby(lobbyID);
    }
}