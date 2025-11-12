using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Steamworks;

// Manages lobby filtering by name search and player count
// Applies both Steam API filters and local UI filters to lobby list

public class LobbyFilter : MonoBehaviour
{
    [Header("UI Elements")]
    public TMP_InputField searchInputField;
    public Button refreshButton;
    public Button playerFilterButton;
    
    [Header("Player Filter Settings")]
    public int targetPlayerCount = 1;
    
    private bool isPlayerFilterActive = false;
    private string currentSearchText = "";
    
    private void Start()
    {
        if (refreshButton != null)
            refreshButton.onClick.AddListener(OnRefreshClicked);
            
        if (playerFilterButton != null)
            playerFilterButton.onClick.AddListener(OnPlayerFilterClicked);
            
        UpdatePlayerFilterButtonText();
    }
    
    public void OnRefreshClicked()
    {
        currentSearchText = searchInputField != null ? searchInputField.text.Trim() : "";
        
        LobbiesListManager.instance.DestroyLobbies();
        ApplySteamFilters();
        LobbiesListManager.instance.GetListOfLobbies();
    }
    
    public void OnPlayerFilterClicked()
    {
        isPlayerFilterActive = !isPlayerFilterActive;
        UpdatePlayerFilterButtonText();
        OnRefreshClicked();
    }
    
    // Applies Steam matchmaking filters before requesting lobby list
    private void ApplySteamFilters()
    {
        SteamMatchmaking.AddRequestLobbyListResultCountFilter(60);
        
        if (!string.IsNullOrEmpty(currentSearchText))
        {
            SteamMatchmaking.AddRequestLobbyListStringFilter("name", currentSearchText, ELobbyComparison.k_ELobbyComparisonEqual);
        }
        
        if (isPlayerFilterActive)
        {
            SteamMatchmaking.AddRequestLobbyListNumericalFilter("player_count", targetPlayerCount, ELobbyComparison.k_ELobbyComparisonEqual);
        }
        
        SteamMatchmaking.AddRequestLobbyListDistanceFilter(ELobbyDistanceFilter.k_ELobbyDistanceFilterWorldwide);
    }
    
    private void UpdatePlayerFilterButtonText()
    {
        if (playerFilterButton != null)
        {
            Text buttonText = playerFilterButton.GetComponentInChildren<Text>();
            TextMeshProUGUI buttonTextTMP = playerFilterButton.GetComponentInChildren<TextMeshProUGUI>();
            
            string text = isPlayerFilterActive ? $"{targetPlayerCount} " : "Player Filter";
            
            if (buttonText != null)
                buttonText.text = text;
            else if (buttonTextTMP != null)
                buttonTextTMP.text = text;
        }
    }
    
    // Applies local filters to individual lobby items (show/hide)
    public void ApplyFiltersToLobby(GameObject lobbyItem)
    {
        if (ShouldHideLobby(lobbyItem))
        {
            lobbyItem.SetActive(false);
        }
        else
        {
            lobbyItem.SetActive(true);
        }
    }
    
    private bool ShouldHideLobby(GameObject lobbyItem)
    {
        LobbyDataEntry lobbyData = lobbyItem.GetComponent<LobbyDataEntry>();
        if (lobbyData == null) return true;
        
        if (!string.IsNullOrEmpty(currentSearchText))
        {
            if (!lobbyData.lobbyName.ToLower().Contains(currentSearchText.ToLower()))
            {
                return true;
            }
        }
        
        if (isPlayerFilterActive)
        {
            int currentPlayers = lobbyData.GetCurrentPlayerCount();
            if (currentPlayers != targetPlayerCount)
            {
                return true;
            }
        }
        
        return false;
    }
    
    private void ApplyCurrentFilters()
    {
        foreach (GameObject lobbyItem in LobbiesListManager.instance.listOfLobbies)
        {
            if (lobbyItem != null)
            {
                ApplyFiltersToLobby(lobbyItem);
            }
        }
    }
    
    public void SetPlayerCountFilter(int count)
    {
        targetPlayerCount = count;
        if (isPlayerFilterActive)
        {
            UpdatePlayerFilterButtonText();
            OnRefreshClicked();
        }
    }
    
    // Updates lobby metadata with current player count (host only)
    public void UpdateLobbyData(CSteamID lobbyID)
    {
        if (Mirror.NetworkServer.active)
        {
            int playerCount = SteamMatchmaking.GetNumLobbyMembers(lobbyID);
            SteamMatchmaking.SetLobbyData(lobbyID, "player_count", playerCount.ToString());
        }
    }
}