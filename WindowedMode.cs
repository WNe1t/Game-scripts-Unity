using UnityEngine;
using UnityEngine.UI;
using System;

// Toggles between fullscreen and windowed mode, applies resolution managers and saves the setting
// Notifies other systems via event when mode changes

public class WindowedMode : MonoBehaviour
{
    [Header("Fullscreen Settings")]
    public Button fullscreenButton;
    public ResolutionGame[] resolutionManagers;
    
    private SettingsSystem settingsSystem;
    
    public static event Action<bool> OnFullscreenChanged;
    
    void Start()
    {
        InitializeFullscreen();
    }
    
    void InitializeFullscreen()
    {
        if (GameManager.Instance != null)
        {
            settingsSystem = GameManager.Instance.settingsSystem;
        }
        
        if (fullscreenButton != null)
            fullscreenButton.onClick.AddListener(ToggleFullscreen);
    }
    
    public void ToggleFullscreen()
    {
        if (settingsSystem == null) return;
        
        settingsSystem.windowedMode = !settingsSystem.windowedMode;
        
        FullScreenMode mode = settingsSystem.windowedMode ? FullScreenMode.Windowed : FullScreenMode.FullScreenWindow;
        
        if (resolutionManagers != null)
        {
            foreach (ResolutionGame resolutionManager in resolutionManagers)
            {
                if (resolutionManager != null)
                {
                    resolutionManager.SetFullScreenMode(mode);
                    resolutionManager.ForceApplyResolution();
                }
            }
        }
        
        settingsSystem.SaveSettings();

        OnFullscreenChanged?.Invoke(!settingsSystem.windowedMode);
    }
    
    public bool IsFullscreen()
    {
        if (settingsSystem != null)
        {
            return !settingsSystem.windowedMode;
        }
        return Screen.fullScreen;
    }
    
    public bool IsWindowedMode()
    {
        if (settingsSystem != null)
        {
            return settingsSystem.windowedMode;

        }
        return !Screen.fullScreen;
    }
}