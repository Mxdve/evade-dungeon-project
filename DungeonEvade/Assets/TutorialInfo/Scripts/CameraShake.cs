
using System.Collections;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    [Header("Shake Settings")]
    public float shakeDuration = 3f;
    public float shakeIntensity = 0.25f;
    public float shakeFrequency = 25f;

    private Vector3 originalPosition;
    private Coroutine shakeCoroutine;

    private void Awake()
    {
        originalPosition = transform.localPosition;
    }

    public void Shake()
    {
        if (shakeCoroutine != null)
        {
            StopCoroutine(shakeCoroutine);
        }

        shakeCoroutine = StartCoroutine(ShakeRoutine());
    }

    private IEnumerator ShakeRoutine()
    {
        float elapsed = 0f;

        while (elapsed < shakeDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(elapsed / shakeDuration);

            // Gradually reduce the shake intensity.
            float currentIntensity =
                shakeIntensity * (1f - progress) * (1f - progress);

            float x = Mathf.PerlinNoise(Time.unscaledTime * shakeFrequency, 0f) * 2f - 1f;
            float y = Mathf.PerlinNoise(0f, Time.unscaledTime * shakeFrequency) * 2f - 1f;

            transform.localPosition = originalPosition +
                new Vector3(x, y, 0f) * currentIntensity;

            yield return null;
        }

        transform.localPosition = originalPosition;
        shakeCoroutine = null;
    }
}
