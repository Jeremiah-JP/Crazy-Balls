using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class GoalIntro : MonoBehaviour
{
    public RectTransform label;
    public RectTransform[] pills;
    public Image[] borders;
    public float startDelay = .3f;
    public float stagger = .12f;
    public float popTime = .35f;
    public float overshoot = 1.15f;
    public bool flashBorders = true;
    public Color flashColor = new Color(.95f, .76f, .29f);
    public float flashTime = .45f;
    public bool playOnStart = true;
    public bool skipOnRetry = true;

    [Header("Sound")]
    public AudioClip popSound;
    [Range(0f, 1f)] public float volume = .7f;
    public float basePitch = 1f;
    public float pitchStep = .12f;
    public float pitchJitter = .02f;

    Color[] borderColors;
    AudioSource[] sources;

    void Awake()
    {
        borderColors = new Color[borders.Length];
        for (int i = 0; i < borders.Length; i++) borderColors[i] = borders[i].color;
        sources = new AudioSource[pills.Length];
        for (int i = 0; i < pills.Length; i++)
        {
            sources[i] = gameObject.AddComponent<AudioSource>();
            sources[i].playOnAwake = false;
            sources[i].spatialBlend = 0f;
        }
    }

    void Start()
    {
        if (skipOnRetry && PuzzleBoard.Retrying) return;
        if (playOnStart) Play();
    }

    public void Play()
    {
        StopAllCoroutines();
        StartCoroutine(Run());
    }

    IEnumerator Run()
    {
        if (label) label.localScale = Vector3.zero;
        foreach (var p in pills) p.localScale = Vector3.zero;
        yield return new WaitForSecondsRealtime(startDelay);
        if (label) StartCoroutine(Pop(label, 0f, -1));
        for (int i = 0; i < pills.Length; i++)
            StartCoroutine(Pop(pills[i], stagger * (i + 1), i));
    }

    IEnumerator Pop(RectTransform t, float delay, int index)
    {
        if (delay > 0) yield return new WaitForSecondsRealtime(delay);
        if (index >= 0) PlaySound(index);
        float e = 0f;
        while (e < popTime)
        {
            e += Time.unscaledDeltaTime;
            t.localScale = Vector3.one * Curve(Mathf.Clamp01(e / popTime));
            yield return null;
        }
        t.localScale = Vector3.one;
        if (flashBorders && index >= 0 && index < borders.Length)
            yield return Flash(index);
    }

    void PlaySound(int index)
    {
        if (!popSound) return;
        var s = sources[index];
        s.pitch = basePitch + pitchStep * index + Random.Range(-pitchJitter, pitchJitter);
        s.PlayOneShot(popSound, volume);
    }

    IEnumerator Flash(int i)
    {
        float e = 0f;
        while (e < flashTime)
        {
            e += Time.unscaledDeltaTime;
            borders[i].color = Color.Lerp(flashColor, borderColors[i], e / flashTime);
            yield return null;
        }
        borders[i].color = borderColors[i];
    }

    float Curve(float p)
    {
        if (p < .6f)
        {
            float a = p / .6f;
            return Mathf.Lerp(0f, overshoot, 1f - (1f - a) * (1f - a));
        }
        return Mathf.Lerp(overshoot, 1f, (p - .6f) / .4f);
    }
}