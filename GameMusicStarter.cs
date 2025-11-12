using UnityEngine;

// Automatically starts background music on game start with optional delay
// uses AudioManager through GameManager to play music by index

public class GameMusicStarter : MonoBehaviour
{
    [Header("Music Settings")]
    [SerializeField] private int musicClipIndex = 0;
    [SerializeField] private bool playOnStart = true;
    [SerializeField] private float delayBeforeStart = 0f;
    
    private void Start()
    {
        if (playOnStart)
        {
            if (delayBeforeStart > 0f)
            {
                Invoke(nameof(StartMusic), delayBeforeStart);
            }
            else
            {
                StartMusic();
            }
        }
    }
    
    private void StartMusic()
    {
        if (GameManager.Instance?.audioSystem != null)
        {
            GameManager.Instance.audioSystem.PlayMusic(musicClipIndex);
        }
        else
        {
            Debug.LogWarning("GameMusicStarter: AudioManager not found in GameManager!");
        }
    }
}