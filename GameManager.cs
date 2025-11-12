using UnityEngine;

// Main game manager singleton that persists across scenes
// Manages core game systems: settings, audio, and localization

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Systems")]
    public SettingsSystem settingsSystem;
    public AudioSystem audioSystem;
    public LocalizationSystem localizationSystem;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}