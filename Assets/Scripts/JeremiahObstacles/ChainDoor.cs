using System.Collections;
using UnityEngine;

public class ChainDoor : MonoBehaviour
{
    public enum OpenStyle { Slide, Fade, Instant }

    public OpenStyle openStyle = OpenStyle.Fade;
    public Vector2 slideOffset = new Vector2(0f, -2f);
    public float openTime = 0.35f;
    public bool consumeWhileClosed = true;
    public AudioSource openSound;

    public bool IsOpen { get; private set; }

    Collider2D[] colliders;
    SpriteRenderer[] sprites;
    Color[] baseColors;
    Vector3 closedPosition;
    Coroutine running;

    void Awake()
    {
        colliders = GetComponentsInChildren<Collider2D>();
        sprites = GetComponentsInChildren<SpriteRenderer>();
        baseColors = new Color[sprites.Length];
        for (int i = 0; i < sprites.Length; i++) baseColors[i] = sprites[i].color;
        closedPosition = transform.position;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (IsOpen || !consumeWhileClosed) return;
        Ball ball = collision.collider.GetComponentInParent<Ball>();
        if (ball) ball.TryConsume();
    }

    public void Open()
    {
        if (IsOpen) return;
        IsOpen = true;
        foreach (var c in colliders) c.enabled = false;
        if (openSound) openSound.Play();
        if (running != null) StopCoroutine(running);
        running = StartCoroutine(Animate());
    }

    public void Close()
    {
        if (!IsOpen) return;
        IsOpen = false;
        if (running != null) StopCoroutine(running);
        running = null;
        transform.position = closedPosition;
        SetAlpha(1f);
        foreach (var c in colliders) c.enabled = true;
    }

    IEnumerator Animate()
    {
        if (openStyle == OpenStyle.Instant)
        {
            SetAlpha(0f);
            yield break;
        }

        Vector3 start = closedPosition;
        Vector3 end = start + transform.rotation * (Vector3)slideOffset;
        float t = 0f;

        while (t < openTime)
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / openTime);
            float eased = 1f - (1f - k) * (1f - k);

            if (openStyle == OpenStyle.Slide)
            {
                transform.position = Vector3.Lerp(start, end, eased);
                SetAlpha(Mathf.Lerp(1f, 0.35f, eased));
            }
            else
            {
                SetAlpha(Mathf.Lerp(1f, 0.15f, eased));
            }
            yield return null;
        }
        running = null;
    }

    void SetAlpha(float a)
    {
        for (int i = 0; i < sprites.Length; i++)
        {
            Color c = baseColors[i];
            c.a *= a;
            sprites[i].color = c;
        }
    }
}