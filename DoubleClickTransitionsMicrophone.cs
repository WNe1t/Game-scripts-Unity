using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

// Manages microphone selection UI panel with dynamic device detection, localization and Toggle prefab creation/removal
public class DoubleClickTransitionsMicrophone : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private TextMeshProUGUI TextButton;
    [SerializeField] private Button toggleButton;
    [SerializeField] private GameObject panelToToggle;
    [SerializeField] private Image ImageButtonAnimation;
    [SerializeField] private Toggle prefabMicrophone;
    [SerializeField] private GameObject contentParent;
    [SerializeField] private LanguageToggleAnimated specificLanguageToggle;

    [Header("Color Settings")]
    [SerializeField] private Color activeColor = new Color(0f, 0f, 0f, 210f / 255f);

    [Header("Microphone Settings")]
    [SerializeField] private string microphoneNotFoundKey = "microphone.not.found";
    [SerializeField] private float microphoneCheckInterval = 1.0f;
    [SerializeField] private bool managePrefabMicrophone = true;

    private static List<DoubleClickTransitionsMicrophone> allInstances = new List<DoubleClickTransitionsMicrophone>();
    private static GameObject currentlyOpenPanel;

    private Color originalColor;
    private string currentMicrophoneName = "";
    private float lastMicrophoneCheck = 0f;
    private GameObject instantiatedMicrophonePrefab;
    private bool wasMicrophoneAvailable = false;
    private bool isDestroying = false;

    private void Start()
    {
        if (toggleButton == null)
            toggleButton = GetComponent<Button>();

        if (toggleButton == null || panelToToggle == null)
            return;

        if (ImageButtonAnimation != null)
            originalColor = ImageButtonAnimation.color;

        if (!allInstances.Contains(this))
            allInstances.Add(this);

        toggleButton.onClick.AddListener(TogglePanel);

        if (panelToToggle != null)
            panelToToggle.SetActive(false);

        LocalizationSystem.OnLanguageChanged += UpdateMicrophoneText;
        CheckMicrophoneStatus();
    }

    private void Update()
    {
        if (isDestroying) return;

        if (currentlyOpenPanel == panelToToggle && !panelToToggle.activeInHierarchy)
        {
            if (ImageButtonAnimation != null)
                ImageButtonAnimation.color = originalColor;
            currentlyOpenPanel = null;
        }

        if (Time.time - lastMicrophoneCheck >= microphoneCheckInterval)
        {
            CheckMicrophoneStatus();
            lastMicrophoneCheck = Time.time;
        }
    }

    private void CheckMicrophoneStatus()
    {
        if (TextButton == null || isDestroying) return;

        string microphoneName = GetCurrentMicrophoneName();
        bool isMicrophoneAvailable = !string.IsNullOrEmpty(microphoneName);
        
        if (microphoneName != currentMicrophoneName)
        {
            currentMicrophoneName = microphoneName;
            UpdateMicrophoneText();
        }

        if (managePrefabMicrophone && isMicrophoneAvailable != wasMicrophoneAvailable)
        {
            wasMicrophoneAvailable = isMicrophoneAvailable;
            
            if (isMicrophoneAvailable)
                CreateMicrophonePrefab();
            else
                DestroyMicrophonePrefab();
        }
    }

    private void CreateMicrophonePrefab()
    {
        if (isDestroying) return;

        if (instantiatedMicrophonePrefab != null)
            DestroyMicrophonePrefab();

        if (prefabMicrophone != null && contentParent != null)
        {
            instantiatedMicrophonePrefab = Instantiate(prefabMicrophone.gameObject, contentParent.transform);
            
            Toggle toggleComponent = instantiatedMicrophonePrefab.GetComponent<Toggle>();
            if (toggleComponent != null)
            {
                TextMeshProUGUI toggleText = toggleComponent.GetComponentInChildren<TextMeshProUGUI>();
                if (toggleText != null)
                    toggleText.text = currentMicrophoneName;

                AddToggleToLanguageArray(toggleComponent);
            }
        }
    }

    private void DestroyMicrophonePrefab()
    {
        if (instantiatedMicrophonePrefab != null)
        {
            Toggle toggleComponent = instantiatedMicrophonePrefab.GetComponent<Toggle>();
            
            if (toggleComponent != null)
                RemoveToggleFromLanguageArray(toggleComponent);

            if (Application.isPlaying)
                Destroy(instantiatedMicrophonePrefab);
            else if (instantiatedMicrophonePrefab != null)
                DestroyImmediate(instantiatedMicrophonePrefab);
            
            instantiatedMicrophonePrefab = null;
        }
    }

    private void AddToggleToLanguageArray(Toggle toggleToAdd)
    {
        if (specificLanguageToggle == null || toggleToAdd == null) return;

        Toggle[] currentToggles = specificLanguageToggle.LanguageToggles;
        
        if (currentToggles != null)
        {
            foreach (var existingToggle in currentToggles)
            {
                if (existingToggle == toggleToAdd)
                    return;
            }
        }

        Toggle[] newToggles = currentToggles == null ? new Toggle[] { toggleToAdd } : new Toggle[currentToggles.Length + 1];
        
        if (currentToggles != null)
        {
            for (int i = 0; i < currentToggles.Length; i++)
                newToggles[i] = currentToggles[i];
            newToggles[currentToggles.Length] = toggleToAdd;
        }

        SetLanguageTogglesArray(newToggles);
        ReinitializeLanguageToggle();
    }

    private void RemoveToggleFromLanguageArray(Toggle toggleToRemove)
    {
        if (specificLanguageToggle == null || toggleToRemove == null) return;

        Toggle[] currentToggles = specificLanguageToggle.LanguageToggles;
        if (currentToggles == null) return;

        int indexToRemove = -1;
        for (int i = 0; i < currentToggles.Length; i++)
        {
            if (currentToggles[i] == toggleToRemove)
            {
                indexToRemove = i;
                break;
            }
        }

        if (indexToRemove == -1) return;

        Toggle[] newToggles = new Toggle[currentToggles.Length - 1];
        int newIndex = 0;
        for (int i = 0; i < currentToggles.Length; i++)
        {
            if (i != indexToRemove)
                newToggles[newIndex++] = currentToggles[i];
        }

        SetLanguageTogglesArray(newToggles);
        ReinitializeLanguageToggle();
    }

    private void SetLanguageTogglesArray(Toggle[] newToggles)
    {
        if (specificLanguageToggle == null) return;

        var field = typeof(LanguageToggleAnimated).GetField("languageToggles", 
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        
        field?.SetValue(specificLanguageToggle, newToggles);
    }

    private void ReinitializeLanguageToggle()
    {
        if (specificLanguageToggle == null) return;

        var method = typeof(LanguageToggleAnimated).GetMethod("InitializeToggles", 
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        
        if (method != null)
        {
            var isInitializedField = typeof(LanguageToggleAnimated).GetField("isInitialized", 
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            
            isInitializedField?.SetValue(specificLanguageToggle, false);
            method.Invoke(specificLanguageToggle, null);
        }
    }

    private string GetCurrentMicrophoneName()
    {
        string[] microphoneDevices = Microphone.devices;
        return (microphoneDevices != null && microphoneDevices.Length > 0) ? microphoneDevices[0] : "";
    }

    private void UpdateMicrophoneText()
    {
        if (TextButton == null || isDestroying) return;
        
        if (string.IsNullOrEmpty(currentMicrophoneName))
        {
            TextButton.text = (GameManager.Instance?.localizationSystem != null && GameManager.Instance.localizationSystem.IsReady())
                ? GameManager.Instance.localizationSystem.GetText(microphoneNotFoundKey)
                : "None";
        }
        else
        {
            TextButton.text = currentMicrophoneName;
        }
    }

    private void OnDestroy()
    {
        isDestroying = true;

        LocalizationSystem.OnLanguageChanged -= UpdateMicrophoneText;

        if (toggleButton != null)
            toggleButton.onClick.RemoveListener(TogglePanel);

        if (instantiatedMicrophonePrefab != null)
        {
            Toggle toggleComponent = instantiatedMicrophonePrefab.GetComponent<Toggle>();
            
            if (toggleComponent != null)
                RemoveToggleFromLanguageArray(toggleComponent);

            if (Application.isPlaying)
                Destroy(instantiatedMicrophonePrefab);
            else if (instantiatedMicrophonePrefab != null)
                DestroyImmediate(instantiatedMicrophonePrefab);
            
            instantiatedMicrophonePrefab = null;
        }

        allInstances.Remove(this);

        if (currentlyOpenPanel == panelToToggle)
            currentlyOpenPanel = null;
    }

    private void TogglePanel()
    {
        if (panelToToggle == null || isDestroying) return;

        if (currentlyOpenPanel == panelToToggle)
        {
            if (ImageButtonAnimation != null)
                ImageButtonAnimation.color = originalColor;
            CloseCurrentPanel();
            return;
        }

        if (currentlyOpenPanel != null)
            CloseCurrentPanel();

        panelToToggle.SetActive(true);
        if (ImageButtonAnimation != null)
            ImageButtonAnimation.color = activeColor;
        currentlyOpenPanel = panelToToggle;
    }

    private static void CloseCurrentPanel()
    {
        if (currentlyOpenPanel != null)
        {
            DoubleClickTransitionsMicrophone instance = allInstances.Find(x => x != null && x.panelToToggle == currentlyOpenPanel);
            if (instance?.ImageButtonAnimation != null && !instance.isDestroying)
                instance.ImageButtonAnimation.color = instance.originalColor;

            currentlyOpenPanel.SetActive(false);
            currentlyOpenPanel = null;
        }
    }

    public static void CloseAllPanels()
    {
        foreach (var instance in allInstances)
        {
            if (instance != null && !instance.isDestroying && instance.panelToToggle != null)
            {
                instance.panelToToggle.SetActive(false);
                if (instance.ImageButtonAnimation != null)
                    instance.ImageButtonAnimation.color = instance.originalColor;
            }
        }
        currentlyOpenPanel = null;
    }

    public void ForceCheckMicrophone()
    {
        if (!isDestroying)
            CheckMicrophoneStatus();
    }

    public void SetMicrophoneNotFoundKey(string key)
    {
        if (isDestroying) return;
        microphoneNotFoundKey = key;
        if (string.IsNullOrEmpty(currentMicrophoneName))
            UpdateMicrophoneText();
    }

    public string GetCurrentMicrophoneDisplayName()
    {
        if (isDestroying) return "None";
        
        if (string.IsNullOrEmpty(currentMicrophoneName))
        {
            return (GameManager.Instance?.localizationSystem != null && GameManager.Instance.localizationSystem.IsReady())
                ? GameManager.Instance.localizationSystem.GetText(microphoneNotFoundKey)
                : "None";
        }
        
        return currentMicrophoneName;
    }

    public void SetManagePrefabMicrophone(bool manage)
    {
        if (isDestroying) return;
        managePrefabMicrophone = manage;
        if (!manage)
            DestroyMicrophonePrefab();
    }
}