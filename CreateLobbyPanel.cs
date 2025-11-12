using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Manages UI panel for creating Steam lobby with privacy settings
public class CreateLobbyPanel : MonoBehaviour
{
    [SerializeField] private TMP_InputField _inputLobbyName;
    [SerializeField] private Button _create;
    [SerializeField] private Button _public;
    [SerializeField] private Button _private;

    private void Awake()
    {
        _create.onClick.AddListener(OnCreateClicked);
        _public.onClick.AddListener(OnPublicClicked);
        _private.onClick.AddListener(OnPrivateClicked);
    }
    
    private void OnCreateClicked()
    {
        SteamLobby.Instance.ServerName(_inputLobbyName.text);
        SteamLobby.Instance.HostLobby();
    }
    
    private void OnPublicClicked()
    {
        SteamLobby.Instance.SetPublicLobby();
    }
    
    private void OnPrivateClicked()
    {
        SteamLobby.Instance.SetPrivateLobby();
    }
}