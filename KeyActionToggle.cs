using UnityEngine;
using UnityEngine.UI;

// manages toggle UI element that reads and writes key binding settings
// Uses reflection to access SettingsSystem fields dynamically

public class KeyActionToggle : MonoBehaviour
{
    [SerializeField] private string _variableInSettings;
    [SerializeField] private string _keyValue;

    private SettingsSystem _settingsSystem;
    private Toggle _toggle;

    private void Start()
    {
        _settingsSystem = FindFirstObjectByType<SettingsSystem>();
        _toggle = GetComponent<Toggle>();

        if (_toggle != null)
        {
            _toggle.onValueChanged.AddListener(OnToggleValueChanged);
        }

        CheckIfShouldBeActive();
    }

    private void CheckIfShouldBeActive()
    {
        if (_settingsSystem == null || _variableInSettings == null || _keyValue == null) return;

        var field = typeof(SettingsSystem).GetField(_variableInSettings);
        if (field != null)
        {
            string currentValue = (string)field.GetValue(_settingsSystem);
            if (currentValue == _keyValue && _toggle != null)
            {
                _toggle.isOn = true;
            }
        }
    }

    private void OnToggleValueChanged(bool isOn)
    {
        if (isOn && _variableInSettings != null && _keyValue != null)
        {
            SetSettingsValue();
        }
    }

    private void SetSettingsValue()
    {
        if (_settingsSystem == null) return;

        var field = typeof(SettingsSystem).GetField(_variableInSettings);
        if (field != null)
        {
            field.SetValue(_settingsSystem, _keyValue);
            _settingsSystem.SaveSettings();
        }
    }
}