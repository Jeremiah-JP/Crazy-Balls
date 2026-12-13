using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonJuice : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    public float hoverScale = 1.05f;
    public float pressScale = 0.94f;
    public float releaseBounce = 0.08f;
    public float speed = 14f;

    public bool popOnClick = false;
    public float popStrength = 2.5f;

    public bool idlePulse = false;
    public float pulseAmount = 0.03f;
    public float pulseSpeed = 2.5f;

    public bool shakeWhenDisabled = true;
    public float shakeStrength = 8f;
    public float shakeTime = 0.25f;

    Button button;
    RectTransform rect;
    Vector3 baseScale;
    bool hovering;
    bool pressing;
    float bounce;
    float shakeTimer;
    Vector2 shakeOrigin;

    void Awake()
    {
        button = GetComponent<Button>();
        rect = (RectTransform)transform;
        baseScale = rect.localScale;
        if (button && popOnClick) button.onClick.AddListener(Pop);
    }

    void OnDestroy()
    {
        if (button) button.onClick.RemoveListener(Pop);
    }

    void OnDisable()
    {
        if (shakeTimer > 0f) rect.anchoredPosition = shakeOrigin;
        shakeTimer = 0f;
        rect.localScale = baseScale;
        hovering = false;
        pressing = false;
        bounce = 0f;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        hovering = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        hovering = false;
        pressing = false;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!IsInteractable())
        {
            if (shakeWhenDisabled) Shake();
            return;
        }
        pressing = true;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (pressing && !popOnClick) bounce = 1f;
        pressing = false;
    }

    public void Pop()
    {
        bounce = popStrength;
    }

    public void Shake()
    {
        if (shakeTimer <= 0f) shakeOrigin = rect.anchoredPosition;
        shakeTimer = shakeTime;
    }

    bool IsInteractable()
    {
        return !button || button.interactable;
    }

    void Update()
    {
        float dt = Time.unscaledDeltaTime;

        float target = 1f;
        if (IsInteractable())
        {
            if (pressing) target = pressScale;
            else if (hovering) target = hoverScale;
            else if (idlePulse) target = 1f + Mathf.Sin(Time.unscaledTime * pulseSpeed) * pulseAmount;
        }
        target += bounce * releaseBounce;
        bounce = Mathf.MoveTowards(bounce, 0f, dt * 5f);

        float current = rect.localScale.x / baseScale.x;
        float next = Mathf.Lerp(current, target, 1f - Mathf.Exp(-speed * dt));
        rect.localScale = baseScale * next;

        if (shakeTimer > 0f)
        {
            shakeTimer -= dt;
            float strength = Mathf.Clamp01(shakeTimer / shakeTime) * shakeStrength;
            rect.anchoredPosition = shakeOrigin + new Vector2(Mathf.Sin(Time.unscaledTime * 60f) * strength, 0f);
            if (shakeTimer <= 0f) rect.anchoredPosition = shakeOrigin;
        }
    }
}
