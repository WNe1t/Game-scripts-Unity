using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Mirror;
using Steamworks;

// Handles game exit and return to main menu functionality
// Manages cleanup of Steam lobby connections and Mirror networking before scene transitions

public class ExitGame : MonoBehaviour
{
    [SerializeField] private Button _exitButton;
    [SerializeField] private Button _mainMenuButton;
    
    [Header("Events")]
    public static System.Action OnGameExit;
    public static System.Action OnReturnToMenu;
    
    private void Start()
    {
        if (_exitButton != null)
            _exitButton.onClick.AddListener(HandleExitButtonClick);
            
        if (_mainMenuButton != null)
            _mainMenuButton.onClick.AddListener(HandleMainMenuButtonClick);
        
        OnGameExit += ExitApplication;
        OnReturnToMenu += ReturnToMainMenu;
    }
    
    private void OnDestroy()
    {
        if (_exitButton != null)
            _exitButton.onClick.RemoveListener(HandleExitButtonClick);
            
        if (_mainMenuButton != null)
            _mainMenuButton.onClick.RemoveListener(HandleMainMenuButtonClick);
            
        OnGameExit -= ExitApplication;
        OnReturnToMenu -= ReturnToMainMenu;
    }
    
    private void HandleExitButtonClick()
    {
        OnGameExit?.Invoke();
    }
    
    private void HandleMainMenuButtonClick()
    {
        OnReturnToMenu?.Invoke();
    }
    
    // Closes the application (or stops play mode in editor)
    private void ExitApplication()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
    
    // Disconnects from Steam lobby and Mirror network, then loads main menu scene
    private void ReturnToMainMenu()
    {
        if (SteamLobby.Instance != null && SteamLobby.Instance.CurrentLobbyID != 0)
        {
            SteamMatchmaking.LeaveLobby(new CSteamID(SteamLobby.Instance.CurrentLobbyID));
        }
        
        if (NetworkManager.singleton != null)
        {
            if (NetworkServer.active && NetworkClient.isConnected)
            {
                NetworkManager.singleton.StopHost();
            }
            else if (NetworkClient.isConnected)
            {
                NetworkManager.singleton.StopClient();
            }
            else if (NetworkServer.active)
            {
                NetworkManager.singleton.StopServer();
            }
        }
        
        SceneManager.LoadScene("MainMenu");
    }
    
    public void TriggerGameExit()
    {
        OnGameExit?.Invoke();
    }
    
    public void TriggerReturnToMenu()
    {
        OnReturnToMenu?.Invoke();
    }
    
    public void OnLeaveGameButtonClick()
    {
        TriggerReturnToMenu();
    }
}