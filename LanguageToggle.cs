using UnityEngine;
using UnityEngine.UI;

// Manages language selection toggle UI element
// Syncs toggle state with settings and triggers localization updates

public class LanguageToggle : MonoBehaviour
{
    [SerializeField] private string _variableInSettings;
    [SerializeField] private string _keyValue;
    
    private SettingsSystem _settingsSystem;
    private Toggle toggle;
    private bool _ignoreToggleEvents = false;
    
    private void Start()
    {
        _settingsSystem = FindAnyObjectByType<SettingsSystem>();
        toggle = GetComponent<Toggle>();
        
        if (toggle != null)
            toggle.onValueChanged.AddListener(OnToggleChanged);
        
        if (_settingsSystem?.IsLoaded == true)
        {
            SetInitialState();
        }
        else
        {
            SettingsSystem.OnSettingsLoaded += OnSettingsReady;
        }
    }
    
    private void OnSettingsReady()
    {
        SettingsSystem.OnSettingsLoaded -= OnSettingsReady;
        SetInitialState();
    }
    
    private void OnDestroy()
    {
        if (toggle != null)
            toggle.onValueChanged.RemoveListener(OnToggleChanged);
        
        SettingsSystem.OnSettingsLoaded -= OnSettingsReady;
    }
    
    private void SetInitialState()
    {
        if (_settingsSystem == null || toggle == null) return;
        
        var field = typeof(SettingsSystem).GetField(_variableInSettings);
        if (field != null)
        {
            string currentValue = (string)field.GetValue(_settingsSystem);
            if (currentValue == _keyValue)
            {
                _ignoreToggleEvents = true;
                toggle.isOn = true;
                _ignoreToggleEvents = false;
            }
        }
    }
    
    public void SetToggleState(bool state)
    {
        if (toggle != null)
        {
            _ignoreToggleEvents = true;
            toggle.isOn = state;
            _ignoreToggleEvents = false;
        }
    }
    
    public string GetKeyValue() => _keyValue;
    
    private void OnToggleChanged(bool isOn)
    {
        if (_ignoreToggleEvents || !isOn) return;
        
        SaveToSettings();
        NotifyLocalizationSystem();
    }
    
    private void SaveToSettings()
    {
        if (_settingsSystem == null) return;
        
        var field = typeof(SettingsSystem).GetField(_variableInSettings);
        if (field != null)
        {
            field.SetValue(_settingsSystem, _keyValue);
            _settingsSystem.SaveSettings();
        }
    }
    
    private void NotifyLocalizationSystem()
    {
        GameManager.Instance?.localizationSystem?.LoadLanguageByKey(_keyValue);
    }
}