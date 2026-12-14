using System.Collections;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    public static CameraShake Instance { get; private set; }

    private Vector3 originalPos;
    private float remainingDuration;
    private float totalDuration;
    private float currentMagnitude;
    private Coroutine shakeRoutine;

    private void Awake()
    {
        Instance = this;
        originalPos = transform.localPosition;
    }

    public static void Shake(float duration = 0.12f, float magnitude = 0.1f)
    {
        Debug.Log($"Shaking camera for {duration} seconds with magnitude {magnitude}");
        if (Instance) Instance.Trigger(duration, magnitude);
    }

    public void Trigger(float duration, float magnitude)
    {
        if (shakeRoutine == null)
        {
            originalPos = transform.localPosition;
            remainingDuration = duration;
            totalDuration = duration;
            currentMagnitude = magnitude;
            shakeRoutine = StartCoroutine(ShakeRoutine());
        }
        else
        {
            remainingDuration = Mathf.Max(remainingDuration, duration);
            totalDuration = Mathf.Max(totalDuration, remainingDuration);
            currentMagnitude = Mathf.Max(currentMagnitude, magnitude);
        }
    }

    private IEnumerator ShakeRoutine()
    {
        while (remainingDuration > 0f)
        {
            float damper = totalDuration > 0f ? remainingDuration / totalDuration : 0f;
            Vector2 offset = Random.insideUnitCircle * (currentMagnitude * damper);
            transform.localPosition = originalPos + new Vector3(offset.x, offset.y, 0f);

            remainingDuration -= Time.deltaTime;
            yield return null;
        }

        transform.localPosition = originalPos;
        currentMagnitude = 0f;
        shakeRoutine = null;
    }
}