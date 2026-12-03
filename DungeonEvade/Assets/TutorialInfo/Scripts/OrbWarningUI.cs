
using System.Collections;
using UnityEngine;

public class OrbWarningUI : MonoBehaviour
{
    public CanvasGroup canvasGroup;
    public float fadeDuration = 1f;
    public float displayDuration = 3f;

    public void ShowWarning()
    {
        StopAllCoroutines();
        StartCoroutine(PlayWarning());
    }

    private IEnumerator PlayWarning()
    {
        canvasGroup.alpha = 0f;

        // Fade in
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(0f, 1f, elapsed / fadeDuration);
            yield return null;
        }

        canvasGroup.alpha = 1f;

        // Stay visible
        yield return new WaitForSeconds(displayDuration);

        // Fade out
        elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(1f, 0f, elapsed / fadeDuration);
            yield return null;
        }

        canvasGroup.alpha = 0f;
    }
}
