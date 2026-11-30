using UnityEngine;

[RequireComponent(typeof(Ball), typeof(SpriteRenderer), typeof(TrailRenderer))]
public sealed class SceneBallTrail : MonoBehaviour
{
    public Collider2D fireGate;
    public float duration = 5f;
    public Color hotColor = new Color32(255, 185, 79, 255);
    SpriteRenderer head;
    TrailRenderer streak;
    Color idleColor;
    double coolAt;

    void Awake()
    {
        head = GetComponent<SpriteRenderer>();
        streak = GetComponent<TrailRenderer>();
        idleColor = head.color;
        streak.emitting = false;
        streak.Clear();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other != fireGate || GameManager.Instance.State != GameState.Running) return;
        coolAt = Time.timeAsDouble + duration;
        if (!streak.emitting) streak.Clear();
        head.color = hotColor;
        streak.emitting = true;
    }

    void Update()
    {
        if (!streak.emitting || Time.timeAsDouble < coolAt) return;
        streak.emitting = false;
        head.color = idleColor;
    }
}
