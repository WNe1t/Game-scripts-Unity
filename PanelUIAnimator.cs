using UnityEngine;
using System.Collections;

// Animates UI panels with sequential fade-in effect
// Automatically adds CanvasGroup components if missing

public class PanelUIAnimator : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private GameObject GameObjectContentsPanels;
    [SerializeField] private GameObject[] panelsToAnimate;

    [Header("Animation Settings")]
    [SerializeField] private float delayBetweenPanels = 0.1f;
    [SerializeField] private float fadeSpeed = 5f;
    [SerializeField] private float targetAlpha = 1f;

    private CanvasGroup[] panelCanvasGroups;
    private float[] originalAlphas;

    void Start()
    {
        SetupPanels();
        StartCoroutine(ShowPanels());
    }

    void OnEnable()
    {
        if (panelCanvasGroups != null)
        {
            ResetPanels();
            StartCoroutine(ShowPanels());
        }
    }

    private void SetupPanels()
    {
        // Use child objects if panelsToAnimate array is empty
        if (panelsToAnimate == null || panelsToAnimate.Length == 0)
        {
            int childCount = GameObjectContentsPanels.transform.childCount;
            panelsToAnimate = new GameObject[childCount];
            for (int i = 0; i < childCount; i++)
            {
                panelsToAnimate[i] = GameObjectContentsPanels.transform.GetChild(i).gameObject;
            }
        }

        panelCanvasGroups = new CanvasGroup[panelsToAnimate.Length];
        originalAlphas = new float[panelsToAnimate.Length];

        for (int i = 0; i < panelsToAnimate.Length; i++)
        {
            CanvasGroup canvasGroup = panelsToAnimate[i].GetComponent<CanvasGroup>();

            if (canvasGroup == null)
                canvasGroup = panelsToAnimate[i].AddComponent<CanvasGroup>();

            originalAlphas[i] = canvasGroup.alpha > 0 ? canvasGroup.alpha : targetAlpha;
            panelCanvasGroups[i] = canvasGroup;
        }

        ResetPanels();
    }

    private void ResetPanels()
    {
        for (int i = 0; i < panelCanvasGroups.Length; i++)
        {
            panelCanvasGroups[i].alpha = 0f;
        }
    }

    private IEnumerator ShowPanels()
    {
        for (int i = 0; i < panelCanvasGroups.Length; i++)
        {
            StartCoroutine(FadeInPanel(panelCanvasGroups[i], originalAlphas[i]));
            yield return new WaitForSeconds(delayBetweenPanels);
        }
    }

    private IEnumerator FadeInPanel(CanvasGroup canvasGroup, float targetAlpha)
    {
        while (canvasGroup.alpha < targetAlpha)
        {
            canvasGroup.alpha += Time.deltaTime * fadeSpeed;
            yield return null;
        }
        canvasGroup.alpha = targetAlpha;
    }
}