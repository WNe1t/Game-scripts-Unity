using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Links slider value to text display showing integer representation
// Updates text when slider value changes

public class NumberChangeSlider : MonoBehaviour
{
   [Header("Slider to Text Binding")]
   [SerializeField] private TextMeshProUGUI _textAgeNumberСhange;
   [SerializeField] private Slider _slider;
   private int _age;

   private void Start()
   {
       if (_textAgeNumberСhange == null)
       {
           if (GetComponent<Text>() != null)
               _textAgeNumberСhange = GetComponent<TextMeshProUGUI>();
       }

       if (_textAgeNumberСhange == null || _slider == null)
           return;

       _age = (int)_slider.value;
       _textAgeNumberСhange.text = _age.ToString();
       _slider.onValueChanged.AddListener(OnSliderValueChanged);
   }

   private void OnSliderValueChanged(float value)
   {
       _age = (int)value;
       _textAgeNumberСhange.text = _age.ToString();
   }

   private void OnDestroy()
   {
       if (_slider != null)
           _slider.onValueChanged.RemoveListener(OnSliderValueChanged);
   }
}