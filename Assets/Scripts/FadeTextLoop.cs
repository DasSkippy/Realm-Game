using System.Collections;
using UnityEngine;
using TMPro;

public class FadeTextLoop : MonoBehaviour
{
    public TextMeshProUGUI text;
    public CanvasGroup canvasGroup;

    public float fadeInTime = 0.2f;
    public float visibleTime = 1.5f;
    public float fadeOutTime = 1f;

    private Coroutine currentRoutine;

    private void Start()
    {
        text = GetComponent<TextMeshProUGUI>();
        canvasGroup = GetComponent<CanvasGroup>();
    }

    public void Show(string itemName)
    {
        text.text = itemName;

        // Restart if already running
        if (currentRoutine != null)
            StopCoroutine(currentRoutine);

        currentRoutine = StartCoroutine(ShowRoutine());
    }

    private IEnumerator ShowRoutine()
    {
        // Fade In
        yield return Fade(0, 1, fadeInTime);

        // Stay visible
        yield return new WaitForSeconds(visibleTime);

        // Fade Out
        yield return Fade(1, 0, fadeOutTime);
    }

    private IEnumerator Fade(float start, float end, float duration)
    {
        float time = 0;

        while (time < duration)
        {
            canvasGroup.alpha = Mathf.Lerp(start, end, time / duration);
            time += Time.deltaTime;
            yield return null;
        }

        canvasGroup.alpha = end;
    }
}