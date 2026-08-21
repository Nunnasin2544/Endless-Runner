using System.Collections;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    private Vector3 originalLocalPos;
    private Coroutine shakeRoutine;

    private readonly float defaultDuration = 0.2f;
    private readonly float defaultMagnitude = 0.15f;

    private void Awake()
    {
        originalLocalPos = transform.localPosition;
    }

    public void Shake(float duration = -1f, float magnitude = -1f)
    {
        if (duration < 0f)
            duration = defaultDuration;

        if (magnitude < 0f)
            magnitude = defaultMagnitude;

        if (shakeRoutine != null)
            StopCoroutine(shakeRoutine);

        shakeRoutine = StartCoroutine(ShakeRoutine(duration, magnitude));
    }

    private IEnumerator ShakeRoutine(float duration, float magnitude)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;

            float offsetX = Random.Range(-1f, 1f) * magnitude;
            float offsetY = Random.Range(-1f, 1f) * magnitude;
            transform.localPosition = originalLocalPos + new Vector3(offsetX, offsetY, 0f);

            yield return null;
        }

        transform.localPosition = originalLocalPos;
    }
}