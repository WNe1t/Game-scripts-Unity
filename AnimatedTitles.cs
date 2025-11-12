using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

// automatically scrolls ScrollRect down when the object is activated until the user starts interacting with the interface

public class AutoScrollOnActivate : MonoBehaviour, IPointerDownHandler
{
    [SerializeField] private ScrollRect scrollRect;
    [SerializeField] private GameObject targetObject;
    [SerializeField] private float scrollSpeed = 12f;

    private bool userInteracted = false;

    private void OnEnable()
    {
        scrollRect.verticalNormalizedPosition = 1f;
        userInteracted = false;
        StartCoroutine(AutoScroll());
    }

    private IEnumerator AutoScroll()
    {
        yield return new WaitUntil(() => targetObject.activeInHierarchy);

        if (userInteracted) yield break;

        float time = 0f;
        while (time < scrollSpeed && !userInteracted)
        {
            time += Time.deltaTime;
            scrollRect.verticalNormalizedPosition = Mathf.Lerp(1f, 0f, time / scrollSpeed);
            yield return null;
        }

        if (!userInteracted)
            scrollRect.verticalNormalizedPosition = 0f;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        userInteracted = true;
        StopAllCoroutines();
    }
}