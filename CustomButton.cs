using UnityEngine.UI;
using UnityEngine.EventSystems;

// Custom button that triggers onClick on press (OnPointerDown) instead of release (OnPointerClick)
public class CustomButton : Button
{
    public override void OnPointerDown(PointerEventData eventData)
    {
        base.OnPointerDown(eventData);

        if (interactable && eventData.button == PointerEventData.InputButton.Left)
        {
            onClick.Invoke();
        }
    }

    public override void OnPointerClick(PointerEventData eventData)
    {
        // it's still being done
    }
}