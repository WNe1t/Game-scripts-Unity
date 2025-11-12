using UnityEngine;
using TMPro;
using UnityEngine.UI;

// Toggle button that cycles through predefined options with localization support
// Updates displayed text when toggled or language changes

public class SelectorButton : MonoBehaviour
{
    [System.Serializable]
    public class ToggleOption
    {
        public string displayName;
        public string localizationKey;
    }

    [Header("UI Elements")]
    [SerializeField] private TextMeshProUGUI valueText;
    [SerializeField] private Button toggleButton;

    [Header("Options")]
    [SerializeField] private ToggleOption[] options;

    private int currentIndex = 0;

    private void Start()
    {
        if (toggleButton == null || valueText == null || options == null || options.Length == 0)
            return;

        toggleButton.onClick.AddListener(OnToggle);
        LocalizationSystem.OnLanguageChanged += UpdateText;
        UpdateText();
    }

    private void OnDestroy()
    {
        if (toggleButton != null)
            toggleButton.onClick.RemoveListener(OnToggle);

        LocalizationSystem.OnLanguageChanged -= UpdateText;
    }

    private void OnToggle()
    {
        currentIndex = (currentIndex + 1) % options.Length;
        UpdateText();
    }

    private void UpdateText()
    {
        if (options == null || options.Length == 0)
            return;

        if (GameManager.Instance?.localizationSystem == null || !GameManager.Instance.localizationSystem.IsReady())
        {
            valueText.text = options[currentIndex].displayName;
            return;
        }

        string key = options[currentIndex].localizationKey;
        string localized = GameManager.Instance.localizationSystem.GetText(key);
        valueText.text = localized;
    }

    public string GetCurrentKey() => options[currentIndex].localizationKey;
    public int GetCurrentIndex() => currentIndex;
}