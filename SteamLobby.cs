using UnityEngine;
using System.Collections.Generic;
using Mirror;
using Steamworks;

// Manages Steam lobby creation, joining, and listing using Steamworks API
// Integrates with Mirror networking for host/client setup

public class SteamLobby : MonoBehaviour
{
    public static SteamLobby Instance;

    protected Callback<LobbyCreated_t> LobbyCreated;
    protected Callback<GameLobbyJoinRequested_t> JoinRequest;
    protected Callback<LobbyEnter_t> LobbyEntered;
    protected Callback<LobbyMatchList_t> LobbyList;
    protected Callback<LobbyDataUpdate_t> LobbyDataUpdated;

    public List<CSteamID> lobbyIDs = new List<CSteamID>();

    public ulong CurrentLobbyID;
    private const string HostAddressKey = "HostAddress";
    private CustomNetworkManager manager;

    private string serverName = "";
    private ELobbyType selectedLobbyType = ELobbyType.k_ELobbyTypePublic;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        if (!SteamManager.Initialized) { return; }

        manager = GetComponent<CustomNetworkManager>();

        if (LobbyCreated == null)
        {
            LobbyCreated = Callback<LobbyCreated_t>.Create(OnLobbyCreated);
            JoinRequest = Callback<GameLobbyJoinRequested_t>.Create(OnJoinRequest);
            LobbyEntered = Callback<LobbyEnter_t>.Create(OnLobbyEntered);
            LobbyList = Callback<LobbyMatchList_t>.Create(OnGetLobbyList);
            LobbyDataUpdated = Callback<LobbyDataUpdate_t>.Create(OnGetLobbyData);
        }
    }

    private void OnDestroy()
    {
        if (LobbyCreated != null)
        {
            LobbyCreated.Dispose();
            LobbyCreated = null;
        }
        if (JoinRequest != null)
        {
            JoinRequest.Dispose();
            JoinRequest = null;
        }
        if (LobbyEntered != null)
        {
            LobbyEntered.Dispose();
            LobbyEntered = null;
        }
        if (LobbyList != null)
        {
            LobbyList.Dispose();
            LobbyList = null;
        }
        if (LobbyDataUpdated != null)
        {
            LobbyDataUpdated.Dispose();
            LobbyDataUpdated = null;
        }

        if (Instance == this)
        {
            Instance = null;
        }
    }

    public void SetPublicLobby()
    {
        selectedLobbyType = ELobbyType.k_ELobbyTypePublic;
    }

    public void SetPrivateLobby()
    {
        selectedLobbyType = ELobbyType.k_ELobbyTypeFriendsOnly;
    }

    public void ServerName(string name)
    {
        serverName = name;
    }

    public void HostLobby()
    {
        SteamMatchmaking.CreateLobby(selectedLobbyType, manager.maxConnections);
    }

    private void OnLobbyCreated(LobbyCreated_t callback)
    {
        if (callback.m_eResult != EResult.k_EResultOK) { return; }

        CurrentLobbyID = callback.m_ulSteamIDLobby;
        manager.StartHost();

        SteamMatchmaking.SetLobbyData(new CSteamID(callback.m_ulSteamIDLobby), HostAddressKey, SteamUser.GetSteamID().ToString());
        SteamMatchmaking.SetLobbyData(new CSteamID(callback.m_ulSteamIDLobby), "name", serverName);
    }

    private void OnJoinRequest(GameLobbyJoinRequested_t callback)
    {
        SteamMatchmaking.JoinLobby(callback.m_steamIDLobby);
    }

    private void OnLobbyEntered(LobbyEnter_t callback)
    {
        CurrentLobbyID = callback.m_ulSteamIDLobby;

        // Clients only
        if (NetworkServer.active) { return; }

        string hostAddress = SteamMatchmaking.GetLobbyData(new CSteamID(callback.m_ulSteamIDLobby), HostAddressKey);
        manager.networkAddress = hostAddress;
        manager.StartClient();
    }

    public void JoinLobby(CSteamID lobbyID)
    {
        SteamMatchmaking.JoinLobby(lobbyID);
    }

    public void GetLobbiesList()
    {
        if (lobbyIDs.Count > 0) { lobbyIDs.Clear(); }

        SteamMatchmaking.AddRequestLobbyListResultCountFilter(60);
        SteamMatchmaking.RequestLobbyList();
    }

    void OnGetLobbyList(LobbyMatchList_t result)
    {
        if (LobbiesListManager.instance != null && LobbiesListManager.instance.listOfLobbies.Count > 0)
        {
            LobbiesListManager.instance.DestroyLobbies();
        }

        lobbyIDs.Clear();

        for (int i = 0; i < result.m_nLobbiesMatching; i++)
        {
            CSteamID lobbyID = SteamMatchmaking.GetLobbyByIndex(i);
            lobbyIDs.Add(lobbyID);
            SteamMatchmaking.RequestLobbyData(lobbyID);
        }
    }

    void OnGetLobbyData(LobbyDataUpdate_t result)
    {
        if (LobbiesListManager.instance != null)
        {
            LobbiesListManager.instance.DisplayLobbies(lobbyIDs, result);
        }
    }
}