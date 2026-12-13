using System.Collections;
using UnityEngine;

public class ChainDoor : MonoBehaviour
{
    public enum OpenStyle { Slide, Fade, Instant }

    public OpenStyle style = OpenStyle.Fade;
    public Vector2 slideOffset = new Vector2(0f, -2f);
    public float openTime = .35f;
    [Range(0f, 1f)] public float openAlpha = .15f;
    public bool consumeWhileClosed = true;

    public bool IsOpen { get; private set; }

    Collider2D[] colliders;
    SpriteRenderer[] sprites;
    Color[] spriteColors;
    Vector3 closedPosition;
    Coroutine anim;

    void Awake()
    {
        colliders = GetComponentsInChildren<Collider2D>(true);
        sprites = GetComponentsInChildren<SpriteRenderer>(true);
        spriteColors = new Color[sprites.Length];
        for (int i = 0; i < sprites.Length; i++) spriteColors[i] = sprites[i].color;
        closedPosition = transform.localPosition;
    }

    public void Open()
    {
        if (IsOpen) return;
        IsOpen = true;
        SetColliders(false);
        if (anim != null) StopCoroutine(anim);
        if (style == OpenStyle.Instant) ApplyOpen(1f);
        else anim = StartCoroutine(Animate());
    }

    public void Close()
    {
        IsOpen = false;
        if (anim != null) StopCoroutine(anim);
        anim = null;
        transform.localPosition = closedPosition;
        for (int i = 0; i < sprites.Length; i++) sprites[i].color = spriteColors[i];
        SetColliders(true);
    }

    IEnumerator Animate()
    {
        float e = 0f;
        while (e < openTime)
        {
            e += Time.deltaTime;
            float p = Mathf.Clamp01(e / openTime);
            ApplyOpen(1f - (1f - p) * (1f - p));
            yield return null;
        }
        ApplyOpen(1f);
        anim = null;
    }

    void ApplyOpen(float t)
    {
        if (style == OpenStyle.Slide || style == OpenStyle.Instant && slideOffset != Vector2.zero && openAlpha >= 1f)
            transform.localPosition = closedPosition + (Vector3)(slideOffset * t);
        if (style == OpenStyle.Fade || style == OpenStyle.Instant)
            for (int i = 0; i < sprites.Length; i++)
            {
                Color c = spriteColors[i];
                c.a = Mathf.Lerp(spriteColors[i].a, spriteColors[i].a * openAlpha, t);
                sprites[i].color = c;
            }
    }

    void SetColliders(bool on)
    {
        foreach (var c in colliders) c.enabled = on;
    }

    void OnCollisionEnter2D(Collision2D collision) => Eat(collision.collider);

    void OnTriggerEnter2D(Collider2D other) => Eat(other);

    void Eat(Collider2D other)
    {
        if (IsOpen || !consumeWhileClosed) return;
        var ball = other.GetComponentInParent<Ball>();
        if (ball) ball.TryConsume();
    }
}