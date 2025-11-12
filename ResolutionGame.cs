using UnityEngine;
using UnityEngine.UI;

// manages screen resolution changes via Toggle UI element
// automatically checks and applies resolution settings on toggle activation

public class ResolutionGame : MonoBehaviour
{
    [Header("Resolution Settings")]
    [SerializeField] private int targetWidth = 1920;
    [SerializeField] private int targetHeight = 1080;
    [SerializeField] private FullScreenMode fullScreenMode = FullScreenMode.FullScreenWindow;
    
    private Toggle toggle;
    
    private void Start()
    {
        toggle = GetComponent<Toggle>();
        
        if (toggle != null)
        {
            toggle.onValueChanged.AddListener(OnToggleChanged);
            CheckCurrentResolution();
        }
    }
    
    private void OnDestroy()
    {
        if (toggle != null)
        {
            toggle.onValueChanged.RemoveListener(OnToggleChanged);
        }
    }
    
    private void OnToggleChanged(bool isOn)
    {
        if (isOn)
        {
            ApplyResolution();
        }
    }
    
    private void ApplyResolution()
    {
        try
        {
            Screen.SetResolution(targetWidth, targetHeight, fullScreenMode);
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Failed to apply resolution {targetWidth}x{targetHeight}: {e.Message}");
        }
    }
    
    private void CheckCurrentResolution()
    {
        bool isCurrentResolution = (Screen.width == targetWidth && Screen.height == targetHeight);
        
        if (toggle != null)
        {
            toggle.SetIsOnWithoutNotify(isCurrentResolution);
        }
    }
    
    public void SetResolution(int width, int height)
    {
        targetWidth = width;
        targetHeight = height;
    }
    
    public void SetFullScreenMode(FullScreenMode mode)
    {
        fullScreenMode = mode;
    }
    
    public void ForceApplyResolution()
    {
        ApplyResolution();
    }
    
    public Vector2Int GetTargetResolution()
    {
        return new Vector2Int(targetWidth, targetHeight);
    }
}