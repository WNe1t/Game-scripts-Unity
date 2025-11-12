using UnityEngine;
using UnityEngine.UI;

// Manages a group of language selection toggles with mutual exclusion
// Prevents deselection and provides events for toggle state changes

public class LanguageToggleAnimated : MonoBehaviour
{
    [Header("Language Toggles")]
    [SerializeField] private Toggle[] languageToggles;

    [Header("Settings")]
    [SerializeField] private bool preventDeselection = true;

    [Header("Events")]
    public System.Action<Toggle> OnToggleSelected;
    public static System.Action<Toggle> OnGlobalToggleSelected;

    private Toggle currentActiveToggle;
    private bool isInitialized = false;

    public Toggle[] LanguageToggles => languageToggles;

    private void OnEnable()
    {
        if (!isInitialized)
        {
            InitializeToggles();
        }
    }

    private void Start()
    {
        if (!isInitialized)
        {
            InitializeToggles();
        }
    }

    private void InitializeToggles()
    {
        if (languageToggles == null) return;

        foreach (var toggle in languageToggles)
        {
            if (toggle != null)
            {
                var currentToggle = toggle;
                toggle.onValueChanged.AddListener((isOn) => HandleToggleChange(currentToggle, isOn));

                if (toggle.isOn && currentActiveToggle == null)
                    currentActiveToggle = toggle;
            }
        }

        OnToggleSelected += HandleToggleSelection;
        isInitialized = true;
    }

    private void OnDestroy()
    {
        if (languageToggles != null)
        {
            foreach (var toggle in languageToggles)
            {
                if (toggle != null)
                {
                    var currentToggle = toggle;
                    toggle.onValueChanged.RemoveListener((isOn) => HandleToggleChange(currentToggle, isOn));
                }
            }
        }

        OnToggleSelected -= HandleToggleSelection;
    }

    private void HandleToggleChange(Toggle changedToggle, bool isOn)
    {
        if (isOn)
        {
            OnToggleSelected?.Invoke(changedToggle);
            OnGlobalToggleSelected?.Invoke(changedToggle);
        }
        else if (preventDeselection && changedToggle == currentActiveToggle)
        {
            changedToggle.isOn = true;
        }
    }

    private void HandleToggleSelection(Toggle selectedToggle)
    {
        currentActiveToggle = selectedToggle;

        if (languageToggles != null)
        {
            foreach (var toggle in languageToggles)
            {
                if (toggle != null && toggle != selectedToggle)
                    toggle.isOn = false;
            }
        }
    }

    public void SetActiveToggle(int toggleIndex)
    {
        if (languageToggles != null &&
             toggleIndex >= 0 &&
             toggleIndex < languageToggles.Length &&
             languageToggles[toggleIndex] != null)
        {
            languageToggles[toggleIndex].isOn = true;
            OnToggleSelected?.Invoke(languageToggles[toggleIndex]);
        }
    }

    public int GetActiveToggleIndex()
    {
        if (currentActiveToggle != null && languageToggles != null)
        {
            for (int i = 0; i < languageToggles.Length; i++)
            {
                if (languageToggles[i] == currentActiveToggle)
                    return i;
            }
        }
        return -1;
    }

    public Toggle GetCurrentActiveToggle()
    {
        return currentActiveToggle;
    }
}