using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

// Manages microphone mode toggle button with panel transitions and localization
// Updates button text based on current microphone mode setting

public class MicrophoneModeTransitions : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private TextMeshProUGUI TextButton;
    [SerializeField] private Button toggleButton;
    [SerializeField] private GameObject panelToToggle;
    [SerializeField] private Image ImageButtonAnimation;
    
    [Header("Color Settings")]
    [SerializeField] private Color activeColor = new Color(0f, 0f, 0f, 210f / 255f);
    [SerializeField] private Color startColor = new Color(0f, 0f, 0f, 61f / 255f);

    private static List<MicrophoneModeTransitions> allInstances = new List<MicrophoneModeTransitions>();
    private static GameObject currentlyOpenPanel;
    private string lastMicrophoneMode = "";

    private void Start()
    {
        if (!allInstances.Contains(this))
            allInstances.Add(this);

        toggleButton.onClick.AddListener(TogglePanel);
        
        if (panelToToggle != null)
            panelToToggle.SetActive(false);

        LocalizationSystem.OnLanguageChanged += UpdateLocalizedText;
        UpdateLocalizedText();
    }

    private void Update()
    {
        if (GameManager.Instance?.settingsSystem != null)
        {
            string currentMode = GameManager.Instance.settingsSystem.microphone_mode;
            if (currentMode != lastMicrophoneMode)
            {
                lastMicrophoneMode = currentMode;
                UpdateLocalizedText();
            }
        }
    }

    private void UpdateLocalizedText()
    {
        if (GameManager.Instance?.settingsSystem == null || 
            GameManager.Instance?.localizationSystem == null || 
            !GameManager.Instance.localizationSystem.IsReady() ||
            TextButton == null)
            return;

        string microphoneMode = GameManager.Instance.settingsSystem.microphone_mode;
        string localizationKey;

        if (microphoneMode == "Voice Activation")
        {
            localizationKey = "voice.activation";
        }
        else if (microphoneMode == "Clicking Activation")
        {
            localizationKey = "clicking.activation";
        }
        else
        {
            localizationKey = "voice.activation";
        }

        string localizedText = GameManager.Instance.localizationSystem.GetText(localizationKey);
        TextButton.text = localizedText;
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
            MicrophoneModeTransitions instance = allInstances.Find(x => x.panelToToggle == currentlyOpenPanel);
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

        LocalizationSystem.OnLanguageChanged -= UpdateLocalizedText;
        allInstances.Remove(this);

        if (currentlyOpenPanel == panelToToggle)
            currentlyOpenPanel = null;
    }
}