using UnityEngine;
using TMPro;

// Automatically localizes TextMeshProUGUI text based on localization key
// Updates text when language changes through LocalizationSystem events

[RequireComponent(typeof(TextMeshProUGUI))]
public class LocalizedText : MonoBehaviour
{
   [SerializeField] private string key;

   private TextMeshProUGUI uiText;

   void Start()
   {
       uiText = GetComponent<TextMeshProUGUI>();
       LocalizationSystem.OnLanguageChanged += UpdateText;
       UpdateText();
   }

   private void OnDestroy()
   {
       LocalizationSystem.OnLanguageChanged -= UpdateText;
   }

   private void UpdateText()
   {
       if (GameManager.Instance?.localizationSystem == null || !GameManager.Instance.localizationSystem.IsReady()) 
           return;

       string localized = GameManager.Instance.localizationSystem.GetText(key);
       uiText.text = localized;
   }
}