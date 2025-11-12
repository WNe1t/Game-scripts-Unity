using UnityEngine;
using UnityEngine.UI;

// manages settings menu panel switching
// Closes all panels and opens the target panel when button is clicked

public class MenuController : MonoBehaviour
{
   [Header("UI Elements")]
   [SerializeField] private Button triggerButton;
   [SerializeField] private GameObject panelToOpen;

   [Header("Parent Container")]
   [SerializeField] private Transform panelsParent;

   [Header("Events")]
   public static System.Action<GameObject> OnPanelSwitch;

   private void Start()
   {
       triggerButton.onClick.AddListener(HandleButtonClick);
       OnPanelSwitch += SwitchToPanel;
   }

   private void OnDestroy()
   {
       if (triggerButton != null)
           triggerButton.onClick.RemoveListener(HandleButtonClick);

       OnPanelSwitch -= SwitchToPanel;
   }

   private void HandleButtonClick()
   {
       OnPanelSwitch?.Invoke(panelToOpen);
   }

   private void CloseAllPanels()
   {
       for (int i = 0; i < panelsParent.childCount; i++)
       {
           GameObject child = panelsParent.GetChild(i).gameObject;
           if (child.activeInHierarchy)
               child.SetActive(false);
       }
   }

   private void SwitchToPanel(GameObject targetPanel)
   {
       CloseAllPanels();

       if (targetPanel != null)
           targetPanel.SetActive(true);
   }

   public void OpenPanel(GameObject targetPanel)
   {
       OnPanelSwitch?.Invoke(targetPanel);
   }

   public void CloseAllMenuPanels()
   {
       CloseAllPanels();
   }
}