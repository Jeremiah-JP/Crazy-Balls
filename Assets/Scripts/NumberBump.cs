using System.Globalization;
using System.Text;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class NumberBump : MonoBehaviour
{
    public float bumpScale = 1.25f;
    public float speed = 12f;
    public bool flashColor = true;
    public Color upColor = new Color(0.56f, 0.82f, 0.54f);
    public Color downColor = new Color(0.96f, 0.65f, 0.73f);
    public float flashTime = 0.35f;

    TMP_Text label;
    RectTransform rect;
    Vector3 baseScale;
    Color baseColor;
    string lastText;
    float lastValue;
    bool hasValue;
    float boost;
    float flashTimer;
    Color flashTarget;

    void Awake()
    {
        label = GetComponent<TMP_Text>();
        rect = (RectTransform)transform;
        baseScale = rect.localScale;
        baseColor = label.color;
    }

    void OnEnable()
    {
        lastText = null;
    }

    void OnDisable()
    {
        rect.localScale = baseScale;
        label.color = baseColor;
        boost = 0f;
        flashTimer = 0f;
    }

    void LateUpdate()
    {
        string current = label.GetParsedText();

        if (lastText == null)
        {
            lastText = current;
            hasValue = TryParseNumber(current, out lastValue);
        }
        else if (current != lastText)
        {
            bool parsed = TryParseNumber(current, out float value);
            boost = 1f;

            if (flashColor && parsed && hasValue && !Mathf.Approximately(value, lastValue))
            {
                flashTarget = value > lastValue ? upColor : downColor;
                flashTimer = flashTime;
            }

            lastText = current;
            lastValue = value;
            hasValue = parsed;
        }

        float dt = Time.unscaledDeltaTime;
        boost = Mathf.Lerp(boost, 0f, 1f - Mathf.Exp(-speed * dt));
        rect.localScale = baseScale * (1f + (bumpScale - 1f) * boost);

        if (flashTimer > 0f)
        {
            flashTimer -= dt;
            float t = Mathf.Clamp01(flashTimer / flashTime);
            label.color = Color.Lerp(baseColor, flashTarget, t);
            if (flashTimer <= 0f) label.color = baseColor;
        }
    }

    static bool TryParseNumber(string text, out float value)
    {
        var sb = new StringBuilder();
        foreach (char c in text)
        {
            if (char.IsDigit(c) || c == '.' || c == '-') sb.Append(c);
        }
        return float.TryParse(sb.ToString(), NumberStyles.Float, CultureInfo.InvariantCulture, out value);
    }
}
