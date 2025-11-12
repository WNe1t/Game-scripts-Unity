using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

// Detects active microphone and displays its status with volume visualization
// Updates microphone text and volume bar with proper focus handling

public class MicrophoneDetection : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI microphoneText;
    [SerializeField] private Slider activeMicrophoneBar;
    [SerializeField] private float microphoneCheckInterval = 1.0f;
    [SerializeField] private string microphoneNotFoundKey = "microphone.not.found";
    
    private AudioClip _micClip;
    private string _currentMic;
    private float _smoothedVolume;
    private bool isDestroying = false;
    private bool wasApplicationFocused = true;
    private Coroutine micCheckCoroutine;
    private Coroutine micBarCoroutine;
    
    void Start()
    {
        if (microphoneText == null) return;
        
        if (activeMicrophoneBar != null)
            activeMicrophoneBar.interactable = false;

        LocalizationSystem.OnLanguageChanged += UpdateMicrophoneText;
        StartMicrophoneSystem();
    }

    void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus && !wasApplicationFocused) return;
        
        wasApplicationFocused = hasFocus;
        
        if (!hasFocus)
        {
            StopMicrophoneRecording();
        }
        else if (hasFocus && gameObject.activeInHierarchy && enabled)
        {
            UpdateMicrophoneText();
        }
    }

    void OnEnable()
    {
        if (Application.isFocused && wasApplicationFocused && !isDestroying)
        {
            StartMicrophoneSystem();
        }
    }

    void OnDisable()
    {
        StopMicrophoneSystem();
    }
    
    private void StartMicrophoneSystem()
    {
        if (isDestroying || microphoneText == null) return;
        
        StopMicrophoneSystem();
        UpdateMicrophoneText();
        
        micCheckCoroutine = StartCoroutine(MicrophoneCheckCoroutine());
        
        if (activeMicrophoneBar != null)
            micBarCoroutine = StartCoroutine(MicrophoneBarUpdateCoroutine());
    }
    
    private void StopMicrophoneSystem()
    {
        StopMicrophoneRecording();
        
        if (micCheckCoroutine != null)
        {
            StopCoroutine(micCheckCoroutine);
            micCheckCoroutine = null;
        }
        
        if (micBarCoroutine != null)
        {
            StopCoroutine(micBarCoroutine);
            micBarCoroutine = null;
        }
    }
    
    private void StopMicrophoneRecording()
    {
        if (_micClip != null && !string.IsNullOrEmpty(_currentMic))
        {
            Microphone.End(_currentMic);
            _micClip = null;
            _currentMic = null;
        }
    }
    
    private IEnumerator MicrophoneCheckCoroutine()
    {
        while (!isDestroying && gameObject.activeInHierarchy && enabled)
        {
            if (Application.isFocused)
            {
                UpdateMicrophoneText();
            }
            yield return new WaitForSeconds(microphoneCheckInterval);
        }
        micCheckCoroutine = null;
    }

    private IEnumerator MicrophoneBarUpdateCoroutine()
    {
        while (!isDestroying && gameObject.activeInHierarchy && enabled)
        {
            if (Application.isFocused)
            {
                UpdateMicrophoneBar();
            }
            else
            {
                _smoothedVolume = Mathf.Lerp(_smoothedVolume, 0f, Time.deltaTime * 5f);
                if (activeMicrophoneBar != null)
                    activeMicrophoneBar.value = _smoothedVolume;
            }
            yield return null;
        }
        micBarCoroutine = null;
    }
    
    private void UpdateMicrophoneText()
    {
        if (isDestroying || microphoneText == null) return;

        string activeMic = Microphone.devices.Length > 0 ? Microphone.devices[0] : "";
        
        if (string.IsNullOrEmpty(activeMic))
        {
            if (GameManager.Instance?.localizationSystem != null && GameManager.Instance.localizationSystem.IsReady())
            {
                microphoneText.text = GameManager.Instance.localizationSystem.GetText(microphoneNotFoundKey);
            }
            else
            {
                microphoneText.text = "None";
            }
        }
        else
        {
            microphoneText.text = activeMic;
        }
        
        if (!string.IsNullOrEmpty(activeMic) && activeMic != _currentMic)
        {
            if (_micClip != null) Microphone.End(_currentMic);
            _currentMic = activeMic;
            _micClip = Microphone.Start(_currentMic, true, 1, 44100);
        }
        else if (string.IsNullOrEmpty(activeMic) && _micClip != null)
        {
            StopMicrophoneRecording();
        }
    }
    
    private void UpdateMicrophoneBar()
    {
        if (activeMicrophoneBar == null || isDestroying) return;
        
        if (_micClip != null && !string.IsNullOrEmpty(_currentMic) && Microphone.IsRecording(_currentMic))
        {
            float[] samples = new float[128];
            int pos = Microphone.GetPosition(_currentMic) - 128;
            if (pos < 0) return;
            
            _micClip.GetData(samples, pos);
            
            float sum = 0f;
            for (int i = 0; i < samples.Length; i++)
                sum += Mathf.Abs(samples[i]);
            
            float targetVolume = sum / samples.Length * 10f;
            _smoothedVolume = Mathf.Lerp(_smoothedVolume, targetVolume, Time.deltaTime * 8f);
            activeMicrophoneBar.value = _smoothedVolume;
        }
        else
        {
            _smoothedVolume = Mathf.Lerp(_smoothedVolume, 0f, Time.deltaTime * 5f);
            activeMicrophoneBar.value = _smoothedVolume;
        }
    }

    public void ForceCheckMicrophone()
    {
        if (!isDestroying && Application.isFocused && gameObject.activeInHierarchy && enabled)
            UpdateMicrophoneText();
    }

    public void SetMicrophoneNotFoundKey(string key)
    {
        if (isDestroying) return;
        microphoneNotFoundKey = key;
        UpdateMicrophoneText();
    }

    private void OnDestroy()
    {
        isDestroying = true;
        LocalizationSystem.OnLanguageChanged -= UpdateMicrophoneText;
        StopMicrophoneSystem();
    }
}