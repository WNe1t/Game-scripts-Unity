using UnityEngine;
using UnityEngine.UI;

// Controls a UI Slider, syncs its value with the game's settings system and PlayerPrefs
// Keeps the slider and game settings in sync (loads saved value on start, writes on change)

public class VolumeController : MonoBehaviour 
{
    [Header("Slider Settings")]
    [SerializeField] private Slider slider;

    [Header("Setting Type")]
    [SerializeField] private SettingType settingType;
    
    public enum SettingType
    {
        Music,
        SFX,
        Master,
        Voice,
        MouseSensitivity,
        Gamma
    }
    
    private string settingKey;
    
    private void Start()
    {
        if (slider == null)
        {
            slider = GetComponent<Slider>();
        }
        
        if (slider == null || GameManager.Instance?.settingsSystem == null)
        {
            return;
        }
        
        settingKey = settingType.ToString();
        float savedValue = GetValueFromSettings();
        slider.value = savedValue;
        slider.onValueChanged.AddListener(OnValueChanged);
    }
    
    private void OnValueChanged(float value)
    {
        SetValueToSettings(value);
        PlayerPrefs.SetFloat(settingKey, value);
        PlayerPrefs.Save();
    }
    
    private float GetValueFromSettings()
    {
        var settings = GameManager.Instance.settingsSystem;
        
        float defaultValue = settingType switch
        {
            SettingType.Music => settings.musicVolume,
            SettingType.SFX => settings.sfxVolume,
            SettingType.Master => settings.masterVolume,
            SettingType.Voice => settings.voiceVolume,
            SettingType.MouseSensitivity => settings.mouseSensitivity,
            SettingType.Gamma => settings.gamma,
            _ => 0f
        };
        
        return PlayerPrefs.GetFloat(settingKey, defaultValue);
    }
    
    private void SetValueToSettings(float value)
    {
        var settings = GameManager.Instance.settingsSystem;
        
        switch (settingType)
        {
            case SettingType.Music:
                settings.SetMusicVolume(value);
                break;
            case SettingType.SFX:
                settings.SetSFXVolume(value);
                break;
            case SettingType.Master:
                settings.SetMasterVolume(value);
                break;
            case SettingType.Voice:
                settings.SetVoiceVolume(value);
                break;
            case SettingType.MouseSensitivity:
                settings.SetMouseSensitivity(value);
                break;
            case SettingType.Gamma:
                settings.SetGamma(value);
                break;
        }
    }
    
    private void OnDestroy()
    {
        if (slider != null)
        {
            slider.onValueChanged.RemoveListener(OnValueChanged);
        }
    }
}