using System.Collections.Generic;
using UnityEngine;

// Manages music and sound effects playback with volume settings support through GameManager
public class AudioSystem : MonoBehaviour
{
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource[] sfxSources;
    [SerializeField] private AudioClip[] musicClips;
    [SerializeField] private AudioClipData[] soundEffects;

    private Dictionary<string, AudioClipData> sfxDict;
    private int currentSfxIndex = 0;

    [System.Serializable]
    public class AudioClipData
    {
        public string name;
        public AudioClip clip;
        [Range(0f, 1f)] public float volume = 1f;
    }

    private void Start()
    {
        InitializeAudio();
        SubscribeToVolumeEvents();
    }

    private void InitializeAudio()
    {
        sfxDict = new Dictionary<string, AudioClipData>();
        foreach (var sfx in soundEffects)
        {
            if (sfx.clip != null)
                sfxDict[sfx.name] = sfx;
        }
    }

    private void SubscribeToVolumeEvents()
    {
        var settingsSystem = GameManager.Instance?.settingsSystem;
        if (settingsSystem != null)
        {
            settingsSystem.OnMusicVolumeChanged += UpdateMusicVolumeEvent;
            settingsSystem.OnMasterVolumeChanged += UpdateMusicVolumeEvent;
        }
    }

    private void UpdateMusicVolumeEvent(float _) => UpdateMusicVolume();

    public void PlayMusic(int index)
    {
        if (musicSource != null && index >= 0 && index < musicClips.Length)
        {
            musicSource.clip = musicClips[index];
            UpdateMusicVolume();
            musicSource.Play();
        }
    }

    public void StopMusic()
    {
        musicSource?.Stop();
    }

    public void PlaySFX(string name)
    {
        if (sfxDict.TryGetValue(name, out AudioClipData data))
        {
            AudioSource source = GetSFXSource();
            if (source != null)
            {
                float finalVolume = data.volume * GetSFXVolume();
                source.PlayOneShot(data.clip, finalVolume);
            }
        }
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip != null)
        {
            AudioSource source = GetSFXSource();
            if (source != null)
            {
                source.PlayOneShot(clip, GetSFXVolume());
            }
        }
    }

    public void PlaySFX(string name, float volume)
    {
        if (sfxDict.TryGetValue(name, out AudioClipData data))
        {
            AudioSource source = GetSFXSource();
            if (source != null)
            {
                float finalVolume = volume * GetSFXVolume();
                source.PlayOneShot(data.clip, finalVolume);
            }
        }
    }

    public void PlaySFXWithPitch(string name, float pitch)
    {
        if (sfxDict.TryGetValue(name, out AudioClipData data))
        {
            AudioSource source = GetSFXSource();
            if (source != null)
            {
                float originalPitch = source.pitch;
                source.pitch = pitch;
                
                float finalVolume = data.volume * GetSFXVolume();
                source.PlayOneShot(data.clip, finalVolume);
                source.pitch = originalPitch;
            }
        }
    }

    private AudioSource GetSFXSource()
    {
        if (sfxSources == null || sfxSources.Length == 0) return null;
        
        AudioSource source = sfxSources[currentSfxIndex];
        currentSfxIndex = (currentSfxIndex + 1) % sfxSources.Length;
        return source;
    }

    public void UpdateMusicVolume()
    {
        if (musicSource != null)
        {
            musicSource.volume = GetMusicVolume();
        }
    }

    private float GetMusicVolume()
    {
        var settingsSystem = GameManager.Instance?.settingsSystem;
        return settingsSystem != null 
            ? settingsSystem.GetMasterVolumeNormalized() * settingsSystem.GetMusicVolumeNormalized() 
            : 0.7f;
    }

    private float GetSFXVolume()
    {
        var settingsSystem = GameManager.Instance?.settingsSystem;
        return settingsSystem != null 
            ? settingsSystem.GetMasterVolumeNormalized() * settingsSystem.GetSFXVolumeNormalized() 
            : 0.8f;
    }

    private void OnDestroy()
    {
        var settingsSystem = GameManager.Instance?.settingsSystem;
        if (settingsSystem != null)
        {
            settingsSystem.OnMusicVolumeChanged -= UpdateMusicVolumeEvent;
            settingsSystem.OnMasterVolumeChanged -= UpdateMusicVolumeEvent;
        }
    }
}