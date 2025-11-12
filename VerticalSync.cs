using UnityEngine;
using UnityEngine.UI;
using System;

// Manages vertical sync (VSync) toggling with frame rate control
// Integrates with SettingsSystem to save VSync state persistently

public class VerticalSync : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private int frameRate = 75;
    
    private SettingsSystem settingsSystem;
    
    public static event Action<bool> OnVSyncToggled;

    private void Start()
    {
        InitializeVSync();
    }
    
    private void InitializeVSync()
    {
        if (GameManager.Instance != null)
        {
            settingsSystem = GameManager.Instance.settingsSystem;
        }
        
        ApplySettings();
        
        if (button != null)
        {
            button.onClick.AddListener(Toggle);
        }
    }

    private void OnDestroy()
    {
        if (button != null)
        {
            button.onClick.RemoveListener(Toggle);
        }
    }

    private void Toggle()
    {
        if (settingsSystem == null) return;
        
        settingsSystem.verticalSync = !settingsSystem.verticalSync;
        ApplySettings();
        settingsSystem.SaveSettings();
        
        OnVSyncToggled?.Invoke(settingsSystem.verticalSync);
    }

    private void ApplySettings()
    {
        if (settingsSystem != null)
        {
            QualitySettings.vSyncCount = settingsSystem.verticalSync ? 1 : 0;
            Application.targetFrameRate = settingsSystem.verticalSync ? -1 : frameRate;
        }
    }
    
    public bool IsVSyncEnabled()
    {
        return settingsSystem != null ? settingsSystem.verticalSync : QualitySettings.vSyncCount > 0;
    }
    
    public void SetFrameRate(int newFrameRate)
    {
        frameRate = newFrameRate;
        if (settingsSystem != null && !settingsSystem.verticalSync)
        {
            Application.targetFrameRate = frameRate;
        }
    }
}