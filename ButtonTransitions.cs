using UnityEngine;
using UnityEngine.UI;

// Manages switching between UI panels through button with event system
public class ButtonTransitions : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private Button triggerButton;
    [SerializeField] private GameObject panelToClose;
    [SerializeField] private GameObject panelToOpen;

    [Header("Events")]
    public static System.Action<GameObject, GameObject> OnPanelSwitch;

    private void Start()
    {
        triggerButton.onClick.AddListener(HandleButtonClick);
        OnPanelSwitch += SwitchPanels;
    }

    private void OnDestroy()
    {
        if (triggerButton != null)
            triggerButton.onClick.RemoveListener(HandleButtonClick);

        OnPanelSwitch -= SwitchPanels;
    }

    private void HandleButtonClick()
    {
        OnPanelSwitch?.Invoke(panelToClose, panelToOpen);
    }

    private void SwitchPanels(GameObject closePanel, GameObject openPanel)
    {
        if (closePanel != null)
            closePanel.SetActive(false);

        if (openPanel != null)
            openPanel.SetActive(true);
    }

    public void TriggerPanelSwitch()
    {
        HandleButtonClick();
    }
}