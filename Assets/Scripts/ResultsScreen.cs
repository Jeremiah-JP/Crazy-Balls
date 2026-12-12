using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ResultsScreen : MonoBehaviour
{
    [System.Serializable]
    public class StarSlot
    {
        public RectTransform fill;
        public Image outline;
        public TMP_Text caption;
    }

    public GameManager game;
    public LevelGoals goals;

    [Header("Text")]
    public TMP_Text levelLabel;
    public TMP_Text title;
    public TMP_Text levelNumberSource;
    public TMP_Text levelNameSource;

    [Header("Stars")]
    public StarSlot[] stars;
    public Color earnedCaption = new Color(.914f, .851f, .776f);
    public Color failedCaption = new Color(.6f, .54f, .6f);
    public Color failedOutline = new Color(.365f, .302f, .353f);

    [Header("Tiles")]
    public TMP_Text ballsNumber;
    public TMP_Text fundsNumber;
    public RectTransform chip;
    public TMP_Text chipText;

    [Header("Groups")]
    public CanvasGroup overlay;
    public RectTransform panel;
    public CanvasGroup titleGroup;
    public CanvasGroup tilesGroup;
    public CanvasGroup buttonsGroup;

    [Header("Timing")]
    public float riseDistance = 18f;
    public float riseTime = .3f;
    public float starStagger = .18f;
    public float countTime = .6f;

    [Header("Sound")]
    public AudioClip starSound;
    public AudioClip missSound;
    [Range(0f, 1f)] public float volume = .8f;
    public float pitchStep = .12f;

    AudioSource source;
    Color[] outlineStart;
    Vector2 titleHome;
    Vector2 tilesHome;
    Vector2 buttonsHome;
    bool ready;

    void Awake()
    {
        source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0f;
        outlineStart = new Color[stars.Length];
        for (int i = 0; i < stars.Length; i++) outlineStart[i] = stars[i].outline.color;
        if (titleGroup) titleHome = ((RectTransform)titleGroup.transform).anchoredPosition;
        if (tilesGroup) tilesHome = ((RectTransform)tilesGroup.transform).anchoredPosition;
        if (buttonsGroup) buttonsHome = ((RectTransform)buttonsGroup.transform).anchoredPosition;
        ready = true;
    }

    public void Play()
    {
        if (!ready || !game || !game.puzzle) return;
        StopAllCoroutines();
        StartCoroutine(Show());
    }

    IEnumerator Show()
    {
        bool won = game.State == GameState.Won;
        int saved = won ? game.RemainingBalls : 0;
        int after = game.puzzle.Money;
        int reward = won ? game.puzzle.clearReward : 0;
        int before = after - reward;
        GoalChip[] chips = goals ? new[] { goals.clearTarget, goals.saveBalls, goals.noPurchases } : new GoalChip[0];

        if (levelLabel)
        {
            string number = levelNumberSource ? levelNumberSource.text.ToUpper() : "";
            string name = levelNameSource ? levelNameSource.text.ToUpper() : "";
            levelLabel.text = name.Length > 0 ? $"{number} · {name}" : number;
        }
        if (title) title.text = won ? "Level clear!" : "Out of balls";

        for (int i = 0; i < stars.Length; i++)
        {
            var s = stars[i];
            s.fill.localScale = Vector3.zero;
            s.outline.color = outlineStart[i];
            s.outline.rectTransform.localRotation = Quaternion.identity;
            if (i < chips.Length && chips[i]) s.caption.text = chips[i].text.text;
            s.caption.color = earnedCaption;
            s.caption.fontStyle &= ~FontStyles.Strikethrough;
        }

        if (ballsNumber) ballsNumber.text = "0";
        if (fundsNumber) fundsNumber.text = $"${before}";
        if (chip)
        {
            chip.gameObject.SetActive(won && reward > 0);
            chip.localScale = Vector3.zero;
        }
        if (chipText) chipText.text = $"+${reward}";

        if (overlay) overlay.alpha = 0f;
        if (panel) panel.localScale = Vector3.one * .85f;
        Hide(titleGroup, titleHome);
        Hide(tilesGroup, tilesHome);
        Hide(buttonsGroup, buttonsHome);

        StartCoroutine(FadeOverlay());
        yield return Wait(.1f);
        StartCoroutine(PanelPop());
        yield return Wait(.25f);
        StartCoroutine(Rise(titleGroup, titleHome));
        StartCoroutine(Rise(buttonsGroup, buttonsHome, .2f));
        yield return Wait(.35f);

        int earnedCount = 0;
        for (int i = 0; i < stars.Length; i++)
        {
            bool earned = i < chips.Length && chips[i] && chips[i].Earned;
            if (earned)
            {
                StartCoroutine(PopStar(stars[i].fill, 1f + pitchStep * earnedCount));
                earnedCount++;
            }
            else StartCoroutine(Miss(stars[i]));
            yield return Wait(starStagger);
        }

        StartCoroutine(Rise(tilesGroup, tilesHome));
        yield return Wait(.15f);

        float e = 0f;
        while (e < countTime)
        {
            e += Time.unscaledDeltaTime;
            float p = Mathf.Clamp01(e / countTime);
            float eased = 1f - (1f - p) * (1f - p);
            if (ballsNumber) ballsNumber.text = Mathf.RoundToInt(saved * eased).ToString();
            if (fundsNumber) fundsNumber.text = $"${Mathf.RoundToInt(Mathf.Lerp(before, after, eased))}";
            yield return null;
        }
        if (ballsNumber) ballsNumber.text = saved.ToString();
        if (fundsNumber) fundsNumber.text = $"${after}";

        if (chip && chip.gameObject.activeSelf) yield return Pop(chip, 1.35f);
    }

    void Hide(CanvasGroup g, Vector2 home)
    {
        if (!g) return;
        g.alpha = 0f;
        ((RectTransform)g.transform).anchoredPosition = home + Vector2.down * riseDistance;
    }

    IEnumerator FadeOverlay()
    {
        if (!overlay) yield break;
        float e = 0f;
        while (e < .25f)
        {
            e += Time.unscaledDeltaTime;
            overlay.alpha = Mathf.Clamp01(e / .25f);
            yield return null;
        }
        overlay.alpha = 1f;
    }

    IEnumerator PanelPop()
    {
        if (!panel) yield break;
        float e = 0f;
        const float time = .35f;
        while (e < time)
        {
            e += Time.unscaledDeltaTime;
            float p = Mathf.Clamp01(e / time);
            float s = p < .7f
                ? Mathf.Lerp(.85f, 1.04f, 1f - (1f - p / .7f) * (1f - p / .7f))
                : Mathf.Lerp(1.04f, 1f, (p - .7f) / .3f);
            panel.localScale = Vector3.one * s;
            yield return null;
        }
        panel.localScale = Vector3.one;
    }

    IEnumerator Rise(CanvasGroup g, Vector2 home, float delay = 0f)
    {
        if (!g) yield break;
        if (delay > 0f) yield return Wait(delay);
        var rt = (RectTransform)g.transform;
        Vector2 start = home + Vector2.down * riseDistance;
        float e = 0f;
        while (e < riseTime)
        {
            e += Time.unscaledDeltaTime;
            float p = Mathf.Clamp01(e / riseTime);
            float eased = 1f - (1f - p) * (1f - p);
            g.alpha = eased;
            rt.anchoredPosition = Vector2.Lerp(start, home, eased);
            yield return null;
        }
        g.alpha = 1f;
        rt.anchoredPosition = home;
    }

    IEnumerator PopStar(RectTransform fill, float pitch)
    {
        Play(starSound, pitch);
        yield return Pop(fill, 1.3f);
    }

    IEnumerator Miss(StarSlot s)
    {
        Play(missSound, 1f);
        s.outline.color = failedOutline;
        s.caption.color = failedCaption;
        s.caption.fontStyle |= FontStyles.Strikethrough;
        var rt = s.outline.rectTransform;
        float e = 0f;
        const float time = .4f;
        while (e < time)
        {
            e += Time.unscaledDeltaTime;
            float fade = 1f - e / time;
            rt.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(e * 45f) * 12f * fade);
            yield return null;
        }
        rt.localRotation = Quaternion.identity;
    }

    IEnumerator Pop(RectTransform t, float peak)
    {
        float e = 0f;
        const float time = .4f;
        while (e < time)
        {
            e += Time.unscaledDeltaTime;
            float p = Mathf.Clamp01(e / time);
            float s = p < .6f
                ? Mathf.Lerp(0f, peak, 1f - (1f - p / .6f) * (1f - p / .6f))
                : Mathf.Lerp(peak, 1f, (p - .6f) / .4f);
            t.localScale = Vector3.one * s;
            yield return null;
        }
        t.localScale = Vector3.one;
    }

    void Play(AudioClip clip, float pitch)
    {
        if (!clip) return;
        source.pitch = pitch;
        source.PlayOneShot(clip, volume);
    }

    WaitForSecondsRealtime Wait(float t) => new WaitForSecondsRealtime(t);
}
