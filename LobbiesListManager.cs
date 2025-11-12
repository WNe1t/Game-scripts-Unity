using UnityEngine;
using System.Collections.Generic;
using Steamworks;

// manages the display and lifecycle of lobby list UI elements
// Integrates with Steam matchmaking and optional lobby filtering

public class LobbiesListManager : MonoBehaviour
{
    public static LobbiesListManager instance;

    [Header("Lobbies List")]
    public GameObject lobbiesMenu;
    public GameObject lobbyDataItemPrefab;
    public GameObject lobbyListContent;
    public GameObject lobbiesButton, hostButton;

    public List<GameObject> listOfLobbies = new List<GameObject>();
    
    [Header("Filter Integration")]
    public LobbyFilter lobbyFilter;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            instance = null;
        }
    }
    
    public void GetListOfLobbies()
    {
        lobbiesMenu.SetActive(true);
        DestroyLobbies();

        if (SteamLobby.Instance != null)
        {
            SteamLobby.Instance.GetLobbiesList();
        }
    }
    
    public void DisplayLobbies(List<CSteamID> lobbyIDs, LobbyDataUpdate_t result)
    {
        if (instance != this) return;

        for (int i = 0; i < lobbyIDs.Count; i++)
        {
            if (lobbyIDs[i].m_SteamID == result.m_ulSteamIDLobby)
            {
                GameObject createdItem = Instantiate(lobbyDataItemPrefab);

                createdItem.GetComponent<LobbyDataEntry>().lobbyID = (CSteamID)lobbyIDs[i].m_SteamID;
                createdItem.GetComponent<LobbyDataEntry>().lobbyName =
                    SteamMatchmaking.GetLobbyData((CSteamID)lobbyIDs[i].m_SteamID, "name");
                createdItem.GetComponent<LobbyDataEntry>().SetLobbyData();

                createdItem.transform.SetParent(lobbyListContent.transform);
                createdItem.transform.localScale = Vector3.one;

                listOfLobbies.Add(createdItem);
                
                if (lobbyFilter != null)
                {
                    lobbyFilter.ApplyFiltersToLobby(createdItem);
                    lobbyFilter.UpdateLobbyData((CSteamID)lobbyIDs[i].m_SteamID);
                }
            }
        }
    }
    
    public void DestroyLobbies()
    {
        foreach (GameObject lobbyItem in listOfLobbies)
        {
            if (lobbyItem != null)
            {
                Destroy(lobbyItem);
            }
        }
        listOfLobbies.Clear();
    }
}