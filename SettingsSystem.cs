using UnityEngine;

// manages game settings including audio, graphics, and controls
// saves and loads settings from PlayerPrefs with event notifications

public class SettingsSystem : MonoBehaviour
{
    [Header("General Settings")]
    public string language = "English";
    [Range(0f, 100f)] public float mouseSensitivity = 50f;

    [Header("Audio Settings")]
    public string microphone_mode = "Voice Activation";
    [Range(0f, 100f)] public float voiceVolume = 100f;
    [Range(0f, 100f)] public float masterVolume = 100f;
    [Range(0f, 100f)] public float musicVolume = 70f;
    [Range(0f, 100f)] public float sfxVolume = 80f;

    [Header("Graphics Settings")]
    public string resolution = "1920:1080";
    public bool windowedMode = false;
    public bool verticalSync = true;
    [Range(0f, 100f)] public float gamma = 50f;
    public bool graphicEffects = true;
    public bool colorEffects = true;
    public bool softShadows = true;
    public bool glare = true;
    public bool antiAliasing = true;
    public bool shadows = true;

    public System.Action<float> OnMusicVolumeChanged;
    public System.Action<float> OnSFXVolumeChanged;
    public System.Action<float> OnMasterVolumeChanged;
    public System.Action<float> OnVoiceVolumeChanged;
    public System.Action<float> OnMouseSensitivityChanged;
    public System.Action<float> OnGammaChanged;

    public static System.Action OnSettingsLoaded;

    private bool _isLoaded = false;
    public bool IsLoaded => _isLoaded;

    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp(volume, 0f, 100f);
        OnMusicVolumeChanged?.Invoke(musicVolume / 100f);
    }

    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp(volume, 0f, 100f);
        OnSFXVolumeChanged?.Invoke(sfxVolume / 100f);
    }

    public void SetMasterVolume(float volume)
    {
        masterVolume = Mathf.Clamp(volume, 0f, 100f);
        OnMasterVolumeChanged?.Invoke(masterVolume / 100f);
    }

    public void SetVoiceVolume(float volume)
    {
        voiceVolume = Mathf.Clamp(volume, 0f, 100f);
        OnVoiceVolumeChanged?.Invoke(voiceVolume / 100f);
    }

    public void SetMouseSensitivity(float sensitivity)
    {
        mouseSensitivity = Mathf.Clamp(sensitivity, 0f, 100f);
        OnMouseSensitivityChanged?.Invoke(mouseSensitivity / 100f);
    }

    public void SetGamma(float gammaValue)
    {
        gamma = Mathf.Clamp(gammaValue, 0f, 100f);
        OnGammaChanged?.Invoke(gamma / 100f);
    }

    public float GetMusicVolumeNormalized() => musicVolume / 100f;
    public float GetSFXVolumeNormalized() => sfxVolume / 100f;
    public float GetMasterVolumeNormalized() => masterVolume / 100f;
    public float GetVoiceVolumeNormalized() => voiceVolume / 100f;
    public float GetMouseSensitivityNormalized() => mouseSensitivity / 100f;
    public float GetGammaNormalized() => gamma / 100f;

    public void SaveSettings()
    {
        // Audio Settings
        PlayerPrefs.SetFloat("MusicVolume", musicVolume);
        PlayerPrefs.SetFloat("SFXVolume", sfxVolume);
        PlayerPrefs.SetFloat("MasterVolume", masterVolume);
        PlayerPrefs.SetFloat("VoiceVolume", voiceVolume);
        PlayerPrefs.SetString("MicrophoneMode", microphone_mode);
        
        // General Settings
        PlayerPrefs.SetString("Language", language);
        PlayerPrefs.SetFloat("MouseSensitivity", mouseSensitivity);
        PlayerPrefs.SetFloat("Gamma", gamma);
        
        // Graphics Settings
        PlayerPrefs.SetString("Resolution", resolution);
        PlayerPrefs.SetInt("WindowedMode", windowedMode ? 1 : 0);
        PlayerPrefs.SetInt("VerticalSync", verticalSync ? 1 : 0);
        PlayerPrefs.SetInt("GraphicEffects", graphicEffects ? 1 : 0);
        PlayerPrefs.SetInt("ColorEffects", colorEffects ? 1 : 0);
        PlayerPrefs.SetInt("SoftShadows", softShadows ? 1 : 0);
        PlayerPrefs.SetInt("Glare", glare ? 1 : 0);
        PlayerPrefs.SetInt("AntiAliasing", antiAliasing ? 1 : 0);
        PlayerPrefs.SetInt("Shadows", shadows ? 1 : 0);
        
        PlayerPrefs.Save();
    }

    public void LoadSettings()
    {
        // Audio Settings
        musicVolume = PlayerPrefs.GetFloat("MusicVolume", musicVolume);
        sfxVolume = PlayerPrefs.GetFloat("SFXVolume", sfxVolume);
        masterVolume = PlayerPrefs.GetFloat("MasterVolume", masterVolume);
        voiceVolume = PlayerPrefs.GetFloat("VoiceVolume", voiceVolume);
        microphone_mode = PlayerPrefs.GetString("MicrophoneMode", microphone_mode);
        
        // General Settings
        language = PlayerPrefs.GetString("Language", language);
        mouseSensitivity = PlayerPrefs.GetFloat("MouseSensitivity", mouseSensitivity);
        gamma = PlayerPrefs.GetFloat("Gamma", gamma);
        
        // Graphics Settings
        resolution = PlayerPrefs.GetString("Resolution", resolution);
        windowedMode = PlayerPrefs.GetInt("WindowedMode", windowedMode ? 1 : 0) == 1;
        verticalSync = PlayerPrefs.GetInt("VerticalSync", verticalSync ? 1 : 0) == 1;
        graphicEffects = PlayerPrefs.GetInt("GraphicEffects", graphicEffects ? 1 : 0) == 1;
        colorEffects = PlayerPrefs.GetInt("ColorEffects", colorEffects ? 1 : 0) == 1;
        softShadows = PlayerPrefs.GetInt("SoftShadows", softShadows ? 1 : 0) == 1;
        glare = PlayerPrefs.GetInt("Glare", glare ? 1 : 0) == 1;
        antiAliasing = PlayerPrefs.GetInt("AntiAliasing", antiAliasing ? 1 : 0) == 1;
        shadows = PlayerPrefs.GetInt("Shadows", shadows ? 1 : 0) == 1;

        OnMusicVolumeChanged?.Invoke(GetMusicVolumeNormalized());
        OnSFXVolumeChanged?.Invoke(GetSFXVolumeNormalized());
        OnMasterVolumeChanged?.Invoke(GetMasterVolumeNormalized());
        OnVoiceVolumeChanged?.Invoke(GetVoiceVolumeNormalized());
        OnMouseSensitivityChanged?.Invoke(GetMouseSensitivityNormalized());
        OnGammaChanged?.Invoke(GetGammaNormalized());

        _isLoaded = true;
        OnSettingsLoaded?.Invoke();
    }

    private void Start()
    {
        LoadSettings();
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus) SaveSettings();
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus) SaveSettings();
    }
}