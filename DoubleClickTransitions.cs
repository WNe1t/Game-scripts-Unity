using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

// Manages UI panel toggling through buttons with visual feedback and text updates from settings
public class DoubleClickTransitions : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private TextMeshProUGUI TextButton;
    [SerializeField] private Button toggleButton;
    [SerializeField] private GameObject panelToToggle;
    [SerializeField] private Image ImageButtonAnimation;
    
    [Header("Color Settings")]
    [SerializeField] private Color activeColor = new Color(0f, 0f, 0f, 210f / 255f);
    [SerializeField] private Color startColor = new Color(0f, 0f, 0f, 61f / 255f);
    
    [Header("Text Update Settings")]
    [SerializeField] private string _variableInSettings;

    private static List<DoubleClickTransitions> allInstances = new List<DoubleClickTransitions>();
    private static GameObject currentlyOpenPanel;

    private void Start()
    {
        if (!allInstances.Contains(this))
            allInstances.Add(this);

        toggleButton.onClick.AddListener(TogglePanel);
        
        if (panelToToggle != null)
            panelToToggle.SetActive(false);
    }

    private void Update()
    {
        UpdateTextFromSettings();
    }

    private void UpdateTextFromSettings()
    {
        if (GameManager.Instance?.settingsSystem == null || string.IsNullOrEmpty(_variableInSettings)) 
            return;

        var field = typeof(SettingsSystem).GetField(_variableInSettings);
        if (field != null)
        {
            string settingsValue = (string)field.GetValue(GameManager.Instance.settingsSystem);
            if (!string.IsNullOrEmpty(settingsValue))
            {
                TextButton.text = settingsValue;
            }
        }
    }

    private void TogglePanel()
    {
        if (panelToToggle == null) return;

        if (currentlyOpenPanel == panelToToggle)
        {
            CloseCurrentPanel();
            return;
        }

        if (currentlyOpenPanel != null)
        {
            CloseCurrentPanel();
        }

        panelToToggle.SetActive(true);
        if (ImageButtonAnimation != null)
            ImageButtonAnimation.color = activeColor;
        currentlyOpenPanel = panelToToggle;
    }

    private static void CloseCurrentPanel()
    {
        if (currentlyOpenPanel != null)
        {
            DoubleClickTransitions instance = allInstances.Find(x => x.panelToToggle == currentlyOpenPanel);
            if (instance?.ImageButtonAnimation != null)
                instance.ImageButtonAnimation.color = instance.startColor;

            currentlyOpenPanel.SetActive(false);
            currentlyOpenPanel = null;
        }
    }

    private void OnDisable()
    {
        if (ImageButtonAnimation != null)
            ImageButtonAnimation.color = startColor;
            
        if (panelToToggle != null && currentlyOpenPanel == panelToToggle)
        {
            panelToToggle.SetActive(false);
            currentlyOpenPanel = null;
        }
    }

    private void OnDestroy()
    {
        if (toggleButton != null)
            toggleButton.onClick.RemoveListener(TogglePanel);

        allInstances.Remove(this);

        if (currentlyOpenPanel == panelToToggle)
            currentlyOpenPanel = null;
    }
}