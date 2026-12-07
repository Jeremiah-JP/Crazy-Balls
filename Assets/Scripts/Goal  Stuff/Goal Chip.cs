using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GoalChip : MonoBehaviour
{
    public RectTransform starFill;
    public Image starOutline;
    public TMP_Text text;
    public Image highlight;

    [Header("Look")]
    public Color failColor = new Color(.43f, .38f, .44f);
    public float popTime = .4f;
    public float overshoot = 1.35f;
    public float wiggleAngle = 6f;
    public float wiggleTime = .3f;

    [Header("Sound")]
    public AudioClip earnSound;
    public AudioClip failSound;
    [Range(0f, 1f)] public float volume = .8f;

    public bool Earned { get; private set; }
    public bool Failed { get; private set; }

    Color outlineStart;
    Color textStart;
    Color highlightStart;
    AudioSource source;

    void Awake()
    {
        outlineStart = starOutline.color;
        textStart = text.color;
        highlightStart = highlight.color;
        source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0f;
    }

    public void Earn(float delay = 0f, float pitch = 1f)
    {
        if (Earned || Failed) return;
        Earned = true;
        StartCoroutine(EarnRoutine(delay, pitch));
    }

    public void Fail()
    {
        if (Earned || Failed) return;
        Failed = true;
        starOutline.color = failColor;
        text.color = failColor;
        text.fontStyle |= FontStyles.Strikethrough;
        Play(failSound, 1f);
        StartCoroutine(Wiggle());
    }

    public void ResetChip()
    {
        StopAllCoroutines();
        Earned = false;
        Failed = false;
        starFill.localScale = Vector3.zero;
        starOutline.color = outlineStart;
        text.color = textStart;
        text.fontStyle &= ~FontStyles.Strikethrough;
        highlight.color = highlightStart;
        transform.localRotation = Quaternion.identity;
    }

    IEnumerator EarnRoutine(float delay, float pitch)
    {
        if (delay > 0f) yield return new WaitForSecondsRealtime(delay);
        Play(earnSound, pitch);
        Color h = highlight.color;
        h.a = 1f;
        highlight.color = h;
        float e = 0f;
        while (e < popTime)
        {
            e += Time.unscaledDeltaTime;
            float p = Mathf.Clamp01(e / popTime);
            float s = p < .6f
                ? Mathf.Lerp(0f, overshoot, 1f - (1f - p / .6f) * (1f - p / .6f))
                : Mathf.Lerp(overshoot, 1f, (p - .6f) / .4f);
            starFill.localScale = Vector3.one * s;
            yield return null;
        }
        starFill.localScale = Vector3.one;
    }

    IEnumerator Wiggle()
    {
        float e = 0f;
        while (e < wiggleTime)
        {
            e += Time.unscaledDeltaTime;
            float fade = 1f - e / wiggleTime;
            float angle = Mathf.Sin(e * 60f) * wiggleAngle * fade;
            transform.localRotation = Quaternion.Euler(0f, 0f, angle);
            yield return null;
        }
        transform.localRotation = Quaternion.identity;
    }

    void Play(AudioClip clip, float pitch)
    {
        if (!clip) return;
        source.pitch = pitch;
        source.PlayOneShot(clip, volume);
    }
}
