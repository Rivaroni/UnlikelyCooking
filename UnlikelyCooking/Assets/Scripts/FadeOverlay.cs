using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FadeOverlay : MonoBehaviour
{
    private CanvasGroup canvasGroup;
    [SerializeField] public bool startFadeOut = false;

    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        canvasGroup.alpha = 1;
        if(startFadeOut)
            StartCoroutine(FadeOut(3));
    }

    public IEnumerator FadeIn(float time)
    {
        yield return StartCoroutine(Fade(0, 1, time));
    }

    public IEnumerator FadeOut(float time)
    {
        if (startFadeOut)
        {
            if(GameHandler.Instance != null)
                GameHandler.Instance.TriggerEverythingComeIn(0.35f);
        }
        yield return StartCoroutine(Fade(1, 0, time));
    }

    public IEnumerator Fade(float from, float to, float time)
    {
        canvasGroup.alpha = from;
        float elapsed = 0f;

        while (elapsed < time)
        {
            float factor = elapsed / time;
            canvasGroup.alpha = Mathf.Lerp(from, to, factor);
            elapsed += Time.deltaTime;
            yield return null;
        }

        canvasGroup.alpha = to; // Ensure we end at the exact target value
    }
}