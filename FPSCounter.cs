using UnityEngine;
using UnityEngine.UI;

// Displays current FPS (frames per second) on UI Text element
// Updates at specified intervals to show performance metrics

public class FPSCounter : MonoBehaviour
{
    [Header("FPS Settings")]
    public Text fpsText;
    public float updateInterval = 0.5f;
    
    private float accum = 0.0f;
    private int frames = 0;
    private float timeLeft;
    
    void Start()
    {
        if (fpsText == null)
        {
            fpsText = GetComponentInChildren<Text>();
        }
        
        timeLeft = updateInterval;
    }
    
    void Update()
    {
        timeLeft -= Time.deltaTime;
        accum += Time.timeScale / Time.deltaTime;
        ++frames;
        
        if (timeLeft <= 0.0)
        {
            float fps = accum / frames;
            string format = System.String.Format("{0:F0} FPS", fps);
            
            if (fpsText != null)
            {
                fpsText.text = format;
            }
            
            timeLeft = updateInterval;
            accum = 0.0f;
            frames = 0;
        }
    }
}