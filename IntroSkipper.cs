using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// Automatically skips intro scene after specified wait time
// Loads main menu scene after delay

public class IntroSkipper : MonoBehaviour
{
    [SerializeField] private int waitTime = 12;
    
    void Start()
    {
        StartCoroutine(WaitForLevel());
    }
    
    IEnumerator WaitForLevel()
    {
        yield return new WaitForSeconds(waitTime);
        SceneManager.LoadScene("MainMenu");
    }
}