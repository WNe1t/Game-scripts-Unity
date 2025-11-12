using UnityEngine;
using UnityEngine.EventSystems;

// Plays sound on UI element hover with cooldown, volume and pitch settings support
public class ButtonSoundHover : MonoBehaviour, IPointerEnterHandler
{
    [SerializeField] private string hoverSoundName = "button_hover";
    [SerializeField] private bool playOnHover = true;
    [SerializeField] private float volume = 1.0f;
    [SerializeField] private float pitch = 1.0f;
    [SerializeField] private float cooldownTime = 0.1f;
    [SerializeField] private bool useGlobalCooldown = true;
    
    private static float lastGlobalPlayTime = 0f;
    private float lastLocalPlayTime = 0f;

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (playOnHover && CanPlaySound())
            PlayHoverSound();
    }

    private bool CanPlaySound()
    {
        float currentTime = Time.time;
        float lastPlayTime = useGlobalCooldown ? lastGlobalPlayTime : lastLocalPlayTime;
        return currentTime - lastPlayTime >= cooldownTime;
    }

    private void PlayHoverSound()
    {
        if (GameManager.Instance?.audioSystem == null) return;

        float currentTime = Time.time;
        if (useGlobalCooldown)
            lastGlobalPlayTime = currentTime;
        else
            lastLocalPlayTime = currentTime;
        
        var audioManager = GameManager.Instance.audioSystem;
        
        if (pitch != 1.0f)
            audioManager.PlaySFXWithPitch(hoverSoundName, pitch);
        else if (volume != 1.0f)
            audioManager.PlaySFX(hoverSoundName, volume);
        else
            audioManager.PlaySFX(hoverSoundName);
    }

    public void PlayHoverSoundManually()
    {
        if (CanPlaySound())
            PlayHoverSound();
    }
}